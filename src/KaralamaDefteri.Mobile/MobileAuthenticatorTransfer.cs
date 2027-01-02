using SkiaSharp;
using ZXing;
using ZXing.QrCode;

namespace KaralamaDefteri.Mobile;

internal sealed partial class MobileAuthenticatorPage
{
    private async Task ScanQr()
    {
        if (importing || Platform.CurrentActivity is not { } activity) return;
        importing = true;
        try
        {
            if (await Permissions.RequestAsync<Permissions.Camera>() != PermissionStatus.Granted)
            {
                status.Text = "Kamera izni verilmedi. QR görselinden aktarabilirsin.";
                return;
            }
            using var scanner = new LiveAuthenticatorScanner(activity, value => Import(value, null), () => status.Text);
            await scanner.Run();
        }
        catch (Exception error) when (error is PermissionException or Java.Lang.Exception or InvalidOperationException)
        {
            status.Text = "Tarayıcı açılamadı. QR görselinden aktarabilirsin.";
        }
        finally { importing = false; }
    }

    private static HashSet<Guid> AddSelection(VerticalStackLayout layout, OtpAccount[] entries, bool selectAll)
    {
        var selected = new HashSet<Guid>();
        var boxes = new List<CheckBox>();
        var caption = MobileStyle.Label("", 14, true);
        layout.Children.Add(caption);
        var buttons = new Grid { ColumnDefinitions = { new(GridLength.Star), new(GridLength.Star) }, ColumnSpacing = 6 };
        void Mark(bool value) { foreach (var box in boxes) box.IsChecked = value; }
        buttons.Add(MobileStyle.Button("Tümünü seç", () => Mark(true)));
        buttons.Add(MobileStyle.Button("Seçimi temizle", () => Mark(false)), 1);
        layout.Children.Add(buttons);
        var rows = new VerticalStackLayout();
        foreach (var entry in entries)
        {
            var box = new CheckBox();
            boxes.Add(box);
            box.CheckedChanged += (_, e) =>
            {
                if (e.Value) selected.Add(entry.Id);
                else selected.Remove(entry.Id);
                caption.Text = $"{selected.Count} / {entries.Length} hesap seçildi";
            };
            var name = string.IsNullOrEmpty(entry.Issuer) ? entry.Name : $"{entry.Issuer} · {entry.Name}";
            name += entry.Counter is null ? $" · {entry.Period} sn" : " · HOTP";
            SemanticProperties.SetDescription(box, name);
            var label = MobileStyle.Label(name);
            label.VerticalOptions = LayoutOptions.Center;
            var tap = new TapGestureRecognizer();
            tap.Tapped += (_, _) => box.IsChecked = !box.IsChecked;
            label.GestureRecognizers.Add(tap);
            var row = new Grid { ColumnDefinitions = { new(GridLength.Auto), new(GridLength.Star) }, MinimumHeightRequest = 44 };
            row.Add(box);
            row.Add(label, 1);
            rows.Children.Add(row);
        }
        layout.Children.Add(rows);
        caption.Text = $"0 / {entries.Length} hesap seçildi";
        if (selectAll) Mark(true);
        return selected;
    }

    private async Task ExportQr()
    {
        if (!new FeatureFlags(store).Enabled(Feature.Authenticator)) return;
        var available = store.AuthenticatorAccounts().ToArray();
        if (available.Length == 0) { status.Text = "Aktarılacak hesap yok."; return; }
        var page = new ContentPage { Title = "Dışa aktar" };
        MobileStyle.Page(page);
        var layout = new VerticalStackLayout { Padding = 12, Spacing = 8 };
        var scroll = new ScrollView { Content = layout };
        layout.Children.Add(MobileStyle.Label("Tüm gruplar · Aktarım hesapları silmez. QR kodları gizli anahtar içerir. Yalnızca kendi cihazınızda okutun.", 14));
        var selected = AddSelection(layout, available, false);
        var format = new Picker { Title = "Aktarım biçimi", ItemsSource = new[] { "Google Authenticator · toplu", "Standart QR · hesap başına" }, SelectedIndex = 0 };
        layout.Children.Add(format);
        layout.Children.Add(MobileStyle.Label("60 saniyelik hesaplar için standart QR seçin. HOTP hesabını aktarınca sayacın karışmaması için yalnızca tek cihazda kullanın.", 13));
        var password = MobileStyle.Entry("Ana parola");
        password.IsPassword = true;
        layout.Children.Add(password);
        var feedback = MobileStyle.Label("");
        var image = new Image { Aspect = Aspect.AspectFit, HeightRequest = 300 };
        var timer = page.Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromSeconds(60);
        timer.IsRepeating = false;
        string[] batches = [];
        int index = 0;
        var label = MobileStyle.Label("", 16, true);
        var qr = new VerticalStackLayout { Padding = 12, Spacing = 8 };
        var qrScroll = new ScrollView { Content = qr, IsVisible = false };
        var host = new Grid { Children = { scroll, qrScroll } };
        var next = MobileStyle.Button("Sonraki QR");
        var previous = MobileStyle.Button("Önceki QR");
        void Hide()
        {
            timer.Stop();
            image.Source = null;
            batches = [];
            password.Text = "";
            qrScroll.IsVisible = false;
            scroll.IsVisible = true;
        }
        timer.Tick += (_, _) => Hide();
        page.Disappearing += (_, _) => Hide();
        void Show(int position)
        {
            if (position < 0 || position >= batches.Length) return;
            try
            {
                var bits = new QRCodeWriter().encode(batches[position], BarcodeFormat.QR_CODE, 640, 640);
                using var bitmap = new SKBitmap(bits.Width, bits.Height);
                for (var y = 0; y < bits.Height; y++)
                    for (var x = 0; x < bits.Width; x++)
                        bitmap.SetPixel(x, y, bits[x, y] ? SKColors.Black : SKColors.White);
                using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
                var bytes = data.ToArray();
                image.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
                index = position;
                label.Text = $"QR {index + 1} / {batches.Length} · {selected.Count} hesap";
                previous.IsEnabled = index > 0;
                next.IsEnabled = index + 1 < batches.Length;
                timer.Stop();
                timer.Start();
            }
            catch (Exception error) when (error is System.FormatException or ArgumentException or WriterException)
            {
                Hide();
                feedback.Text = "QR oluşturulamadı. Standart QR ile daha az hesap seçin.";
            }
        }
        previous.Clicked += (_, _) => Show(index - 1);
        next.Clicked += (_, _) => Show(index + 1);
        qr.Children.Add(label);
        qr.Children.Add(image);
        var pager = new Grid { ColumnDefinitions = { new(GridLength.Star), new(GridLength.Star) }, ColumnSpacing = 6 };
        pager.Add(previous);
        pager.Add(next, 1);
        qr.Children.Add(pager);
        qr.Children.Add(MobileStyle.Label("Hedef uygulamada her QR kodunu sırayla okutun. Kod 60 saniye sonra gizlenir.", 13));
        qr.Children.Add(MobileStyle.Button("QR’ı gizle", Hide));
        layout.Children.Add(MobileStyle.Button("QR kodlarını göster", () =>
        {
            if (selected.Count == 0) { feedback.Text = "Aktarılacak hesapları seçin."; return; }
            var entered = password.Text ?? "";
            password.Text = "";
            if (!store.MatchesOpenPassword(entered)) { feedback.Text = "Ana parola yanlış."; return; }
            if (!new FeatureFlags(store).Enabled(Feature.Authenticator)) return;
            var items = store.AuthenticatorAccounts().Where(a => selected.Contains(a.Id)).ToArray();
            if (items.Length != selected.Count) { feedback.Text = "Hesaplar değişti. Aktarımı yeniden açın."; return; }
            if (format.SelectedIndex == 0 && items.Any(a => a.Period != 30))
            {
                feedback.Text = "Seçimde 60 saniyelik hesap var. Tüm hesaplar için standart QR seçin.";
                return;
            }
            if (format.SelectedIndex == 0 && items.Length > 300)
            {
                feedback.Text = "Google aktarımında tek seferde en çok 300 hesap seçin.";
                return;
            }
            batches = format.SelectedIndex == 0 ? AuthenticatorMigration.Export(items) : items.Select(Authenticator.Export).ToArray();
            pager.IsVisible = batches.Length > 1;
            feedback.Text = "";
            scroll.IsVisible = false;
            qrScroll.IsVisible = true;
            Show(0);
        }, true));
        layout.Children.Add(feedback);
        MobileStyle.SetContent(page, host);
        await Navigation.PushAsync(page);
    }
}
