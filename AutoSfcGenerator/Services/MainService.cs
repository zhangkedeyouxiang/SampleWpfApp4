using AutoSfcGenerator.Contracts.Services;
using AutoSfcGenerator.Core.Contracts.Services;
using AutoSfcGenerator.Generator.Contracts.Services;
using AutoSfcGenerator.Core.Models;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using System.IO;
namespace AutoSfcGenerator.Services;
public class MainService : ObservableObject,IMainService
{
    private readonly ITcAutomationService _automationService;
    private readonly ISfcGenerateService _sfcGenerateService;

    public ObservableCollection<string> SharedLogs { get; } = new ObservableCollection<string>();

    private string _sfcPousName = "MainSFC";
    private string _sfcXmlImportPath  ;
    private string _sfcFileExportPath ;
    private string _sharedStatus = "Ready";
    private string _selectedTwinCatType;
    private List<RelationsSummaryRow> _dataGridTable;
    public ObservableCollection<string> TwinCatTypes { get; } = new ObservableCollection<string>();
    private string _mermaidGraphCodeFromTable ="graph TD\r\n    A[receive] --> B{Urgent}\r\n    B -- \"YES\" --> C[FastMove]\r\n    C --> D[Warehouse]";

    public string SharedStatus { get => _sharedStatus; set => SetProperty(ref _sharedStatus, value); }
    public string SfcPousName { get => _sfcPousName; set => SetProperty(ref _sfcPousName, value); }
    public string SfcXmlImportPath { get => _sfcXmlImportPath; set => SetProperty(ref _sfcXmlImportPath, value); }
    public string SfcFileExportPath { get => _sfcFileExportPath; set => SetProperty(ref _sfcFileExportPath, value); }
    public string SelectedTwinCatType { get => _selectedTwinCatType; set => SetProperty(ref _selectedTwinCatType, value); }
    public List<RelationsSummaryRow> DataGridTable { get => _dataGridTable; set => SetProperty(ref _dataGridTable, value); }
    public string MermaidGraphCodeFromTable { get => _mermaidGraphCodeFromTable; set => SetProperty(ref _mermaidGraphCodeFromTable, value); }


    public MainService( ISfcGenerateService sfcGenerateService, ITcAutomationService automationService)
    {
        _sfcGenerateService = sfcGenerateService;
        _automationService = automationService;

        SharedLogs.Add("SharedDataService Initialized.");
    }
    public void Generate(string startTime, string stopTime, string startLine, string stopLine, string addLine, string deleteLine)
    {
        // Add logic for Generate here
    }

    public void Analyze(string startTime, string stopTime)
    {
        // Add logic for Analyze here
    }
    public void GetModetree(string startTime, string stopTime)
    {
    }
    public async Task<List<string>> OpenTwincat(string projectPath,TwinCatIDEType twinCatTypeSel)
    {
        //SharedStatus = "Initializing Twincat Environment...";
        SharedLogs.Add("Initializing Twincat Environment...");
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string tempPlcPath = Path.Combine(baseDir, "Tool", "BeckHoffPlatform2.tpzip");

        SharedLogs.Add($"Project Path: {projectPath}");

            // lambda 
            // msg AutomationService
        bool success = await _automationService.InitializeProjectAsync(
            projectPath,
            tempPlcPath,
            twinCatTypeSel,
            (msg) =>
            {
                // UI ObservableCollection
                App.Current.Dispatcher.Invoke(() => SharedLogs.Add(msg));
            }
        );

        if (success)
        {
            SharedLogs.Add("Twincat Opened Successfully.");
            SharedStatus = "Twincat Opened Successfully.";
            return SharedLogs.ToList();
        }
        else
        {
            SharedLogs.Add("Twincat Open Failed.");
            SharedStatus = "Twincat Open Failed.";
            return SharedLogs.ToList();
        }
    }
    public async Task<List<string>> ImportTwincat(string sfcFilePath,string projectPath,TwinCatIDEType twinCatTypeSel,string targetSubFolder = null)
    {
        SharedLogs.Add("Import sfc.xml to Twincat Environment...");

        SharedLogs.Add($"Sfc.xml Path: {sfcFilePath}");

        // lambda 
        // msg AutomationService 
        bool success = await _automationService.ImportProjectAsync(
            sfcFilePath,
            projectPath,
            twinCatTypeSel,
            (msg) =>
            {
                // UI ObservableCollection
                App.Current.Dispatcher.Invoke(() => SharedLogs.Add(msg));
            },
            targetSubFolder
        );

        if (success)
        {
            SharedStatus = "Twincat import Successfully.";
            return SharedLogs.ToList();
        }
        else
        {
            SharedStatus = "Twincat import Failed.";
            return SharedLogs.ToList();
        }
    }
}