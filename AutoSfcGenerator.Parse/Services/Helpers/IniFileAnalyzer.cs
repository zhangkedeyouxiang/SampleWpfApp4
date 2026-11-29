//using ControlzEx.Standard;
using AutoSfcGenerator.Parse.Contracts.Services;
using AutoSfcGenerator.Parse.Models;
using System.IO;
using System.Text.RegularExpressions;

namespace AutoSfcGenerator.Services.Helpers
{
    // This is an internal helper, it doesn't need an interface and is not registered in DI.
    // It is only instantiated and used by ParseService.
    internal class IniFileAnalyzer
    {
        // We can pass and modify the results through a reference to AnalysisResult
        private readonly AnalysisIniResult _result;
        private CTSequencerData _tempResult = new CTSequencerData(); 
        private readonly string _ciPlannerIniFile;
        private readonly Regex _seqObjectPattern = new Regex(@"SeqObject(\d+)(.*)");
        private readonly Regex _actionPattern = new Regex(@"Action(\d+)(.*)");
        private readonly Regex _instancePattern = new Regex(@"Instance(\d+)(.*)");
        private readonly Regex _relationPattern = new Regex(@"Relation(\d+)$");
        private readonly Regex _nrseqobjectsPattern = new Regex(@"NrSeqObjects$");
        private readonly Regex _seqlistNrItemsPattern = new Regex(@"SeqListNrItems(CycleTimeChart|CircuitDiagram|UniversalIO)$");
        private readonly Regex _seqlistItemPattern = new Regex(@"SeqListItem(CycleTimeChart|CircuitDiagram|UniversalIO)(\d+)$");

        public IniFileAnalyzer(string ciPlannerIniFile, AnalysisIniResult result)
        {
            _ciPlannerIniFile = ciPlannerIniFile;
            _result = result;
        }
        public Dictionary<string, string> ParseValueToDict(string value)
        {
            var dict = new Dictionary<string, string>();
            var items = value.Split(',');
            foreach (var item in items)
            {
                var kv = item.Split(new[] { ':' }, 2);
                if (kv.Length == 2)
                {
                    dict[kv[0].Trim()] = kv[1].Trim();
                }
            }
            return dict;
        }
        public void Execute()
        {
            // ------------------------------------------
            //
            // All your complex `analysisIni()` logic goes here
            //
            // ------------------------------------------

            _result.DetailLogs.Add("--- IniAnalyzer Started ---");

            if (!File.Exists(_ciPlannerIniFile))
            {
                _result.IsSuccess = false;
                _result.SummaryMessage = "Analysis Failed: CiPlanner file not found.";
                _result.DetailLogs.Add($"ERROR: File not found at {_ciPlannerIniFile}");
                return; // Exit early
            }
            try
            {
                ///First: analysis ini file,get sectionLines result
                ///1. Parse the ini file to get sectionLines
                var lines = File.ReadAllLines(_ciPlannerIniFile, System.Text.Encoding.GetEncoding("gbk"));
                var inSection = false;
                var sectionLines = new List<string>();
                foreach (var line in lines)
                {
                 if (line.Trim().StartsWith("[CIROS-CTSEQUENCER DATA]"))
                 {
                  inSection = true;
                  continue;
                 }
                 if (inSection)
                 {
                  if (line.Trim().StartsWith("[") && !line.Trim().StartsWith("[CIROS-CTSEQUENCER DATA]"))
                   break;
                  sectionLines.Add(line);
                 }
                }
                
                ///Second: analysis sectionLines ,get CTSequencerData result(typedata)
                ///2.Parse sectionLines to get CTSequencerData (typedata)
                var _tempsectionLines = sectionLines.ToArray();
                foreach (var line in _tempsectionLines)
                {
                    var trimmed = line.Trim();
                    if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith(";") || !trimmed.Contains("="))
                        continue;
                
                    var parts = trimmed.Split(new[] { '=' }, 2);
                    var key = parts[0].Trim();
                    var value = parts[1].Trim();
                
                    // --- Handling top-level properties ---
                    if (key.Equals("CTSeqFileFormatVersion", StringComparison.OrdinalIgnoreCase))
                    {
                        _tempResult.CTSeqFileFormatVersion = value;
                        continue;
                    }
                    if (_nrseqobjectsPattern.IsMatch(key))
                    {
                        if (int.TryParse(value, out int nrObjects))
                        {
                            _tempResult.NrSeqObjects = nrObjects;
                        }
                        continue;
                    }
                
                    var m_nrItems = _seqlistNrItemsPattern.Match(key);
                    if (m_nrItems.Success)
                    {
                        var listType = m_nrItems.Groups[1].Value;
                        if (int.TryParse(value, out int nrItems))
                        {
                            if (listType == "CycleTimeChart") _tempResult.SeqListNrItemsCycleTimeChart = nrItems;
                            else if (listType == "CircuitDiagram") _tempResult.SeqListNrItemsCircuitDiagram = nrItems;
                            else if (listType == "UniversalIO") _tempResult.SeqListNrItemsUniversalIO = nrItems;
                        }
                        continue;
                    }
                
                    var m_listItem = _seqlistItemPattern.Match(key);
                    if (m_listItem.Success)
                    {
                        var listType = m_listItem.Groups[1].Value;
                        var itemIndex = m_listItem.Groups[2].Value;
                        var itemDict = ParseValueToDict(value);
                
                        if (listType == "CycleTimeChart") _tempResult.CycleTimeChartItems[itemIndex] = itemDict;
                        else if (listType == "CircuitDiagram") _tempResult.CircuitDiagramItems[itemIndex] = itemDict;
                        else if (listType == "UniversalIO") _tempResult.UniversalIOItems[itemIndex] = itemDict;
                        continue;
                    }
                
                    if (!key.StartsWith("SeqObject") && !key.StartsWith("SeqList"))
                    {
                        _tempResult.OtherTopLevelProperties[key] = value;
                        continue;
                    }
                
                
                    // --- Handling the SeqObject hierarchy ---
                    var m = _seqObjectPattern.Match(key);
                    if (!m.Success)
                    {
                        //_result.SummaryMessage = $"Warning: Unrecognized key '{key}''。");
                        continue;
                    }
                
                    var objIdxStr = m.Groups[1].Value;
                    if (!int.TryParse(objIdxStr, out int objIdx)) continue;
                
                    var rest = m.Groups[2].Value;
                
                    if (!_tempResult.SequencerObjects.TryGetValue(objIdxStr, out var currentSeqObject))
                    {
                        currentSeqObject = new SequencerObject { ObjectId = objIdx };
                        _tempResult.SequencerObjects[objIdxStr] = currentSeqObject;
                    }
                
                    var m2 = _actionPattern.Match(rest);
                    if (m2.Success)
                    {
                        var actIdxStr = m2.Groups[1].Value;
                        if (!int.TryParse(actIdxStr, out int actIdx)) continue;
                
                        var rest2 = m2.Groups[2].Value;
                
                        if (!currentSeqObject.Actions.TryGetValue(actIdxStr, out var currentActionObject))
                        {
                            currentActionObject = new ActionObject { ActionId = actIdx };
                            currentSeqObject.Actions[actIdxStr] = currentActionObject;
                        }
                
                        var m3 = _instancePattern.Match(rest2);
                        if (m3.Success)
                        {
                            var instIdxStr = m3.Groups[1].Value;
                            if (!int.TryParse(instIdxStr, out int instIdx)) continue;
                
                            var rest3 = m3.Groups[2].Value;
                
                            if (!currentActionObject.Instances.TryGetValue(instIdxStr, out var currentRelationInstance))
                            {
                                currentRelationInstance = new RelationInstance { Instance = instIdx };
                                currentActionObject.Instances[instIdxStr] = currentRelationInstance;
                            }
                
                            var m_rel = _relationPattern.Match(rest3);
                            if (m_rel.Success)
                            {
                                var relIdx = m_rel.Groups[1].Value;
                                currentRelationInstance.Relations[relIdx] = new RelationData(ParseValueToDict(value));
                            }
                            else if (rest3.Equals("Relations", StringComparison.OrdinalIgnoreCase))
                            {
                                var relationsValueParts = value.Split(new[] { ':' }, 2);
                                if (relationsValueParts.Length == 2 && relationsValueParts[0].Trim().Equals("nrrelations", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (int.TryParse(relationsValueParts[1].Trim(), out int nr))
                                    {
                                        currentRelationInstance.NumberOfRelations = nr;
                                    }
                                    else
                                    {
                                        _result.SummaryMessage = $"Warn: Unable to parse '{relationsValueParts[1].Trim()}' as an integer, at line: {line}";
                                    }
                                }
                                else
                                {
                                    _result.SummaryMessage = $"Warn: The value format of the 'Relations' key does not match 'nrrelations:N', located at line: {line}";
                                }
                            }
                            else if (rest3 == "")
                            {
                                var parsedDict = ParseValueToDict(value);
                                if (parsedDict.TryGetValue("start", out var startValue)) currentRelationInstance.Start = startValue;
                                if (parsedDict.TryGetValue("duration", out var durationValue)) currentRelationInstance.Duration = durationValue;
                                if (parsedDict.TryGetValue("timingelement", out var timingElementValue)) currentRelationInstance.TimingElement = timingElementValue;
                                if (parsedDict.TryGetValue("loggingelement", out var loggingElementValue)) currentRelationInstance.LoggingElement = loggingElementValue;
                                if (parsedDict.TryGetValue("chartalternative", out var chartAlternativeValue)) currentRelationInstance.ChartAlternative = chartAlternativeValue;
                                if (parsedDict.TryGetValue("logging", out var loggingValue)) currentRelationInstance.Logging = loggingValue;
                            }
                        }
                        else if (rest2.Equals("", StringComparison.OrdinalIgnoreCase))
                        {
                            var parsedDict = ParseValueToDict(value);
                            if (parsedDict.TryGetValue("type", out var typeValue)) currentActionObject.Type = typeValue;
                            if (parsedDict.TryGetValue("nrinstances", out var nrInstancesValue) && int.TryParse(nrInstancesValue, out int nrInstances))
                            {
                                currentActionObject.NrInstances = nrInstances;
                            }
                            if (parsedDict.TryGetValue("ioname", out var ioNameValue)) currentActionObject.IoName = ioNameValue;
                        }
                        else if (rest2.Equals("Props", StringComparison.OrdinalIgnoreCase))
                        {
                            var parsedDict = ParseValueToDict(value);
                            if (parsedDict.TryGetValue("changed", out var changedValue)) currentActionObject.Changed = changedValue;
                            if (parsedDict.TryGetValue("nrtransitions", out var nrTransitionsValue) && int.TryParse(nrTransitionsValue, out int nrTransitions))
                            {
                                currentActionObject.NrTransitions = nrTransitions;
                            }
                            if (parsedDict.TryGetValue("nractions", out var nrActionsValue) && int.TryParse(nrActionsValue, out int nrActions))
                            {
                                currentActionObject.NrActions = nrActions;
                            }
                        }
                    }
                    else
                    {
                        var keyname = rest.TrimStart('_');
                        if (keyname.Equals("", StringComparison.OrdinalIgnoreCase))
                        {
                            var parsedDict = ParseValueToDict(value);
                            if (parsedDict.TryGetValue("type", out var typeValue)) currentSeqObject.Type = typeValue;
                            if (parsedDict.TryGetValue("nractions", out var nrActionsValue) && int.TryParse(nrActionsValue, out int nrActions))
                            {
                                currentSeqObject.NrActions = nrActions;
                            }
                            if (parsedDict.TryGetValue("name", out var nameValue)) currentSeqObject.Name = nameValue;
                        }
                        else
                        {
                            _tempResult.OtherTopLevelProperties[$"SeqObject{objIdxStr}_{keyname}"] = value;
                        }
                    }
                }

            _result.IniResult = _tempResult;
            // Analysis complete
            _result.IsSuccess = true; 
            _result.DetailLogs.Add("Ini file check passed.");
            _result.DetailLogs.Add("--- IniAnalyzer Finished ---");
            }
            catch (System.Exception ex)
            {
                _result.IsSuccess = false;
                _result.SummaryMessage = $"Ini Analysis Exception: {ex.Message}";
                _result.DetailLogs.Add($"EXCEPTION: {ex.ToString()}");
            }

 
        }
    }
}