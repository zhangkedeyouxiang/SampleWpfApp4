using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using Microsoft.Win32;
using AutoSfcGenerator.Contracts.Services;
using AutoSfcGenerator.Contracts.ViewModels;
using AutoSfcGenerator.Models;
using AutoSfcGenerator.Core.Models;
using System.Windows.Input;
using System.IO;

namespace AutoSfcGenerator.ViewModels;

public class SettingsViewModel : ObservableObject, INavigationAware
{
    private readonly IOptions<AppConfig> _appConfig;
    private readonly IThemeSelectorService _themeSelectorService;
    private readonly ISystemService _systemService;
    private readonly IApplicationInfoService _applicationInfoService;
    private readonly IUserSettingsService _userSettingsService;

    private AppTheme _theme;
    private string _versionDescription;
    private string _oesXmlFilePath;
    private string _twinCatFilePath;
    private string _defaulttwinCatFolderPath;
    private string _exportXmlFilePath;
    private TwinCatIDEType _selectedTwinCatType;
    private PlcOpenSequenceFolderType _selectedPlcOpenSequenceFolder;

    private ICommand _setThemeCommand;
    private ICommand _privacyStatementCommand;
    public ICommand OesfileBrowse { get; }
    public ICommand DefaultTwinCatFolderBrowse { get; }
    public ICommand TwinCatFileBrowse { get; }
    public ICommand XmlExportFolderBrowse { get; }

    public AppTheme Theme
    {
        get { return _theme; }
        set { SetProperty(ref _theme, value); }
    }

    public string VersionDescription
    {
        get { return _versionDescription; }
        set { SetProperty(ref _versionDescription, value); }
    }


    public string OesXmlFilePath
    {
        get => _oesXmlFilePath;
        set => SetProperty(ref _oesXmlFilePath, value);
    }

    public string DefaultTwinCatFolderPath
    {
        get => _defaulttwinCatFolderPath;
        set => SetProperty(ref _defaulttwinCatFolderPath, value);
    }
    public string TwinCatFilePath
    {
        get => _twinCatFilePath;
        set => SetProperty(ref _twinCatFilePath, value);
    }
    public string ExportXmlFilePath
    {
        get => _exportXmlFilePath;
        set => SetProperty(ref _exportXmlFilePath, value);
    }

    public TwinCatIDEType SelectedTwinCatType
    {
        get => _selectedTwinCatType;
        set => SetProperty(ref _selectedTwinCatType, value);
    }

    public PlcOpenSequenceFolderType SelectedPlcOpenSequenceFolder
    {
        get => _selectedPlcOpenSequenceFolder;
        set => SetProperty(ref _selectedPlcOpenSequenceFolder, value);
    }

    public IEnumerable<TwinCatIDEType> TwinCatTypes => Enum.GetValues(typeof(TwinCatIDEType)).Cast<TwinCatIDEType>();

    public IEnumerable<PlcOpenSequenceFolderType> PlcOpenSequenceFolderTypes => Enum.GetValues(typeof(PlcOpenSequenceFolderType)).Cast<PlcOpenSequenceFolderType>();
    public ICommand SetThemeCommand => _setThemeCommand ?? (_setThemeCommand = new RelayCommand<string>(OnSetTheme));
    public ICommand PrivacyStatementCommand => _privacyStatementCommand ?? (_privacyStatementCommand = new RelayCommand(OnPrivacyStatement));

    public SettingsViewModel(IOptions<AppConfig> appConfig,
                             IThemeSelectorService themeSelectorService,
                             ISystemService systemService,
                             IApplicationInfoService applicationInfoService,
                             IUserSettingsService userSettingsService)
    {
        _appConfig = appConfig;
        _themeSelectorService = themeSelectorService;
        _systemService = systemService;
        _applicationInfoService = applicationInfoService;
        _userSettingsService = userSettingsService;
        OesfileBrowse = new RelayCommand(BrowseOesXmlFile);
        DefaultTwinCatFolderBrowse = new RelayCommand(BrowseTwinCatFolder);
        TwinCatFileBrowse = new RelayCommand(BrowseTwinCatFile);
        XmlExportFolderBrowse = new RelayCommand(BrowseExportXmlPath);
    }

    public void OnNavigatedTo(object parameter)
    {
        VersionDescription = $"{Properties.Resources.AppDisplayName} - {_applicationInfoService.GetVersion()}";
        Theme = _themeSelectorService.GetCurrentTheme();

        // Read from user settings and override display values
        var userSettings = _userSettingsService.Load();

        if (!string.IsNullOrEmpty(userSettings.OesXmlFilePath))
        {
            OesXmlFilePath = userSettings.OesXmlFilePath;
        }

        if (!string.IsNullOrEmpty(userSettings.TwinCatFilePath))
        {
            TwinCatFilePath = userSettings.TwinCatFilePath;
        }
        if (!string.IsNullOrEmpty(userSettings.DefaultTwinCatFolderPath))
        {
            DefaultTwinCatFolderPath = userSettings.DefaultTwinCatFolderPath;
        }
        if (!string.IsNullOrEmpty(userSettings.ExportXmlFilePath))
        {
            ExportXmlFilePath = userSettings.ExportXmlFilePath;
        }

        SelectedTwinCatType = userSettings.TwinCatTypeSel;
        SelectedPlcOpenSequenceFolder = userSettings.PlcOpenSequenceFolderSel;
      
    }

    public void OnNavigatedFrom()
    {
        // Save UI values back to AppConfig (existing logic)

        // Persist user-defined parts to user settings JSON
        var userSettings = new UserSettingsDataModels
        {
            OesXmlFilePath = OesXmlFilePath,
            ExportXmlFilePath = ExportXmlFilePath,
            TwinCatFilePath = TwinCatFilePath,
            DefaultTwinCatFolderPath = DefaultTwinCatFolderPath,
            TwinCatTypeSel = SelectedTwinCatType,
            PlcOpenSequenceFolderSel = SelectedPlcOpenSequenceFolder
        };

        _userSettingsService.Save(userSettings);
    }

    private void OnSetTheme(string themeName)
    {
        var theme = (AppTheme)Enum.Parse(typeof(AppTheme), themeName);
        _themeSelectorService.SetTheme(theme);
    }

    private void OnPrivacyStatement()
        => _systemService.OpenInWebBrowser(_appConfig.Value.PrivacyStatement);
    public void BrowseOesXmlFile()
    {
        var openFileDialog = new OpenFileDialog
        {
            Filter = "OES XML Files (*.xml)|*.xml|All Files (*.*)|*.*",
            InitialDirectory = Path.GetDirectoryName(OesXmlFilePath) ?? "C:\\"
        };
    
        if (openFileDialog.ShowDialog() == true)
        {
            OesXmlFilePath = openFileDialog.FileName;
        }
    }
    public void BrowseExportXmlPath()
    {
        var dialog = new OpenFileDialog
        {
            ValidateNames = false,
            CheckFileExists = false,
            CheckPathExists = true,
            FileName = "Select Folder",
            InitialDirectory = ExportXmlFilePath ?? "C:\\"
        };
    
        if (dialog.ShowDialog() == true)
        {
            ExportXmlFilePath = Path.GetDirectoryName(dialog.FileName);
        }
    }
    public void BrowseTwinCatFolder()
    {


        var dialog = new OpenFileDialog
        {
            ValidateNames = false,
            CheckFileExists = false,
            CheckPathExists = true,
            FileName = "Select Folder",
            InitialDirectory = DefaultTwinCatFolderPath ?? "C:\\"
        };
    
        if (dialog.ShowDialog() == true)
        {
            DefaultTwinCatFolderPath = Path.GetDirectoryName(dialog.FileName);
        }
    }
    public void BrowseTwinCatFile()
    {

        var openFileDialog = new OpenFileDialog
        {
            Filter = "TwinAat sln Files (*.sln)|*.sln|All Files (*.*)|*.*",
            InitialDirectory = Path.GetDirectoryName(TwinCatFilePath) ?? "C:\\"
        };
    
        if (openFileDialog.ShowDialog() == true)
        {
            TwinCatFilePath = openFileDialog.FileName;
        }
    }
}
