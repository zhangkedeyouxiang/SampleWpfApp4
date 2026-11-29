using AutoSfcGenerator.Models;

namespace AutoSfcGenerator.Contracts.Services;

public interface IUserSettingsService
{
    UserSettingsDataModels Load();

    void Save(UserSettingsDataModels settings);
}