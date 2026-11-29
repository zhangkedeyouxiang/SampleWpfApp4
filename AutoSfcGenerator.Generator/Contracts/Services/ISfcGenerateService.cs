using AutoSfcGenerator.Generator.Models;
using AutoSfcGenerator.Core.Models;
using System;
using System.Collections.Generic;

namespace AutoSfcGenerator.Generator.Contracts.Services
{
    // this is a "expert" service ,specificly responsible for generate the sfc.xml
    public interface ISfcGenerateService
    {
        SfcGenerateResult SfcGenerate( string PouName, List<RelationsSummaryRow> calculateRelationsData, string mermaidGraph, List<PeripheralConfig> currentConfigurations,string generateFilePath,string sequenceTreeFolder);
    }

    public class SfcPouPrepareResult
    {
        public bool IsSuccess { get; set; }
        public string SummaryMessage { get; set; }
        public List<string> DetailLogs { get; set; } = new List<string>();
        public Project SfcPouResult { get; set; }
    }
    public class SfcPouGenerateResult
    {
        public bool IsSuccess { get; set; }
        public string SummaryMessage { get; set; }
        public List<string> DetailLogs { get; set; } = new List<string>();
        public Project SfcProjectResult { get; set; }
    }
    public class SfcGenerateResult
    {
        public bool IsSuccess { get; set; }
        public string SummaryMessage { get; set; }
        public List<string> DetailLogs { get; set; } = new List<string>();
        public string GeneratePath { get; set; } 
    }
}
