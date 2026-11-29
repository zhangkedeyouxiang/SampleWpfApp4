using AutoSfcGenerator.Models;
using System.Collections.ObjectModel;
using AutoSfcGenerator.Core.Models;

namespace AutoSfcGenerator.Models
{
    /// <summary>
    /// Represents the complete data structure for a saved project.
    /// </summary>
    public class ProjectShareDataModels
    {
        public string OesXmlConfigPath { get; set; }
        public string ExportXmlFilePath { get; set; }
        public string TwinCatFilePath { get; set; }
        public string DefaultTwinCatFolderPath { get; set; }
        public TwinCatIDEType TwinCatTypeSel { get; set; }
        public PlcOpenSequenceFolderType PlcOpenSequenceFolderSel { get; set; }
        public ObservableCollection<OpConItem> OpConItems { get; set; }
        public ObservableCollection<PlcNodeModel> PlcNodes { get; set; } = new();
    }
}