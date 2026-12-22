using Imapster.HtmlViewer.Demo.ViewModels;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.DevFlow.Agent;
using SkiaSharp.Views.Maui.Controls.Hosting;

namespace Imapster.HtmlViewer.Demo;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseSkiaSharp()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Register window and shell
        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddSingleton<AppWindow>();

        builder.Services.AddTransient<MainViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
        builder.AddMauiDevFlowAgent();
#endif

        return builder.Build();
    }
}
