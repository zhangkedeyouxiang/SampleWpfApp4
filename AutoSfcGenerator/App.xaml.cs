using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

//using AutoSfcGenerator.Activation;
using AutoSfcGenerator.Contracts.Services;
using AutoSfcGenerator.Generator.Contracts.Services;
using AutoSfcGenerator.Core.Contracts.Services;
using AutoSfcGenerator.Generator.Services;
using AutoSfcGenerator.Contracts.Views;
using AutoSfcGenerator.Core.Services;
using AutoSfcGenerator.Models;
using AutoSfcGenerator.Services;
using AutoSfcGenerator.ViewModels;
using AutoSfcGenerator.Views;
using Serilog.Sinks.Debug;
using Serilog;

namespace AutoSfcGenerator;

// For more information about application lifecycle events see https://docs.microsoft.com/dotnet/framework/wpf/app-development/application-management-overview
// For docs on using HostBuilder, see https://docs.microsoft.com/dotnet/core/extensions/generic-host
// For docs on using Microsoft.Extensions.DependencyInjection, see https://docs.microsoft.com/dotnet/core/extensions/dependency-injection
public partial class App : Application
{
    private IHost _host;

    public App()
    {
    }

    private async void OnStartup(object sender, StartupEventArgs e)
    {
        var appLocation = Path.GetDirectoryName(Assembly.GetEntryAssembly()?.Location);

        // For more information about .NET generic host see  https://docs.microsoft.com/aspnet/core/fundamentals/host/generic-host?view=aspnetcore-3.0
        _host = Host.CreateDefaultBuilder(e.Args)
                .UseSerilog((context, services, configuration) => configuration
                    .WriteTo.File("Logs/myapp-.log", rollingInterval: RollingInterval.Day) // log file config
                    .WriteTo.Debug() // Debug export config
                    .MinimumLevel.Debug()) // set minimum log level
            .ConfigureAppConfiguration(c =>
            {
                c.SetBasePath(appLocation);
            })
            .ConfigureServices(ConfigureServices)
            .Build();

        // for gbk use
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        await _host.StartAsync();
    }

    private void ConfigureServices(HostBuilderContext context, IServiceCollection services)
    {
        // TODO: Register your services, viewmodels and pages here

        // App Host
        services.AddHostedService<ApplicationHostService>();

        // Activation Handlers

        // Core Services
        services.AddSingleton<IFileService, FileService>();
        services.AddSingleton<IUserSettingsService, UserSettingsService>();

        // Services
        services.AddSingleton<IWindowManagerService, WindowManagerService>();
        services.AddSingleton<IMainService, MainService>();
        services.AddSingleton<IApplicationInfoService, ApplicationInfoService>();
        services.AddSingleton<ISystemService, SystemService>();
        services.AddSingleton<IPersistAndRestoreService, PersistAndRestoreService>();
        services.AddSingleton<IThemeSelectorService, ThemeSelectorService>();
        services.AddSingleton<IPageService, PageService>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IPeripheralDataService, MasterDataService>();
        services.AddSingleton<AutoSfcGenerator.Contracts.Services.IPlcNodeCsvService, PlcNodeCsvService>();
        services.AddSingleton<AutoSfcGenerator.Services.IPeripheralCatalogService, PeripheralCatalogService>();


        // Views and ViewModels
        services.AddSingleton<IShellWindow, ShellWindow>();
        services.AddSingleton<ShellViewModel>();

        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainPage>();

        services.AddSingleton<SettingsViewModel>();
        services.AddSingleton<SettingsPage>();

        services.AddTransient<IShellDialogWindow, ShellDialogWindow>();
        services.AddTransient<ShellDialogViewModel>();
        services.AddSingleton<ISharedDataService, SharedDataService>();
        services.AddSingleton<ConfigEditorViewModel>();
        services.AddSingleton<ConfigEditorPage>();

        services.AddSingleton<MermaidGraphViewModel>(); //AddSingleton mean only one instance
        services.AddSingleton<MermaidGraphPage>();
        services.AddTransient<ISfcGenerateService, SfcGenerateService>();
        services.AddTransient<ITcAutomationService, TcAutomationService>();
        // Configuration
        services.Configure<AppConfig>(context.Configuration.GetSection(nameof(AppConfig)));
    }

    private async void OnExit(object sender, ExitEventArgs e)
    {
        await _host.StopAsync();
        _host.Dispose();
        _host = null;
    }

    private void OnDispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        // TODO: Please log and handle the exception as appropriate to your scenario
        // For more info see https://docs.microsoft.com/dotnet/api/system.windows.application.dispatcherunhandledexception?view=netcore-3.0
    }
}
