using Android.App;
using Android.Runtime;

namespace KaralamaDefteri.Mobile;

[Application]
public sealed class MainApplication(nint handle, JniHandleOwnership ownership)
    : MauiApplication(handle, ownership)
{
    protected override MauiApp CreateMauiApp()
    {
        Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping(
            nameof(Microsoft.Maui.Controls.Editor.TextColor), (handler, _) =>
            {
                var app = Microsoft.Maui.Controls.Application.Current;
                var theme = app?.UserAppTheme == AppTheme.Unspecified ? app.RequestedTheme : app?.UserAppTheme;
                var link = theme == AppTheme.Dark ? "#E08A6D" : "#A34729";
                handler.PlatformView.SetLinkTextColor(Android.Graphics.Color.ParseColor(link));
            });
        return MauiApp.CreateBuilder().UseMauiApp<MobileApp>().Build();
    }
}
