using Microsoft.Extensions.Options;
using AutoSfcGenerator.Contracts.Services;
using AutoSfcGenerator.Models;
using System.IO;
using AutoSfcGenerator.Core.Contracts.Services;
namespace AutoSfcGenerator.Services;

public class UserSettingsService : IUserSettingsService
{
    private readonly IFileService _fileService;
    private readonly AppConfig _appConfig;
    private readonly string _localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    public UserSettingsService(IFileService fileService, IOptions<AppConfig> appConfig)
    {
        _fileService = fileService;
        _appConfig = appConfig.Value;
    }

    public UserSettingsDataModels Load()
    {
        var folderPath = Path.Combine(_localAppData, _appConfig.ConfigurationsFolder);
        var fileName = _appConfig.UserSettingsFileName ?? "userSettings.json";
        var settings = _fileService.Read<UserSettingsDataModels>(folderPath, fileName);
        return settings ?? new UserSettingsDataModels();
    }

    public void Save(UserSettingsDataModels settings)
    {
        var folderPath = Path.Combine(_localAppData, _appConfig.ConfigurationsFolder);
        var fileName = _appConfig.UserSettingsFileName ?? "userSettings.json";
        _fileService.Save(folderPath, fileName, settings);
    }
}