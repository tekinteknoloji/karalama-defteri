namespace KaralamaDefteri.Mobile;

internal sealed class MobilePasswordPage : ContentPage
{
    internal MobilePasswordPage()
    {
        Title = "Şifre üretici";
        MobileStyle.Page(this);
        var layout = new VerticalStackLayout { Padding = 16, Spacing = 8 };
        var output = MobileStyle.Label("", 20, true);
        output.FontFamily = "monospace";
        output.LineBreakMode = LineBreakMode.CharacterWrap;
        output.Padding = 12;
        output.MinimumHeightRequest = 78;
        output.SetAppThemeColor(BackgroundColorProperty, MobileStyle.LightCard, MobileStyle.DarkCard);
        layout.Children.Add(output);
        var label = MobileStyle.Label("", 16, true);
        layout.Children.Add(label);
        var length = new Slider { Maximum = 64, Minimum = 8, Value = 20, MinimumHeightRequest = 44 };
        SemanticProperties.SetDescription(length, "Şifre uzunluğu");
        layout.Children.Add(length);
        Switch Option(string caption, bool enabled = true)
        {
            var row = new Grid { ColumnDefinitions = { new(GridLength.Star), new(GridLength.Auto) }, MinimumHeightRequest = 44 };
            var name = MobileStyle.Label(caption);
            name.VerticalOptions = LayoutOptions.Center;
            var toggle = new Switch { IsToggled = enabled };
            SemanticProperties.SetDescription(toggle, caption);
            var tap = new TapGestureRecognizer();
            tap.Tapped += (_, _) => toggle.IsToggled = !toggle.IsToggled;
            name.GestureRecognizers.Add(tap);
            row.Add(name);
            row.Add(toggle, 1);
            layout.Children.Add(row);
            return toggle;
        }
        var upper = Option("Büyük harf (A–Z)");
        var lower = Option("Küçük harf (a–z)");
        var digits = Option("Rakam (0–9)");
        var symbols = Option("Sembol (!@#…)");
        var similar = Option("Benzerleri çıkar (0 O 1 I l)", false);
        var status = MobileStyle.Label("", 13);
        var copy = MobileStyle.Button("Kopyala", null, true);
        var actions = new Grid { ColumnDefinitions = { new(GridLength.Star), new(GridLength.Star) }, ColumnSpacing = 8 };
        actions.Add(MobileStyle.Button("Yeniden üret", Generate));
        actions.Add(copy, 1);
        layout.Children.Add(actions);
        layout.Children.Add(status);
        void Generate()
        {
            int n = (int)Math.Round(length.Value);
            label.Text = $"Uzunluk · {n} karakter";
            copy.IsEnabled = upper.IsToggled || lower.IsToggled || digits.IsToggled || symbols.IsToggled;
            output.Text = copy.IsEnabled ? PasswordGenerator.Generate(n, upper.IsToggled, lower.IsToggled,
                digits.IsToggled, symbols.IsToggled, similar.IsToggled) : "";
            status.Text = copy.IsEnabled ? "Şifre notlara kaydedilmez. Kopyalarsanız pano geçmişinde kalabilir." : "En az bir karakter türü seçin.";
        }
        copy.Clicked += (_, _) =>
        {
            try
            {
                var manager = (Android.Content.ClipboardManager)Android.App.Application.Context
                    .GetSystemService(Android.Content.Context.ClipboardService)!;
                var token = Guid.NewGuid().ToString("N");
                var clip = Android.Content.ClipData.NewPlainText(token, output.Text)!;
                if (OperatingSystem.IsAndroidVersionAtLeast(24))
                {
                    var extras = new Android.OS.PersistableBundle();
                    extras.PutBoolean("android.content.extra.IS_SENSITIVE", true);
                    clip.Description!.Extras = extras;
                }
                manager.PrimaryClip = clip;
                status.Text = "Kopyalandı. Uygulama ön plandaysa pano 30 saniye sonra kontrol edilir.";
                _ = ClearLater(manager, token);
            }
            catch (Exception) { status.Text = "Panoya kopyalanamadı. Tekrar deneyin."; }
        };
        foreach (var option in new[] { upper, lower, digits, symbols, similar }) option.Toggled += (_, _) => Generate();
        length.ValueChanged += (_, e) => { if (Math.Round(e.NewValue) != Math.Round(e.OldValue)) Generate(); };
        Generate();
        MobileStyle.SetContent(this, new ScrollView { Content = layout });
    }

    private static async Task ClearLater(Android.Content.ClipboardManager manager, string token)
    {
        await Task.Delay(TimeSpan.FromSeconds(30));
        try
        {
            if (manager.PrimaryClipDescription?.Label != token) return;
            if (OperatingSystem.IsAndroidVersionAtLeast(28)) manager.ClearPrimaryClip();
            else manager.PrimaryClip = Android.Content.ClipData.NewPlainText("", "");
        }
        catch (Exception) { /* Android may restrict clipboard access after switching apps. */ }
    }
}
