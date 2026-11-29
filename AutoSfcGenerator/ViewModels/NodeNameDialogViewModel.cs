using AutoSfcGenerator.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AutoSfcGenerator.ViewModels;

public class NodeNameDialogViewModel : ObservableObject
{
    private string _nodeLabel;
    private readonly Dictionary<string, PlcNodeModel> _nodesByName;
    public IReadOnlyList<PlcNodeModel> PlcNodes { get; }
    public IReadOnlyList<IGrouping<PlcNodeType, PlcNodeModel>> PlcNodeGroups { get; }
    public IRelayCommand ConfirmCommand { get; }
    public IRelayCommand CancelCommand { get; }
    public event EventHandler<bool> CloseRequested;

    public NodeNameDialogViewModel(IEnumerable<PlcNodeModel> nodes, string currentLabel)
    {
        PlcNodes = nodes.ToArray();
        PlcNodeGroups = PlcNodes.GroupBy(node => node.NodeType).OrderBy(group => group.Key).ToArray();
        _nodesByName = new Dictionary<string, PlcNodeModel>(StringComparer.OrdinalIgnoreCase);
        foreach (var node in PlcNodes)
        {
            if (!string.IsNullOrEmpty(node.Name))
                _nodesByName.TryAdd(node.Name, node);
        }
        _nodeLabel = currentLabel;
        ConfirmCommand = new RelayCommand(() => CloseRequested?.Invoke(this, true), () => !string.IsNullOrWhiteSpace(NodeLabel));
        CancelCommand = new RelayCommand(() => CloseRequested?.Invoke(this, false));
    }

    public string NodeLabel
    {
        get => _nodeLabel;
        set
        {
            if (!SetProperty(ref _nodeLabel, value)) return;
            OnPropertyChanged(nameof(CommentPreview));
            ConfirmCommand.NotifyCanExecuteChanged();
        }
    }

    public string CommentPreview
    {
        get
        {
            if (string.IsNullOrEmpty(NodeLabel) || !_nodesByName.TryGetValue(NodeLabel, out var node))
                return string.Empty;

            return $"备注：{(string.IsNullOrWhiteSpace(node.Comment) ? "无" : node.Comment)}";
        }
    }
}