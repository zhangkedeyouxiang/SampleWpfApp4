using AutoSfcGenerator.Contracts.ViewModels;
using AutoSfcGenerator.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.IO;

namespace AutoSfcGenerator.ViewModels;

public partial class ConfigEditorViewModel : ObservableObject, INavigationAware
{
    private readonly AutoSfcGenerator.Services.IPeripheralCatalogService _catalogService;
    public ObservableCollection<PeripheralConfig> ConfigRows { get; } = new();
    public IRelayCommand GetConfigurations { get; }

    [ObservableProperty]
    private string _statusText = string.Empty;

    public ConfigEditorViewModel(AutoSfcGenerator.Services.IPeripheralCatalogService catalogService)
    {
        _catalogService = catalogService;
        GetConfigurations = new RelayCommand(LoadConfigurations);
    }

    private void LoadConfigurations()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "Configs", "PeripheralsData.json");
        var result = _catalogService.Load(filePath);
        if (!result.Success)
        {
            StatusText = $"外设配置加载失败: {result.Error}";
            return;
        }

        ConfigRows.Clear();
        foreach (var peripheral in result.Items)
        {
            if (peripheral.Vendors.Count == 0)
            {
                ConfigRows.Add(new PeripheralConfig { Peripheral = peripheral.Name, Vendor = "", Type = "", Bmk = "" });
                continue;
            }
            foreach (var vendor in peripheral.Vendors)
            {
                if (vendor.Types.Count == 0)
                {
                    ConfigRows.Add(new PeripheralConfig { Peripheral = peripheral.Name, Vendor = vendor.Name, Type = "", Bmk = "" });
                    continue;
                }
                foreach (var type in vendor.Types)
                    ConfigRows.Add(new PeripheralConfig { Peripheral = peripheral.Name, Vendor = vendor.Name, Type = type.Name, Bmk = "" });
            }
        }
        StatusText = $"已加载 {result.Items.Count} 类外设，共 {ConfigRows.Count} 条配置";
    }

    public void OnNavigatedTo(object parameter) { }
    public void OnNavigatedFrom() { }
}