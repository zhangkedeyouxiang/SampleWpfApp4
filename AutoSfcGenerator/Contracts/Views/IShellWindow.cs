using System.Windows.Controls;

namespace AutoSfcGenerator.Contracts.Views;

public interface IShellWindow
{
    Frame GetNavigationFrame();

    void ShowWindow();

    void CloseWindow();
}
