using AutoSfcGenerator.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using AutoSfcGenerator.Core.Models;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSfcGenerator.Contracts.Services
{
    // this is a global shared service, used to manage your "Base" data and business logic
    // we will register it as Singleton
    public interface ISharedDataService : INotifyPropertyChanged
    {
        // property: a shared status that all ViewModels can bind to
        string SharedStatus { get; }

        // property: a shared log list that all ViewModels can bind to
        ObservableCollection<string> SharedLogs { get; }

        //List<RelationsSummaryRow> DataGridTable {get;set; } // DataGrid's source data
        string MermaidGraphCodeFromTable { get; set; }

        void ClearLogs();
    }
}
