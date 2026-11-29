using AutoSfcGenerator.Contracts.Services;
using AutoSfcGenerator.Services;
using AutoSfcGenerator.ViewModels;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace AutoSfcGenerator.Views;

public partial class MainPage : Page
{
  private WebView2FlowchartEditor _flowchartEditor;
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Loaded += MainPage_Loaded;
    }

    private void PlcNodeAction_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs args)
    {
        if (!PlcNodesDataGrid.CommitEdit(DataGridEditingUnit.Cell, true) ||
            !PlcNodesDataGrid.CommitEdit(DataGridEditingUnit.Row, true))
        {
            args.Handled = true;
            MessageBox.Show("请先修正 PLC 节点表格中的无效值。", "PLC 节点", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void PlcNodeTypeFilter_PreviewGotKeyboardFocus(object sender, System.Windows.Input.KeyboardFocusChangedEventArgs args)
    {
        if (!PlcNodesDataGrid.CommitEdit(DataGridEditingUnit.Cell, true) ||
            !PlcNodesDataGrid.CommitEdit(DataGridEditingUnit.Row, true))
        {
            args.Handled = true;
            MessageBox.Show("请先修正 PLC 节点表格中的无效值。", "PLC 节点", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void PlcNodesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs args)
    {
        if (!ReferenceEquals(args.OriginalSource, PlcNodesDataGrid)) return;

        if (PlcNodesDataGrid.SelectedItem != null)
            PlcNodesDataGrid.ScrollIntoView(PlcNodesDataGrid.SelectedItem);
    }
private async void MainPage_Loaded(object sender, RoutedEventArgs e)
    {
        // 只需在页面首次加载时初始化一次
        if (_flowchartEditor == null && DataContext is MainViewModel vm)
        {
            // 1. 创建编辑器服务并挂载 XAML 中的 DiagramView 控件
            _flowchartEditor = new WebView2FlowchartEditor(DiagramView);
            
            try
            {
                // 2. 初始化 WebView2 环境和前端资源加载
                await _flowchartEditor.InitializeAsync();
                
                // 3. 将初始化完成的服务交给 ViewModel
                await vm.InitializeEditorServiceAsync(_flowchartEditor);
            }
            catch (System.Exception ex)
            {
                vm.SharedLogs.Add($"[Editor Initialization Error] {ex}");
                _flowchartEditor = null;
                MessageBox.Show($"图形引擎加载失败: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
