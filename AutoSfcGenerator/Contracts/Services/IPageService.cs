using System.Windows.Controls;

namespace AutoSfcGenerator.Contracts.Services;

public interface IPageService
{
    Type GetPageType(string key);

    Page GetPage(string key);
}
