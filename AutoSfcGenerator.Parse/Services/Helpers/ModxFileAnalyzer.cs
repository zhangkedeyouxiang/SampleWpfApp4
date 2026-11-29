using AutoSfcGenerator.Parse.Contracts.Services;
using AutoSfcGenerator.Parse.Models;
using AutoSfcGenerator.Core.Models;
using AutoSfcGenerator.Parse.Helpers;
using System.IO;

namespace AutoSfcGenerator.Services.Helpers
{
    // This is an internal helper, it doesn't need an interface and is not registered in DI.
    // It is only instantiated and used by ParseService.
    internal class ModxFileAnalyzer
    {
        // We can pass and modify the results through a reference to AnalysisResult
        private readonly AnalysisModxResult _result;
        private readonly string _ciPlannerModxFile;
        private readonly List<RelationsSummaryRow> _relationsList;

        public ModxFileAnalyzer(string ciPlannerModxFile,List<RelationsSummaryRow> relationsList, AnalysisModxResult result)
        {
            _relationsList = relationsList;
            _ciPlannerModxFile = ciPlannerModxFile;
            _result = result;
        }

        public void Execute()
        {
            // ------------------------------------------
            //
            // All your complex `analysisModx()` logic goes here
            //
            // ------------------------------------------

            var deviceDataList = new List<DeviceData>();
            _result.DetailLogs.Add("--- ModxAnalyzer Started ---");

            if (!File.Exists(_ciPlannerModxFile))
            {
                _result.IsSuccess = false;
                _result.SummaryMessage = "Analysis Failed: CiPlanner file not found.";
                _result.DetailLogs.Add($"ERROR: File not found at {_ciPlannerModxFile}");
                return; // Exit early
            }

            // ... Analysis logic ...
            try
            {
                ///First: analysis modx file,get deviceDataList result
                // 1. Parse the modx file to get deviceDataList
                string fileContent = File.ReadAllText(_ciPlannerModxFile);
                var parser = new SParser();
                var allParsedNodes = parser.Parse(fileContent); // This will return a list containing one 'environment' node
            
                if (allParsedNodes == null || !allParsedNodes.Any())
                {
                    _result.SummaryMessage = "Error: The parser failed to parse any SNode. Please check the file content and parser logic.";
                    _result.DetailLogs.Add("Error: The parser failed to parse any SNode. Please check the file content and parser logic.") ;
                }
                _result.SummaryMessage = $"The parser successfully parsed {allParsedNodes.Count} top-level SNodes."; // Expected to be 1
                _result.DetailLogs.Add($"The parser successfully parsed {allParsedNodes.Count} top-level SNodes."); // Expected to be 1
            
                SNode environmentNode = allParsedNodes.FirstOrDefault(n => n.Name == "environment");
            
                if (environmentNode == null)
                {
                    _result.SummaryMessage = "Error: 'environment' node not found at the top level. Please check the file structure.";
                    _result.DetailLogs.Add("Error: 'environment' node not found at the top level. Please check the file structure.");
                }
            
                _result.SummaryMessage = $"Environment node found: Name='{environmentNode.Name}', Version='{environmentNode.Values.LastOrDefault()}'";
                _result.DetailLogs.Add($"The environmental node includes {environmentNode.Children.Count} sub node.");
            
                // Pass the child nodes of the environment node (i.e., all object nodes) to DataExtractor
                // Here we assume that all object nodes are direct children of environment
                var objectNodes = environmentNode.Children.Where(c => c.Name == "object").ToList();
            
                if (!objectNodes.Any())
                {
                    _result.SummaryMessage = "Warning: No 'object' nodes found under the 'environment' node. No device data available for extraction.";
                    _result.DetailLogs.Add("Warning: No 'object' nodes found under the 'environment' node. No device data available for extraction.");
                }
                _result.SummaryMessage = $"Found {objectNodes.Count} 'object' nodes from the environment node, starting to extract data.";
                _result.DetailLogs.Add($"Found {objectNodes.Count} 'object' nodes from the environment node, starting to extract data.");
            
            
                var extractor = new ModxDataExtractor();
                // DataExtractor now receives a list of 'object' nodes
                 deviceDataList = extractor.Extract(objectNodes); 
            
                if (!deviceDataList.Any())
                {
                    _result.SummaryMessage = "Warning: The data extractor failed to extract any device data.";
                    _result.DetailLogs.Add("Warning: The data extractor failed to extract any device data.");
                }
                else
                {
                    _result.SummaryMessage = $"Successfully extracted {deviceDataList.Count} pieces of device data.";
                    _result.DetailLogs.Add($"Successfully extracted {deviceDataList.Count} pieces of device data.");
                    //var outputWriter = new OutputWriter();
                    //outputWriter.WriteConsoleTable(deviceDataList);
                    //outputWriter.WriteCsvFile(deviceDataList);
                }
            }
            catch (FileNotFoundException)
            {
                _result.SummaryMessage = $"Error: File not found'{_ciPlannerModxFile}'";
                _result.DetailLogs.Add($"Error: File not found'{_ciPlannerModxFile}'");
            }
            catch (FormatException ex)
            {
                _result.SummaryMessage = $"Error: File format parsing failed. {ex.Message}";
                _result.DetailLogs.Add($"Error: File format parsing failed. {ex.Message}");
            }
            catch (Exception ex)
            {
                _result.SummaryMessage = $"An unknown error has occurred: {ex.Message}";
                _result.DetailLogs.Add ( $"An unknown error has occurred: {ex.Message}");
            }
            
            

           ///Second: analysis deviceDataList ,fill comments
           // 2. Parse deviceDataList, fill comments
           if (deviceDataList == null || !_relationsList.Any())
           {
               _result.SummaryMessage = "Warning: RelationsSummaryRow table is empty,cann't fill comments.";
               _result.DetailLogs.Add("Warning: RelationsSummaryRow table is empty,cann't fill comments.");
               return;
           }
           if (deviceDataList == null || !deviceDataList.Any())
        {
            _result.SummaryMessage = "Warning: RelationsSummaryRow table is empty,cann't fill comments.";
            _result.DetailLogs.Add("Warning: RelationsSummaryRow table is empty,cann't fill comments.");
            // You can choose whether to set all comments to N/A here
            foreach (var relationRow in _relationsList)
            {
                relationRow.Comments = "N/A (DeviceData list empty)";
            }
            return;
        }
           
           foreach (var relationRow in _relationsList)
           {
               string targetObjectName = null;
               string ioIndexString = null;
           
               // 2.1. Split Object_Action_IoName
               int lastUnderscoreIndex = relationRow.ObjectNameActionIoName?.LastIndexOf('_') ?? -1;
           
               if (lastUnderscoreIndex != -1)
            {
                targetObjectName = relationRow.ObjectNameActionIoName.Substring(0, lastUnderscoreIndex);
                ioIndexString = relationRow.ObjectNameActionIoName.Substring(lastUnderscoreIndex + 1);
            }
               else
            {
                // If there is no underscore, or ObjectNameActionIoName is empty, it cannot be parsed
                relationRow.Comments = "N/A (Invalid Object_Action_IoName format)";
                continue; // Skip the current row
            }
           
               // 2.2. Find the corresponding DeviceData row (case-insensitive)
               var matchingDevice = deviceDataList.FirstOrDefault(d => 
                   d.ObjectName?.Equals(targetObjectName, StringComparison.OrdinalIgnoreCase) ?? false);
           
               if (matchingDevice == null)
               {
                   relationRow.Comments = "N/A (Matching DeviceData not found)";
                   continue; // Skip the current row
               }
           
               // 2.3. Determine the DeviceData column and get the value based on Type and ioIndexString
               string commentValue = null;
               // Try to convert Type and ioIndexString to integers to ensure safe use of switch and index
               if (int.TryParse(relationRow.Type.ToString(), out int relationType) && int.TryParse(ioIndexString, out int ioIndex))
               {
                   switch (relationType)
                   {
                       case 5: // Corresponds to DiX of DeviceData
                           if (ioIndex == 0) commentValue = matchingDevice.Bmk + matchingDevice.Di0;
                           else if (ioIndex == 1) commentValue = matchingDevice.Bmk + matchingDevice.Di1;
                           else if (ioIndex == 2) commentValue = matchingDevice.Bmk + matchingDevice.Di2;
                           else if (ioIndex == 3) commentValue = matchingDevice.Bmk + matchingDevice.Di3;
                           else if (ioIndex == 4) commentValue = matchingDevice.Bmk + matchingDevice.Di4;
                           else if (ioIndex == 5) commentValue = matchingDevice.Bmk + matchingDevice.Di5;
                           // More DiX properties can be added here
                           break;
                       case 3: // Corresponds to DoX of DeviceData
                           if (ioIndex == 0) commentValue = matchingDevice.Bmk + matchingDevice.Do0;
                           else if (ioIndex == 1) commentValue = matchingDevice.Bmk + matchingDevice.Do1;
                           else if (ioIndex == 2) commentValue = matchingDevice.Bmk + matchingDevice.Do2;
                           else if (ioIndex == 3) commentValue = matchingDevice.Bmk + matchingDevice.Do3;
                           else if (ioIndex == 4) commentValue = matchingDevice.Bmk + matchingDevice.Do4;
                           else if (ioIndex == 5) commentValue = matchingDevice.Bmk + matchingDevice.Do5;
                           // More DoX properties can be added here
                           break;
                       default:
                           // Other Type values are not processed
                           break;
                   }
               }
               
               // 2.4. Assign to comments
               relationRow.Comments = commentValue ?? "N/A (Comment not applicable/found)";
               relationRow.BMK = relationRow.Comments?.Split(' ')[0];
               }
           
            _result.ModxResult = _relationsList;
            // Analysis complete
            _result.IsSuccess = true; 
            _result.DetailLogs.Add("--- ModxAnalyzer Finished ---");
            }
  
    }
    
}