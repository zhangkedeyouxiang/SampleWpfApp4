using System.Windows;
using System.Windows.Controls;
using AutoSfcGenerator.ViewModels;
using AutoSfcGenerator.Models;

namespace AutoSfcGenerator.Views;

public partial class NodeNameDialog : Window
{
    public NodeNameDialog(NodeNameDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.CloseRequested += OnCloseRequested;
        Closed += (sender, args) => viewModel.CloseRequested -= OnCloseRequested;
        Loaded += (sender, args) =>
        {
            NameTextBox.Focus();
            NameTextBox.SelectAll();
        };
    }

    private void NodesTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> args)
    {
        if (args.NewValue is PlcNodeModel node && DataContext is NodeNameDialogViewModel viewModel)
            viewModel.NodeLabel = node.Name;
    }

    private void OnCloseRequested(object sender, bool confirmed) => DialogResult = confirmed;
}