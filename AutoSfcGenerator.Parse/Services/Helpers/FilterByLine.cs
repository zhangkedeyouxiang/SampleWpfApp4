using AutoSfcGenerator.Parse.Contracts.Services;
using AutoSfcGenerator.Parse.Models;
using AutoSfcGenerator.Core.Models;
using System.IO;
//using System.Printing;

namespace AutoSfcGenerator.Parse.Services.Helpers
{
    // This is an internal helper, it doesn't need an interface and is not registered in DI.
    // It is only instantiated and used by ParseService.
    internal class FilterByLine
    {
        // We can pass and modify the results through a reference to AnalysisResult
        private List<RelationsSummaryRow> _tempResult = new List<RelationsSummaryRow>(); 
        private readonly List<RelationsSummaryRow> _relationsList;
        private readonly CTSequencerData _ctSequencerData;
        private readonly AnalysisFltResult _result;
        private readonly int _startLine;
        private readonly int _stopLine;
        private readonly string _deleteLine;
        private readonly string _addLine;

        public FilterByLine(CTSequencerData ctSequencerData,List<RelationsSummaryRow> relationsList, AnalysisFltResult result,int startLine, int stopLine,string deleteLine, string addLine)
        {
            _relationsList = relationsList;
            _ctSequencerData = ctSequencerData;
            _startLine = startLine;
            _stopLine = stopLine;
            _deleteLine = deleteLine;
            _addLine = addLine;
            _result = result;
        }

        public void Execute()
        {
            var CtDataList = new List<CtsData>();
            var _tempResult = new List<RelationsSummaryRow>();
            // ------------------------------------------
            //
            // All your complex `filter analysis()` logic goes here
            //
            // ------------------------------------------

            ///1. get cts data base on CTSequencerData
            // 1. Get cts data based on CTSequencerData
            _result.DetailLogs.Add("\n--- seq object cts Summary Table ---");
            if (_ctSequencerData.NrSeqObjects > 0)
            {
             _result.DetailLogs.Add($"{"ID number",-7} | {"seqobject ctsName"}");
             _result.DetailLogs.Add("--------|----------");
             foreach (var row in _ctSequencerData.SequencerObjects.OrderBy(kvp => kvp.Key))
             {
              var seqObject = row.Value;
              _result.DetailLogs.Add($"{seqObject.ObjectId,-7} | {seqObject.Name ?? "unkownObject"}");
              if (seqObject.NrActions > 0)
                 { 
                   for (int index = 0; index < seqObject.NrActions; index++)
                   {
                    var actionKey = index.ToString();
                    if (seqObject.Actions.TryGetValue(actionKey, out var actionObject))
                    {
                     CtDataList.Add(new CtsData
                     {
                      Id = seqObject.ObjectId + 1 + index,
                      ObjectName = seqObject.Name,
                      Bmk = "",
                      Comments = seqObject.Name + "_" + index.ToString()
                     });
                    }
               }
              }
              else
               CtDataList.Add(new CtsData
               {
                Id = seqObject.ObjectId + 1,
                ObjectName = seqObject.Name,
                Bmk = "",
                Comments = seqObject.Name + "_" + seqObject.NrActions.ToString()
               });
             }
            }
            else
            {
             _result.DetailLogs.Add("Cann't find Action: nrinstances > 0 .");
             return; // 
            }

            ///2. Filter seqDataListCts based on the selected row number to get minusSeqDataList.
            // 2. Filter CtDataList based on the selected row numbers to get minusSeqDataList
            string minusString = _deleteLine.Replace(" ", "");
            var minusIdItem = minusString.Split(',');
            string addString = _addLine.Replace(" ", "");
            var addIdItem = addString.Split(',');
            var _minusSeqDataList = new List<CtsData>();
            foreach (var row in CtDataList)
            {
             if (row.Id >= _startLine && row.Id <= _stopLine && !minusIdItem.Contains(row.Id.ToString()) || addIdItem.Contains(row.Id.ToString()))
             {
              _minusSeqDataList.Add(row);
              _result.DetailLogs.Add($"{row.Id,-7} | {row.ObjectName,20} | {row.Comments,-12}");
             }
            }

            //3. RelationsSummaryRow based on minusSeqDataList to get final _tempResult.
            //3. Filter RelationsSummaryRow based on minusSeqDataList to get the final _tempResult
            if (_relationsList == null || _minusSeqDataList == null)
            {
                return;
            }
            
            // 3.1. Create a HashSet containing all valid ObjectNames for fast lookup.
            var validObjectNames = new HashSet<string>(
                _minusSeqDataList.Select(csv => csv.Comments).Where(name => !string.IsNullOrEmpty(name))
            );
            
            // If there are no valid matching targets, return an empty list directly.
            if (validObjectNames.Count == 0)
            {
                return ;
            }
            
            // 3.2. Use LINQ's Where method to filter relationsDataList
            var matchingRows = _relationsList.Where(relation =>
            {
                // Safety check: skip null or empty ObjectNameActionIoName
                if (string.IsNullOrEmpty(relation.ObjectNameActionIoName))
                {
                    return false;
                }
             string keyToMatch = relation.ObjectNameActionIoName;
             // Check if this Key exists in our HashSet
             return validObjectNames.Contains(keyToMatch);
            }).ToList();

            _result.FltResult = matchingRows;
            // Analysis complete
            _result.IsSuccess = true; 

            // ... Simulate Cts analysis logic ...
            _result.DetailLogs.Add("Cts file check passed.");
            _result.DetailLogs.Add("--- CtsAnalyzer Finished ---");
        }
    }
}