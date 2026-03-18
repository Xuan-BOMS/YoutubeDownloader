using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;
using YoutubeApp.ViewModels;
using YoutubeApp.ViewUtils;

namespace YoutubeApp.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        SizeToContent = SizeToContent.Manual;
        Width = 680;
        Height = 710;
        MinWidth = 680;
        MinHeight = 710;
        if (!Design.IsDesignMode)
        {
            Win32.UseImmersiveDarkMode(TryGetPlatformHandle()!.Handle, true);
            DataContext = App.Host.Services.GetRequiredService<SettingsWindowViewModel>();
        }
    }
}
