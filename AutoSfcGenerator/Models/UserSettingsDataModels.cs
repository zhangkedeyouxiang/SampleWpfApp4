namespace AutoSfcGenerator.Models;
using AutoSfcGenerator.Core.Models;

public class UserSettingsDataModels
{
    public string OesXmlFilePath { get; set; }
    public string ExportXmlFilePath { get; set; }
    public string TwinCatFilePath { get; set; }
    public string DefaultTwinCatFolderPath { get; set; }
    public TwinCatIDEType TwinCatTypeSel { get; set; } = TwinCatIDEType.VS2013;
    public PlcOpenSequenceFolderType PlcOpenSequenceFolderSel { get; set; } = PlcOpenSequenceFolderType.NEW_ADD_TREE;
}