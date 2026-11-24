namespace KaralamaDefteri.Mobile;

internal sealed class AndroidUpdatePage : ContentPage
{
    internal AndroidUpdatePage()
    {
        Title = "Güncellemeler";
        MobileStyle.Page(this);
        MobileStyle.SetContent(this, new VerticalStackLayout
        {
            Padding = 16,
            Spacing = 12,
            Children =
            {
                MobileStyle.Label($"Kurulu sürüm v{AppInfo.Current.VersionString}"),
                MobileStyle.Label("Güncellemeleri Google Play üzerinden yükleyebilirsiniz."),
                MobileStyle.Button("Google Play’de aç", async () =>
                    await Launcher.Default.OpenAsync(
                        "https://play.google.com/store/apps/details?id=com.tekinteknoloji.karalamadefteri"))
            }
        });
    }
}
