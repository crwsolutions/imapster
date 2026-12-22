using Microsoft.Maui.Devices;

namespace Imapster.HtmlViewer.Demo;

public partial class AppWindow : Window
{
    public AppWindow(AppShell appShell)
    {
        InitializeComponent();
        Page = appShell;

        var desiredWidth = 1280;
        var desiredHeight = 900.0;

        var mainDisplay = DeviceDisplay.Current.MainDisplayInfo;
        Width = Math.Min(mainDisplay.Width, desiredWidth);
        Height = Math.Min(mainDisplay.Height, desiredHeight);
        X = (mainDisplay.Width - Width) / 2;
        Y = (mainDisplay.Height - Height) / 2;
    }
}
