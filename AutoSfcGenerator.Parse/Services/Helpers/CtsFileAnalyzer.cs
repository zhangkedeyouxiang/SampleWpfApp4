using AutoSfcGenerator.Parse.Contracts.Services;
using AutoSfcGenerator.Core.Models;
using AutoSfcGenerator.Parse.Models;
using System.IO;

namespace AutoSfcGenerator.Parse.Services.Helpers
{
    // This is an internal helper, it doesn't need an interface and is not registered in DI.
    // It is only instantiated and used by ParseService.
    internal class CtsFileAnalyzer
    {
        // We can pass and modify the results through a reference to AnalysisResult
        private List<RelationsSummaryRow> _tempResult = new List<RelationsSummaryRow>(); 
        private readonly AnalysisCtsResult  _result;
        private readonly CTSequencerData _ctSequencerData;
        private readonly float _startTimeSel;
        private readonly float _stopTimeSel;

        public CtsFileAnalyzer(CTSequencerData ctSequencerData, AnalysisCtsResult result, float startTimeSel, float stopTimeSel)
        {
            _ctSequencerData = ctSequencerData;
            _startTimeSel = startTimeSel;
            _stopTimeSel = stopTimeSel;
            _result = result;
        }

        public void Execute()
        {

           
        var actionSummaries = new List<ActionSummaryRow>();
        int actionSerialNumberCounter = 1;
        int relationsSerialNumberCounter = 1;

        _result.SummaryMessage = "\n--- Traverse all SeqObject and collect table data ---";
        for (int i = 0; i < _ctSequencerData.NrSeqObjects; i++)
        {
            string objKey = i.ToString();
            if (_ctSequencerData.SequencerObjects.TryGetValue(objKey, out var currentSeqObject))
            {
                foreach (var actionKvp in currentSeqObject.Actions)
                {
                    var currentActionObject = actionKvp.Value;
                    string objectName = currentSeqObject.Name ?? "unknow object";
                    string actionType = currentActionObject.Type.ToString() ?? "unknow object";
                    string actionIoName = currentActionObject.ActionId.ToString() ?? "unknow IO";
                    string objectActionCombinedName = $"{objectName}_{actionIoName}";

                    if (currentActionObject.NrInstances > 0)
                    {
                        actionSummaries.Add(new ActionSummaryRow
                        {
                            Number = actionSerialNumberCounter++,
                            CombinedName = objectActionCombinedName
                        });
                    }

                    foreach (var instanceKvp in currentActionObject.Instances)
                    {
                        var currentInstanceObject = instanceKvp.Value;
                        float curStartTime = float.Parse(currentInstanceObject.Start);
                        float durationTime = float.Parse(currentInstanceObject.Duration);
                        //float curStartTime1 = (float)Math.Round(curStartTime, 2, MidpointRounding.AwayFromZero);
                        //float durationTime1 = (float)Math.Round(durationTime, 2, MidpointRounding.AwayFromZero);
                        float curStartTime1 = (float)Math.Round(curStartTime, 2, MidpointRounding.AwayFromZero);
                        float durationTime1 = (float)Math.Round(durationTime, 2, MidpointRounding.AwayFromZero);
                        float curEndTime = curStartTime1 + durationTime1;
                        int instanceId = currentInstanceObject.Instance;

                        // Special handling for cases where nrrelations is 0 or 1, only add one row
                        // And always loop to add rows for all cases where nrrelations > 0
                        if (currentInstanceObject.NumberOfRelations >= 0 && curEndTime < _stopTimeSel && curStartTime >= _startTimeSel)// Ensure nrrelations is at least 0 //todo
                                                                                                                                     //if ((currentInstanceObject.NumberOfRelations >= 0) && (curEndTime < 8))// Ensure nrrelations is at least 0 //todo
                        {
                            string tempRelSeqObjectName = "";
                            string tempActionInputIndex = "";
                            string tempActionOutputIndex = "";
                            string ObjectName_InputIndex = "";
                            // If nrrelations is 0, only add one row, and there is no data in the Relations dictionary
                            if (currentInstanceObject.NumberOfRelations == 0)
                            {
                                objectActionCombinedName = objectName;
                                tempActionInputIndex = "";
                                tempRelSeqObjectName = currentSeqObject.Name ?? "N/A";
                                //ObjectName_InputIndex = tempRelSeqObjectName;
                                //ObjectName_InputIndex = tempRelSeqObjectName;
                                ObjectName_InputIndex = $"{tempRelSeqObjectName}_{actionIoName}";
                                _tempResult.Add(new RelationsSummaryRow
                                {
                                    Number = relationsSerialNumberCounter++,
                                    //ObjectNameActionIoName = objectActionCombinedName,
                                    ObjectNameActionIoName = $"{objectActionCombinedName}_{actionIoName}",
                                    Type = actionType,
                                    Instance = instanceId,
                                    Relations = 0, // Explicitly 0
                                    RelType = "0", // No corresponding Relation
                                    InputIndex = "0", // No corresponding Relation
                                    OutputIndex = "0", // No corresponding Relation
                                    RelationName = ObjectName_InputIndex,// Fill with SeqObject.name
                                    StartTime = Math.Round(curStartTime, 2),// Fill with start time
                                    EndTime = Math.Round(curEndTime, 2)// Fill with end time
                                });
                            }
                            else // For cases where nrrelations > 0, add a row for each Relation
                            {
                                for (int relIndex = 0; relIndex < currentInstanceObject.NumberOfRelations; relIndex++)
                                {
                                    string relationKey = relIndex.ToString();
                                    if (currentInstanceObject.Relations.TryGetValue(relationKey, out var currentRelationData))
                                    {
                                        objectActionCombinedName = $"{objectName}_{actionIoName}";
                                        tempActionInputIndex = currentRelationData.InputIndex ?? "N/A";
                                        tempActionOutputIndex = currentRelationData.RelActionOutputIndex ?? "N/A";
                                        tempRelSeqObjectName = currentRelationData.RelationName ?? "N/A";
                                        if (currentRelationData.RelActionType == "3")
                                        {
                                            ObjectName_InputIndex = $"{tempRelSeqObjectName}_{tempActionOutputIndex}";
                                        }
                                        else
                                        {

                                             ObjectName_InputIndex = $"{tempRelSeqObjectName}_{tempActionInputIndex}";
                                        }
                                        _tempResult.Add(new RelationsSummaryRow
                                        {
                                            Number = relationsSerialNumberCounter++,
                                            ObjectNameActionIoName = objectActionCombinedName,
                                            Type = actionType,
                                            Instance = instanceId,
                                            RelType = currentRelationData.RelActionType, // 
                                            Relations = currentInstanceObject.NumberOfRelations, // This column displays the total nrrelations of the current Instance
                                            InputIndex = currentRelationData.InputIndex ?? "N/A",
                                            OutputIndex = currentRelationData.RelActionOutputIndex ?? "N/A",
                                            RelationName = ObjectName_InputIndex,
                                            StartTime = Math.Round(curStartTime, 2),// Fill with start time
                                            EndTime = Math.Round(curEndTime, 2)// Fill with end time
                                        });
                                    }
                                    else
                                    {
                                        _result.SummaryMessage = "Warning: In SeqObject{currentSeqObject.ObjectId}Action{currentActionObject.ActionId}Instance{currentInstanceObject.Instance}, data for Relation{relIndex} could not be found, but the value of nrrelations is {currentInstanceObject.NumberOfRelations}.";
                                        // Even if Relation data is missing, a row can be added, but related fields will be N/A
                                        _tempResult.Add(new RelationsSummaryRow
                                        {
                                            Number = relationsSerialNumberCounter++,
                                            ObjectNameActionIoName = objectActionCombinedName,
                                            Type = actionType,
                                            Instance = instanceId,
                                            Relations = currentInstanceObject.NumberOfRelations,
                                            InputIndex = "N/A (Data missing)",
                                            RelationName = currentSeqObject.Name ?? "N/A",// Fill with SeqObject.name
                                            StartTime = Math.Round(curStartTime, 2),// Fill with start time
                                            EndTime = Math.Round(curEndTime, 2)// Fill with end time
                                        });
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

            _result.CtsResult = _tempResult;
            // Analysis complete
            _result.IsSuccess = true; 

            // ... Simulate Cts analysis logic ...
            _result.DetailLogs.Add("Cts file check passed.");
            _result.DetailLogs.Add("--- CtsAnalyzer Finished ---");
        }
    }
}