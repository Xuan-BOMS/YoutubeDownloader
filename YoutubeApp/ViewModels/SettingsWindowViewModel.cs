using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;
using MsBox.Avalonia.Enums;
using YoutubeApp.Messages;

namespace YoutubeApp.ViewModels;

public partial class SettingsWindowViewModel : ViewModelBase
{
    public SettingsWindowViewModel(ILogger<SettingsWindowViewModel> logger, Settings settings, IMessenger messenger)
    {
        _logger = logger;
        _settings = settings;
        _messenger = messenger;

        FilenameTemplate = _settings.FilenameTemplate;
        MaxConnections.Find(x => x.MaxCount == Settings.MaxConnections)!.Checked = true;
        MaxConcurrentChannelUpdates.Find(x => x.MaxCount == Settings.MaxConcurrentChannelUpdates)!.Checked = true;
        CookiesBrowserName = _settings.CookiesBrowserName;
        CookiesFilePath = _settings.CookiesFilePath;
    }

    private readonly ILogger<SettingsWindowViewModel> _logger;
    private readonly Settings _settings;
    private readonly IMessenger _messenger;

    [ObservableProperty] private bool _applyButtonEnabled = true;

    public class NumberOption
    {
        public int MaxCount { get; set; }
        public bool Checked { get; set; }
    }

    private string _filenameTemplate;

    public string FilenameTemplate
    {
        get => _filenameTemplate;
        set
        {
            if (!SetProperty(ref _filenameTemplate, value)) return;
            ApplyButtonEnabled = value.Trim().Length != 0;
        }
    }

    public List<NumberOption> MaxConnections { get; set; } = new()
    {
        new NumberOption { MaxCount = 1, Checked = false },
        new NumberOption { MaxCount = 2, Checked = false },
        new NumberOption { MaxCount = 4, Checked = false },
        new NumberOption { MaxCount = 8, Checked = false },
        new NumberOption { MaxCount = 16, Checked = false },
    };

    public List<NumberOption> MaxConcurrentChannelUpdates { get; set; } = new()
    {
        new NumberOption { MaxCount = 1, Checked = false },
        new NumberOption { MaxCount = 2, Checked = false },
        new NumberOption { MaxCount = 4, Checked = false },
    };

    [ObservableProperty] private string _cookiesBrowserName;
    [ObservableProperty] private string _cookiesFilePath;


    [RelayCommand]
    private async Task ApplyButtonClickedAsync(Window window)
    {
        var filenameTemplate = FilenameTemplate.Trim();
        var cookiesBrowserName = CookiesBrowserName.Trim();
        var cookiesFilePath = CookiesFilePath.Trim();

        if (cookiesFilePath.Length > 0 && File.Exists(cookiesFilePath) == false)
        {
            await _messenger.Send(new ShowMessageBoxMessage
            {
                Title = "Cookies File Error",
                Message = $"Cookies file not found:\n{cookiesFilePath}",
                ButtonDefinitions = ButtonEnum.Ok,
                Icon = Icon.Error
            });
            return;
        }

        _settings.SaveFilenameTemplate(filenameTemplate);

        var selectedMaxConnections = MaxConnections.First(x => x.Checked).MaxCount;
        _settings.SaveMaxConnections(selectedMaxConnections);

        var selectedMaxConcurrentChannelUpdates = MaxConcurrentChannelUpdates.First(x => x.Checked).MaxCount;
        _settings.SaveMaxConcurrentChannelUpdates(selectedMaxConcurrentChannelUpdates);

        _settings.SaveCookiesBrowserName(cookiesBrowserName);
        _settings.SaveCookiesFilePath(cookiesFilePath);

        window.Close();
    }

    [RelayCommand]
    private void ResetFilenameTemplateButtonPressed()
    {
        FilenameTemplate = Settings.DefaultFilenameTemplate;
    }

    [RelayCommand]
    private void SetBrowserName(string browserName)
    {
        CookiesBrowserName = browserName;
    }

    [RelayCommand]
    private async Task BrowseCookiesFileAsync()
    {
        string? suggestedStartLocation = null;
        if (CookiesFilePath.Length > 0)
        {
            var parent = Path.GetDirectoryName(CookiesFilePath);
            if (parent is not null && Directory.Exists(parent))
                suggestedStartLocation = parent;
        }

        var selectedFiles = await _messenger.Send(new OpenFilePickerMessage
        {
            Title = "Select cookies.txt",
            SuggestedStartLocation = suggestedStartLocation
        });
        if (selectedFiles.Count != 1) return;

        CookiesFilePath = selectedFiles[0]!.Path.LocalPath;
    }

    [RelayCommand]
    private void ClearCookiesFile()
    {
        CookiesFilePath = "";
    }
}
