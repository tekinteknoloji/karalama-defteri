using SkiaSharp;
using ZXing;
using FormatException = System.FormatException;

namespace KaralamaDefteri.Mobile;

internal sealed partial class MobileAuthenticatorPage : ContentPage
{
    private readonly NoteStore store;
    private readonly MobileDriveSync drive;
    private readonly long? group;
    private readonly VerticalStackLayout accounts = new() { Spacing = 10 };
    private readonly Label status = MobileStyle.Label("");
    private readonly AuthenticatorMigration migration = new();
    private readonly IDispatcherTimer timer;
    private readonly List<(OtpAccount Account, Label Code)> codes = [];
    private bool importing;

    internal MobileAuthenticatorPage(NoteStore store, MobileDriveSync drive, long? group)
    {
        this.store = store;
        this.drive = drive;
        this.group = group;
        Title = "Doğrulayıcı";
        MobileStyle.Page(this);
        timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += (_, _) => UpdateCodes();
        var layout = new VerticalStackLayout { Padding = 16, Spacing = 12 };
        if (!store.IsEncrypted)
        {
            layout.Children.Add(MobileStyle.Label("Doğrulayıcı için önce şifrelemeyi açın."));
            layout.Children.Add(MobileStyle.Button("Şifrelemeyi aç", async () => await Navigation.PushAsync(new MobileSecurityPage(store)), true));
        }
        else
        {
            if (store.Setting("mobileAuthenticatorNotice") != "1")
            {
                layout.Children.Add(MobileStyle.Label("Şifre ipuçları ile 2FA kodlarını aynı yerde tutmak 2FA’nın korumasını azaltır. Kritik hesaplar için ayrı bir cihaz önerilir."));
                store.Set("mobileAuthenticatorNotice", "1");
            }
            layout.Children.Add(MobileStyle.Label("Hesap aktarımı", 17, true));
            layout.Children.Add(MobileStyle.Button("İçe aktar", async () =>
            {
                var choice = await DisplayActionSheet("Google Authenticator veya standart QR", "Vazgeç", null,
                    "Kamerayla tara", "QR görseli seç");
                if (choice == "Kamerayla tara") await ScanQr();
                if (choice == "QR görseli seç") await ImportPicture();
            }));
            layout.Children.Add(MobileStyle.Button("Dışa aktar", async () => await ExportQr()));
            layout.Children.Add(MobileStyle.Label("Google Authenticator’da Hesapları aktar → Hesapları dışa aktar yolunu izleyin. Tüm QR bölümlerini burada okutun. Diğer uygulamalardan standart kurulum QR’si de alabilirsiniz.", 13));
            layout.Children.Add(status);
            layout.Children.Add(preview);
            layout.Children.Add(MobileStyle.Label("Elle ekle", 16, true));
            var name = MobileStyle.Entry("Hesap adı (elle ekleme)");
            var input = MobileStyle.Entry("Kurulum anahtarı veya otpauth bağlantısı");
            input.IsPassword = true;
            layout.Children.Add(name);
            layout.Children.Add(input);
            layout.Children.Add(MobileStyle.Button("Hesap ekle", () =>
            {
                var value = input.Text;
                input.Text = "";
                if (!string.IsNullOrWhiteSpace(value)) Import(value, name.Text);
            }, true));
            layout.Children.Add(accounts);
        }
        MobileStyle.SetContent(this, new ScrollView { Content = layout });
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (!store.IsEncrypted) return;
        Refresh();
        drive.LocalChanged += Refresh;
        timer.Start();
    }

    protected override void OnDisappearing()
    {
        drive.LocalChanged -= Refresh;
        timer.Stop();
        accounts.Children.Clear();
        codes.Clear();
        base.OnDisappearing();
    }

    private void Refresh()
    {
        codes.Clear();
        accounts.Children.Clear();
        if (!new FeatureFlags(store).Enabled(Feature.Authenticator)) return;
        foreach (var account in store.AuthenticatorAccounts().Where(account =>
                     (group is null || (account.Group ?? 0) == group)))
        {
            var code = MobileStyle.Label("", 23, true);
            var info = string.IsNullOrEmpty(account.Issuer) ? account.Name : $"{account.Issuer} · {account.Name}";
            var remove = MobileStyle.Button("Kaldır", async () =>
            {
                if (await DisplayActionSheet(info, "Kapat", "Hesabı kaldır") != "Hesabı kaldır") return;
                store.RemoveAuthenticatorAccount(account.Id);
                drive.Changed();
                Refresh();
            });
            if (account.Counter is null) codes.Add((account, code));
            else code.Text = $"HOTP · Sayaç {account.Counter}";
            async void CopyCode()
            {
                try
                {
                    var current = store.AuthenticatorAccounts().FirstOrDefault(a => a.Id == account.Id);
                    if (current == null || current.Counter == long.MaxValue) return;
                    var value = Authenticator.Code(current, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                    if (current.Counter is long counter)
                    {
                        store.SaveAuthenticatorAccounts([current with { Counter = counter + 1 }]);
                        drive.Changed();
                        code.Text = $"{value} · HOTP";
                    }
                    await Clipboard.Default.SetTextAsync(value);
                }
                catch (Exception) { status.Text = "Kod kopyalanamadı."; }
            }
            accounts.Children.Add(new VerticalStackLayout
            {
                Spacing = 5, Children = { MobileStyle.Label(info, 16, true), code,
                    MobileStyle.Button(account.Counter is null ? "Kodu kopyala" : "Yeni kod üret ve kopyala", CopyCode),
                    remove }
            });
        }
        if (codes.Count == 0) accounts.Children.Add(MobileStyle.Label("Henüz hesap yok."));
        UpdateCodes();
    }

    private void UpdateCodes()
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        foreach (var (account, code) in codes)
        {
            var remaining = account.Period - now % account.Period;
            var interval = remaining > 5 ? ((remaining + 4) / 5 * 5) : remaining;
            var text = $"{Authenticator.Code(account, now)} · {interval} sn";
            if (code.Text != text) code.Text = text;
        }
    }

    private async Task ImportPicture()
    {
        if (importing) return;
        importing = true;
        try
        {
            var file = await FilePicker.Default.PickAsync(new PickOptions
            {
                FileTypes = FilePickerFileType.Images, PickerTitle = "QR görseli seç"
            });
            if (file is null) return;
            await using var source = await file.OpenReadAsync();
            var picture = await MobileEntry.ReadPicture(source, file.FileName);
            var value = await Task.Run(() =>
            {
                using var original = SKBitmap.Decode(picture.Bytes);
                using var bitmap = original?.Copy(SKColorType.Bgra8888);
                if (bitmap is null) return null;
                var reader = new BarcodeReaderGeneric { AutoRotate = true };
                reader.Options.PossibleFormats = [BarcodeFormat.QR_CODE];
                return reader.Decode(bitmap.Bytes, bitmap.Width, bitmap.Height, RGBLuminanceSource.BitmapFormat.BGRA32)?.Text;
            });
            if (value is null) throw new FormatException();
            Import(value, null);
        }
        catch (PermissionException) { status.Text = "Görsele erişim izni verilmedi."; }
        catch (Exception) { status.Text = "QR okunamadı. QR’ın tamamını içeren bir görsel seç."; }
        finally { importing = false; }
    }

    private bool Import(string value, string? name)
    {
        if (!new FeatureFlags(store).Enabled(Feature.Authenticator)) return false;
        try
        {
            value = value.Trim();
            OtpAccount[]? imported = value.StartsWith("otpauth", StringComparison.OrdinalIgnoreCase)
                ? migration.Import(value)
                : [Authenticator.Validate(new(Guid.NewGuid(), "", name?.Trim() ?? "", value, "SHA1", 6, 30, null))];
            preview.Children.Clear();
            if (imported is null)
            {
                status.Text = $"QR {migration.Received} / {migration.Expected} alındı. Sonraki bölümü içe aktarın.";
                preview.Children.Add(MobileStyle.Button("Aktarımı iptal et", ResetPreview));
                return false;
            }
            migration.Reset();
            var fresh = AuthenticatorMigration.NewAccounts(imported, store.AuthenticatorAccounts());
            status.Text = $"{imported.Length} hesap okundu. {imported.Length - fresh.Length} tekrar atlandı.";
            if (fresh.Length == 0) return true;
            var selected = AddSelection(preview, fresh, true);
            preview.Children.Add(MobileStyle.Button("Seçilenleri içe aktar", () =>
            {
                if (selected.Count == 0) { status.Text = "En az bir hesap seçin."; return; }
                if (!new FeatureFlags(store).Enabled(Feature.Authenticator)) return;
                var additions = AuthenticatorMigration.NewAccounts(fresh.Where(a => selected.Contains(a.Id)),
                    store.AuthenticatorAccounts()).Select(a => a with { Group = group is > 0 ? group : null }).ToArray();
                if (additions.Length > 0)
                {
                    store.SaveAuthenticatorAccounts(additions);
                    drive.Changed();
                }
                ResetPreview();
                status.Text = $"{additions.Length} hesap eklendi.";
                Refresh();
            }, true));
            preview.Children.Add(MobileStyle.Button("Vazgeç", ResetPreview));
            return true;
        }
        catch (Exception error) when (error is FormatException or OverflowException or ArgumentException)
        {
            status.Text = "Kurulum anahtarı veya QR biçimi desteklenmiyor.";
            return false;
        }
    }

    private readonly VerticalStackLayout preview = new() { Spacing = 6 };
    private void ResetPreview()
    {
        migration.Reset();
        preview.Children.Clear();
        status.Text = "";
    }
}
