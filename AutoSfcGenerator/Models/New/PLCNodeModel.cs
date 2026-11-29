using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Text;
using System.Threading.Tasks;
using AutoSfcGenerator.Core.Models;
namespace AutoSfcGenerator.Models
{

/// <summary>
/// PLC 节点类型枚举
/// </summary>
public enum PlcNodeType
{
    CallSequence,
    Reserve,
    Action,
    CallUnit,
    WaitIo,
    WaitBool,
    Delay,
    SelectVariable
}

/// <summary>
/// PLC 节点数据模型
/// </summary>
public class PlcNodeModel : INotifyPropertyChanged
{
    private string _id = string.Empty;
    private PlcNodeType _nodeType = PlcNodeType.CallSequence;
    private string _name = string.Empty;
    private string _bmk = string.Empty;
    private int? _commandIdx = 0;
    private string _comment = string.Empty;
    private string _peripheral = string.Empty;
    private string _vendor = string.Empty;
    private string _type = string.Empty;
    private IReadOnlyList<PeripheralDefinition> _peripheralCatalog = Array.Empty<PeripheralDefinition>();

    /// <summary>
    /// 支持的所有节点类型选项（供 DataGrid 绑定下拉框等使用）
    /// </summary>
    public static IReadOnlyList<PlcNodeType> AvailableTypes { get; } = Enum.GetValues<PlcNodeType>();

    public PlcNodeModel()
    {
    }

    public PlcNodeModel(string id, PlcNodeType nodeType, string? name = null, string? bmk = null, int commandIdx = 0, string? comment = null)
    {
        _id = id;
        _nodeType = nodeType;
        _bmk = bmk ?? string.Empty;
        _commandIdx = commandIdx;
        _name = name ?? string.Empty;
        _comment = comment ?? string.Empty;
    }

    /// <summary>
    /// 节点编号 / Id (number as string)
    /// </summary>
    public string Id
    {
        get => _id;
        set
        {
            if (_id != value)
            {
                _id = value ?? string.Empty;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// 节点类型枚举: CallSequence, Reserve, Action, CallUnit, WaitIo, WaitBool, Delay, SelectVariable
    /// </summary>
    public PlcNodeType NodeType
    {
        get => _nodeType;
        set
        {
            if (_nodeType != value)
            {
                _nodeType = value;
                if (!CanSelectPeripheral)
                {
                    Peripheral = string.Empty;
                    Vendor = string.Empty;
                    Type = string.Empty;
                }
                OnPropertyChanged();
                OnPropertyChanged(nameof(Name));
                OnPropertyChanged(nameof(CanSelectPeripheral));
            }
        }
    }

    /// <summary>
    /// 节点名称：若 NodeType 为 Action，则 Name 自动为 BMK + '_' + CommandIdx
    /// </summary>
    public string Name
    {
        get
        {
            if (_nodeType == PlcNodeType.Action)
            {
                return string.IsNullOrWhiteSpace(BMK) ? _name :
                    CommandIdx.HasValue ? $"{BMK}_{CommandIdx}" : BMK;
            }
            return _name;
        }
        set
        {
            var newVal = value ?? string.Empty;
            if (_nodeType == PlcNodeType.Action)
            {
                // 如果是 Action 类型且输入包含下划线，智能同步解析出 BMK 与 CommandIdx
                if (!string.IsNullOrWhiteSpace(newVal) && newVal.Contains('_') &&
                    int.TryParse(newVal[(newVal.LastIndexOf('_') + 1)..], out int idx))
                {
                    int lastUnderscore = newVal.LastIndexOf('_');
                    BMK = newVal.Substring(0, lastUnderscore);
                    CommandIdx = idx;
                }
                _name = newVal;
            }
            else
            {
                _name = newVal;
            }
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// 电气代号 (Electrical code，例如 "Wp102M101")
    /// </summary>
    public string BMK
    {
        get => _bmk;
        set
        {
            var newVal = value ?? string.Empty;
            if (_bmk != newVal)
            {
                _bmk = newVal;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Bmk));
                if (_nodeType == PlcNodeType.Action)
                {
                    OnPropertyChanged(nameof(Name));
                }
            }
        }
    }

    /// <summary>
    /// 动作命令索引 (corresponding NodeType-Action)
    /// </summary>
    public int? CommandIdx
    {
        get => _commandIdx;
        set
        {
            if (_commandIdx != value)
            {
                _commandIdx = value;
                OnPropertyChanged();
                if (_nodeType == PlcNodeType.Action)
                {
                    OnPropertyChanged(nameof(Name));
                }
            }
        }
    }

    [JsonIgnore]
    public string Bmk
    {
        get => BMK;
        set => BMK = value;
    }

    [JsonIgnore]
    public bool CanSelectPeripheral => NodeType == PlcNodeType.Action;

    public string Peripheral
    {
        get => _peripheral;
        set
        {
            var newVal = CanSelectPeripheral ? value ?? string.Empty : string.Empty;
            if (_peripheral == newVal) return;
            _peripheral = newVal;
            Vendor = string.Empty;
            Type = string.Empty;
            OnPropertyChanged();
            OnPropertyChanged(nameof(VendorOptions));
            OnPropertyChanged(nameof(TypeOptions));
        }
    }

    public string Vendor
    {
        get => _vendor;
        set
        {
            var newVal = CanSelectPeripheral ? value ?? string.Empty : string.Empty;
            if (_vendor == newVal) return;
            _vendor = newVal;
            Type = string.Empty;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TypeOptions));
        }
    }

    public string Type
    {
        get => _type;
        set
        {
            var newVal = CanSelectPeripheral ? value ?? string.Empty : string.Empty;
            if (_type == newVal) return;
            _type = newVal;
            OnPropertyChanged();
        }
    }

    [JsonIgnore]
    public IReadOnlyList<string> PeripheralOptions => new[] { string.Empty }
        .Concat(_peripheralCatalog.Select(item => item.Name)).Distinct().ToArray();

    [JsonIgnore]
    public IReadOnlyList<string> VendorOptions => new[] { string.Empty }
        .Concat(_peripheralCatalog.FirstOrDefault(item => item.Name == Peripheral)?.Vendors
            .Select(item => item.Name) ?? Enumerable.Empty<string>()).Distinct().ToArray();

    [JsonIgnore]
    public IReadOnlyList<string> TypeOptions => new[] { string.Empty }
        .Concat(_peripheralCatalog.FirstOrDefault(item => item.Name == Peripheral)?.Vendors
            .FirstOrDefault(item => item.Name == Vendor)?.Types.Select(item => item.Name)
            ?? Enumerable.Empty<string>()).Distinct().ToArray();

    public void SetPeripheralCatalog(IReadOnlyList<PeripheralDefinition> catalog)
    {
        _peripheralCatalog = catalog;
        OnPropertyChanged(nameof(PeripheralOptions));
        OnPropertyChanged(nameof(VendorOptions));
        OnPropertyChanged(nameof(TypeOptions));
    }

    public string Comment
    {
        get => _comment;
        set
        {
            var newVal = value ?? string.Empty;
            if (_comment != newVal)
            {
                _comment = newVal;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

}
