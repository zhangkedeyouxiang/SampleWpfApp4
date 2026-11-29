using AutoSfcGenerator.Parse.Contracts.Services;
using AutoSfcGenerator.Parse.Services.Helpers;
using AutoSfcGenerator.Parse.Models;
using AutoSfcGenerator.Core.Models;
using AutoSfcGenerator.Parse.Services;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace AutoSfcGenerator.Parse.Services.Helpers
{
    // This is an internal helper, it doesn't need an interface and is not registered in DI.
    // It is only instantiated and used by ParseService.
    internal class XmlFileAnalyzer
    {
        // We can pass and modify the results through a reference to AnalysisResult
        private readonly AnalysisXmlResult  _result;
        private readonly string _ciPlannerXmlFile;
        private readonly float _mermaidFilter;
        private readonly List<RelationsSummaryRow> _relationsList;

        public XmlFileAnalyzer(string ciPlannerXmlFile,float mermaidFilter, List<RelationsSummaryRow> relationsList, AnalysisXmlResult result)
        {
            _relationsList = relationsList;
            _ciPlannerXmlFile = ciPlannerXmlFile;
            _mermaidFilter = mermaidFilter;
            _result = result;
        }

        public void Execute()
        {
            List<string> _names = new List<string>();
            // ------------------------------------------
            //
            // All your complex `analysisXml()` logic goes here
            //
            // ------------------------------------------

            _result.DetailLogs.Add("--- XmlAnalyzer Started ---");

            if (!File.Exists(_ciPlannerXmlFile))
            {
                _result.IsSuccess = false;
                _result.SummaryMessage = "Analysis Failed: CiPlanner file not found.";
                _result.DetailLogs.Add($"ERROR: File not found at {_ciPlannerXmlFile}");
                return; // Exit early
            }

            ///First: analysis xml file,get names
            // 1. Parse the xml file to get names
            try
            {
			    // Use XDocument to load the XML file
			    XDocument doc = XDocument.Load(_ciPlannerXmlFile);
                
			    // Use Descendants("Unit") to recursively find <Unit> elements at all levels
			    // Then use LINQ's Select to extract the value of the 'name' attribute
			    _names = doc.Descendants("Unit")
			    						.Select(unitElement => (string)unitElement.Attribute("name"))
			    						.Where(name => !string.IsNullOrEmpty(name)) // Filter out elements that do not have a name attribute or whose name is empty
			    						.ToList();
            }
            catch (System.Exception ex)
            {
                _result.IsSuccess = false;
                _result.SummaryMessage = $"Ini Analysis Exception: {ex.Message}";
                _result.DetailLogs.Add($"EXCEPTION: {ex.ToString()}");
            }



			 // 2. Create a mapping dictionary from "numeric key" to "full UnitName" to improve lookup efficiency.
			 //    The key format is "number1_number2", for example "102_401"
			 var unitNameMap = new Dictionary<string, string>();
            
			 foreach (var name in _names)
			 {
			 	string key = GetNumericKey(name);
			 	// Ensure the key is valid, and overwrite the old name with the latest one (if there are duplicate keys)
			 	if (!string.IsNullOrEmpty(key))
			 	{
			 		unitNameMap[key] = name;
			 	}
			 }
            
			 // 3. Iterate through the relationsDataList that needs to be updated
			 foreach (var row in _relationsList)
			 {
			 	// Get its "numeric key" from the BMK attribute
			 	//string bmkKey = GetNumericKey(row.BMK);
            
             int startIdx = row.BMK.IndexOf('+') + 1;
             int endIdx = row.BMK.IndexOf('-');
             if (startIdx < 0 || endIdx < 0 || startIdx >= endIdx )
             {
                 // If no valid index is found, skip the current row
                 continue;
             }
             string minusVariable = row.BMK.Remove(startIdx, endIdx - startIdx);
             string bmkKey = GetNumericKey(minusVariable);
            
             // 4. If a matching key is found in unitNameMap
             if (!string.IsNullOrEmpty(bmkKey) && unitNameMap.TryGetValue(bmkKey, out string newBmkValue))
             {
              // Then update the BMK of the current row to the full unitName
              row.BMK = newBmkValue;
             }
             else
             {
              // change BMK to Unique Id: for mermaid view
              row.BMK = row.UniqueId;
             }
            }

			         // 4.1 update relationsDataList
            // check relName have connection
            foreach (var checkRelation in _relationsList.OrderBy(r => r.StartTime))
            {
             string relationName = checkRelation.RelationName;
             var matchingRelation = _relationsList.FirstOrDefault(d =>
                 d.ObjectNameActionIoName?.Equals(relationName, StringComparison.OrdinalIgnoreCase) ?? false);
            
             if ((matchingRelation == null) && (checkRelation.Number > 1)) // If no matching relation is found, and it is not the first row
             {
              _result.DetailLogs.Add("following object can't find relations：");
              _result.DetailLogs.Add(relationName);
             }
            }

            /// check GlobalDataStore.minusRelationsDataRow not null
            if (_relationsList == null || _relationsList.Count == 0)
            {
             _result.DetailLogs.Add("can't find valid relations,pls check input parameters. ");
             return;
            }

            //4.2 Delete rows without matching relations 1: external arrows
            // Get the row objects with the minimum and maximum StartTime
            double minStartTime = _relationsList.Min(r => r.StartTime);
            double maxStartTime = _relationsList.Max(r => r.StartTime);
            // Find the corresponding rows (Note: multiple rows may have the same StartTime, the logic can be extended appropriately)
            var minTimeRow = _relationsList.First(r => r.StartTime == minStartTime);
            var maxTimeRow = _relationsList.First(r => r.StartTime == maxStartTime);
            _relationsList.RemoveAll(checkRelation =>
            {
             // Exclude the two rows with the minimum/maximum StartTime (keep them)
             if (checkRelation == minTimeRow || checkRelation == maxTimeRow)
              return false;
             string relationName = checkRelation.RelationName;
            
             // Match if there is a corresponding ObjectNameActionIoName (case-insensitive)
             bool hasMatch = _relationsList.Any(d =>
              d.ObjectNameActionIoName?.Equals(relationName, StringComparison.OrdinalIgnoreCase) ?? false);
             if (!hasMatch)
             {
              _result.DetailLogs.Add("following object can't find relation conditions：");
              _result.DetailLogs.Add(relationName);
              _result.DetailLogs.Add("already deleted");
              return true; // Delete
             }
             return false; // Keep
            });

            //4.3 Delete rows without matching relations 1: no outgoing arrows
            double maxStartTime1 = _relationsList.Max(r => r.StartTime);
            _relationsList.RemoveAll(rowA =>
            {
             // Condition 1: If StartTime is the maximum value, keep it directly
             if (Math.Abs(rowA.StartTime - maxStartTime1) < 1e-6)
              return false; // Do not delete
             // Condition 2: Find matching rows
             bool hasMatch = _relationsList.Any(rowB =>
              rowA.ObjectNameActionIoName?.Equals(rowB.RelationName, StringComparison.OrdinalIgnoreCase) == true &&
              //Math.Abs(rowA.EndTime - rowB.StartTime) < 1e-6
              (rowB.StartTime >= rowA.EndTime)
             );
             return !hasMatch; // Delete if there is no match
             });

            //5 Generate mermaid graph
            var mermaidGenerate = new MermaidGenerate();
            string _tempMermaidGraph = mermaidGenerate.GenerateMermaidFlowchart(_relationsList, _mermaidFilter);

            // Finally, assign the result back to AnalysisResult
            _result.TableMermaidGraph = _tempMermaidGraph;
            _result.XmlResult = _relationsList;
            // Analysis complete
            _result.IsSuccess = true; 

            // ... Simulate Xml analysis logic ...
            _result.DetailLogs.Add("Xml file check passed.");
            _result.DetailLogs.Add("--- XmlAnalyzer Finished ---");
        }

	/// <summary>
	/// Helper method: Extracts the first two number sequences from the input string and connects them with an underscore to form a key.
	/// For example, "Loc102M401_GripperCyl" -> "102_401"
	/// </summary>
	    private string GetNumericKey(string input)
	    {
	    	if (string.IsNullOrEmpty(input))
	    	{
	    		return string.Empty;
	    	}
        
	    	// Use regular expressions to find all number sequences in the string
	    	var matches = Regex.Matches(input, @"\d+");
        
	    	// Extract the first two found numbers
	    	var firstTwoNumbers = matches.Cast<Match>()
	    								 .Select(m => m.Value)
	    								 .Take(2)
	    								 .ToList();
        
	    	// There must be two numbers to form a valid key
	    	if (firstTwoNumbers.Count == 2)
	    	{
	    		return string.Join("_", firstTwoNumbers);
	    	}
        
	    	return string.Empty; // If there are less than two numbers, return empty, cannot match
	    }
    }

}