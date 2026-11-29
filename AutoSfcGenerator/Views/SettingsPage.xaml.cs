using System.Windows.Controls;

using AutoSfcGenerator.ViewModels;

namespace AutoSfcGenerator.Views;

public partial class SettingsPage : Page
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
