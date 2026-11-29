using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using Microsoft.Win32; // 用于 OpenFileDialog
using AutoSfcGenerator.Contracts.Services;
using AutoSfcGenerator.Core.Models;
using System;
using System.Collections.ObjectModel;
using System.IO; // 用于 Path
using System.Printing;
using System.Threading.Tasks;

namespace AutoSfcGenerator.Services
{
    // this is ISharedDataService specific implementation
    public class SharedDataService : ObservableObject, ISharedDataService
    {

        private string _sharedStatus = "Ready";
        public string SharedStatus
        {
            get => _sharedStatus;
            private set => SetProperty(ref _sharedStatus, value);
        }

        public ObservableCollection<string> SharedLogs { get; } = new ObservableCollection<string>();

        // --- Field with new attribute ---

        private List<PeripheralConfig> _bmkConfiguration;
        //private List<RelationsSummaryRow> _dataGridTable;
        private string _mermaidGraphCodeFromTable ="graph TD\r\n    A[receive] --> B{Urgent}\r\n    B -- \"YES\" --> C[FastMove]\r\n    C --> D[Warehouse]";

        // --- Field with implementation ---
        public List<PeripheralConfig> BmkConfiguration { get => _bmkConfiguration; set => SetProperty(ref _bmkConfiguration, value); }
        public string MermaidGraphCodeFromTable { get => _mermaidGraphCodeFromTable; set => SetProperty(ref _mermaidGraphCodeFromTable, value); }

        // constructor inject new AutomationService
        public SharedDataService()
        {

            SharedLogs.Add("SharedDataService Initialized.");
        }

        public void ClearLogs()
        {
            SharedLogs.Clear();
            SharedLogs.Add("Logs Cleared.");
            SharedStatus = "Ready";
        }
    }
}