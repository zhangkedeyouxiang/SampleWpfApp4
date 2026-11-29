using AutoSfcGenerator.Core.Models;
using AutoSfcGenerator.Parse.Models;
using System;
using System.Collections.Generic;

namespace AutoSfcGenerator.Parse.Contracts.Services
{
    // this is a "expert" service ,specifically responsible for the all the complex logic of AnalysisCt
    public interface IParseService
    {
        // We can gather all the parameters and pass them to it
        // For simplicity,let's assume it return a result object
        AnalysisResult Analyze(string ciPlannerFile, string oesXmlFile, float startTimeSel, float stopTimeSel,int startLine, int stopLine,string deleteLine, string addLine,float mermaidFilter);
    }

    // (Optional,but recommanded) use a result class to encapsulate the output
    public class AnalysisResult
    {
        public bool IsSuccess { get; set; }
        public string SummaryMessage { get; set; }
        public List<string> DetailLogs { get; set; } = new List<string>();
        public List<RelationsSummaryRow> RelationData { get; set; } = new List<RelationsSummaryRow>();
        public string TableMermaidGraph { get; set; } 
    }
    public class AnalysisIniResult
    {
        public bool IsSuccess { get; set; }
        public string SummaryMessage { get; set; }
        public List<string> DetailLogs { get; set; } = new List<string>();
        public CTSequencerData IniResult { get; set; } 
    }
    public class AnalysisCtsResult
    {
        public bool IsSuccess { get; set; }
        public string SummaryMessage { get; set; }
        public List<string> DetailLogs { get; set; } = new List<string>();
        public List<RelationsSummaryRow> CtsResult { get; set; } 
    }
    public class AnalysisModxResult
    {
        public bool IsSuccess { get; set; }
        public string SummaryMessage { get; set; }
        public List<string> DetailLogs { get; set; } = new List<string>();
        public List<RelationsSummaryRow> ModxResult { get; set; } 
    }
    public class AnalysisFltResult
    {
        public bool IsSuccess { get; set; }
        public string SummaryMessage { get; set; }
        public List<string> DetailLogs { get; set; } = new List<string>();
        public List<RelationsSummaryRow> FltResult { get; set; } 
    }
    public class AnalysisXmlResult
    {
        public bool IsSuccess { get; set; }
        public string SummaryMessage { get; set; }
        public List<string> DetailLogs { get; set; } = new List<string>();
        public List<RelationsSummaryRow> XmlResult { get; set; } 
        public string TableMermaidGraph { get; set; } 
    }
}
