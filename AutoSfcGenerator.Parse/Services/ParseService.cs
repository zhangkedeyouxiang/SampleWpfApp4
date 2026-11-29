using AutoSfcGenerator.Parse.Contracts.Services;
using System.Collections.Generic;
using System.IO;
//using Windows.UI.Input.Inking.Analysis;
using AutoSfcGenerator.Services.Helpers;
using AutoSfcGenerator.Parse.Services.Helpers;

namespace AutoSfcGenerator.Parse.Services
{
    public class ParseService : IParseService
    {
        public AnalysisResult Analyze(string ciPlannerFile, string oesXmlFile, float startTimeSel, float stopTimeSel, int startLine, int stopLine, string deleteLine, string addLine, float mermaidFilter)
        {
            var result = new AnalysisResult();
            var IniResult = new AnalysisIniResult();
            var IniResult2 = new AnalysisIniResult();
            var CtsResult = new AnalysisCtsResult();
            var FilterResult = new AnalysisFltResult();
            var ModxResult = new AnalysisModxResult();
            var XmlResult = new AnalysisXmlResult();

            if (startTimeSel >= stopTimeSel)
            {
              result.DetailLogs.Add("startTimeSel should smaller than stopTimeSel");
              return result;
            }
            if (startLine >= stopLine)
            {
              result.DetailLogs.Add("startLine should smaller than stopLine");
              return result;
            }
            if (mermaidFilter <= 0)
            {
                result.DetailLogs.Add("Mermain filter value too samll");
                return result;
            }
            if ((!File.Exists(ciPlannerFile)) || !File.Exists(oesXmlFile))
            {
                result.DetailLogs.Add("ciPlannerFile/oesXmlFile not found,prepare setting data");
                return result;
            }

            string ciPlannerFileFolder = ciPlannerFile.Replace(".modx", "");
            string filePathIni = $"{ciPlannerFileFolder}.ini";
            string filePathCts = $"{ciPlannerFileFolder}.cts";

            if ((!File.Exists(filePathIni)) || !File.Exists(filePathCts))
            {
                result.DetailLogs.Add("filePathIni/filePathCts not found");
                return result;
            }
            // ------------------------------------------
            //
            // Your AnalysisCt logic is now clearly dispatched
            //
            // ------------------------------------------

            // 1. "Split ini file" first helper and execute
            var iniAnalyzer = new IniFileAnalyzer(filePathIni, IniResult);
            iniAnalyzer.Execute();
            // If the first step fails, we can return early
            if (!IniResult.IsSuccess) return result;
            result.DetailLogs.AddRange(IniResult.DetailLogs);
            result.DetailLogs.Add("--- ini file Analyzer done ---");

            // 2. (Split cts file) "new" second helper and execute
            var iniAnalyzer2 = new IniFileAnalyzer(filePathCts, IniResult2);
            iniAnalyzer2.Execute();
            if (!IniResult2.IsSuccess) return result;
            result.DetailLogs.AddRange(IniResult2.DetailLogs);
            result.DetailLogs.Add("--- cts file Analyzer done ---");

            // 3. (Get relation data based on time) "new" third helper and execute
            var ctsAnalyzer = new CtsFileAnalyzer(IniResult.IniResult, CtsResult,  startTimeSel,  stopTimeSel);
            ctsAnalyzer.Execute();
            if (!CtsResult.IsSuccess) return result;
            result.DetailLogs.AddRange(CtsResult.DetailLogs);
            result.RelationData = CtsResult.CtsResult;
            result.DetailLogs.Add("--- relation file get done ---");

            // 4. (Filter relation data based on line numbers) "new" fourth helper and execute
            var FltAnalyzer = new FilterByLine(IniResult2.IniResult,CtsResult.CtsResult, FilterResult, startLine,stopLine,deleteLine,addLine);
            FltAnalyzer.Execute();
            if (!FilterResult.IsSuccess) return result;
            result.RelationData = FilterResult.FltResult;
            result.DetailLogs.AddRange(FilterResult.DetailLogs);
            result.DetailLogs.Add("---Line filter done ---");

            // 5. (Fill in comments based on modx file) "new" fifth helper and execute
            var modxAnalyzer = new ModxFileAnalyzer(ciPlannerFile,FilterResult.FltResult, ModxResult);
            modxAnalyzer.Execute();
            if (!ModxResult.IsSuccess) return result;
            result.RelationData = ModxResult.ModxResult;
            result.DetailLogs.AddRange(ModxResult.DetailLogs);
            result.DetailLogs.Add("--- analysis modx file for integrate comments done ---");

            // 6. (Fill in Bmk based on oes/cps and generate mermaid diagram) "new" sixth helper and execute
            var xmlAnalyzer = new XmlFileAnalyzer(oesXmlFile, mermaidFilter, FilterResult.FltResult, XmlResult);
            xmlAnalyzer.Execute();
            if (!XmlResult.IsSuccess) return result;
            result.RelationData = XmlResult.XmlResult;
            result.TableMermaidGraph = XmlResult.TableMermaidGraph;
            result.DetailLogs.AddRange(XmlResult.DetailLogs);
            result.DetailLogs.Add("--- Oes xml file integrade/Generate mermain code done ---");

            // 4. Summarize the final results
            if (result.IsSuccess) 
            {
                result.IsSuccess = true;
                result.SummaryMessage = "Analysis Completed Successfully.";
                result.DetailLogs.Add("--- Analysis Finished ---");
            }
            
            return result;
        }
    }
}
