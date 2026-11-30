using AutoSfcGenerator.Core.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AutoSfcGenerator.Generator.Helpers
{
    public class SfcActionExpressionGenerator
    {
        // Core Template Dictionary
        private readonly Dictionary<string, string> _templateMap;
        private readonly string _templateFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configs", "SfcActionTemplates.json");

        public SfcActionExpressionGenerator()
        {
            // Load templates from JSON when initializing (ignore case match)
            _templateMap = LoadTemplates();
        }

        private Dictionary<string, string> LoadTemplates()
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (!File.Exists(_templateFilePath))
            {
                // If the file doesn't exist, you can throw an exception, or just give a minimal default set to prevent crashing.
                dict["Default"] = "// Error: ActionTemplates.json not found!";
                return dict;
            }

            try
            {
                string jsonString = File.ReadAllText(_templateFilePath);
                // Deserialize into a regular Dictionary
                var loadedDict = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonString);
                if (loadedDict != null)
                {
                    foreach (var kvp in loadedDict)
                    {
                        dict[kvp.Key] = kvp.Value;
                    }
                }
            }
            catch
            {
                dict["Default"] = "// Error: Failed to parse ActionTemplates.json!";
            }

            return dict;
        }

        /// <summary>
        /// Main logic entry
        /// </summary>
        public string ActionExpressionCal(int branchId, string bmk, string comment, List<PeripheralConfig> CurrentConfigurations)
        {
            //important! use datasummarytable.comments to find the correct action code, match the bmk name
            //var parts = ParseComment(comment);//"M","M1","M71","M711","A","102M711A" //"=102+M-M711A comments"
            var parts = ParseOesBmk(bmk);//"M","M1","M71","M711","A","102M711A"   //"wp102M711A_LiftCy_1"
            string peripheralType = "";
            int objectType = 1; // Default type

            var allItems = CurrentConfigurations;
            var findBmkRow = FindItemByUniqueId(parts.varibale0, allItems);//"102M711A"
            
            if (findBmkRow != null)
            {
                peripheralType = findBmkRow.Type;
            }
            else if (string.IsNullOrEmpty(parts.varibale0))  
            {
                //string findSq = bmk.Length >= 3 ? bmk.Substring(0, 3).ToUpper() : "";
                if (comment == "Prepare Start" || comment == "Prepare End") { objectType = 200; }
                //else if (findSq == "SQS" || findSq == "SQM" ) { objectType = 101; }
                else if (bmk.ToUpper().Contains("SQS") || bmk.ToUpper().Contains("SQC")) { objectType = 201; }
                else if (bmk.ToUpper().Contains("BINIO.") ) { objectType = 204; }
                else if (bmk.ToUpper().Contains("BOOL.") ) { objectType = 205; }
                else if (bmk.ToUpper().Contains("UNIT") ) { objectType = 202; }
                else if (comment.ToUpper().Contains("UNIT") ) { objectType = 202; }
                else if (bmk.ToUpper().Contains("T#") ) { objectType = 203; }
                else if (bmk.ToUpper().Contains("RESERVE") ) { objectType = 206; }
                else if (bmk.ToUpper().Contains("VARIABLE") ) { objectType = 207; }
            }
            else
            {
                // The fallback matching logic is kept here, using the BMK string to infer the type when no configuration is found.
                objectType = (parts.Variable1, parts.Variable2, parts.Variable3, parts.Variable4, parts.Variable40) switch
                {
                    ("K", _, _, _, "1") => 1,       // Cylinder BAS
                    ("K", _, _, _, "A") => 1,       // Cylinder BAS
                    ("K", _, _, _, "2") => 2,       // Cylinder WRK
                    ("K", _, _, _, "B") => 2,       // Cylinder WRK
                    (_, "M2", _, _, "1") => 1,       // Cylinder BAS
                    (_, "M2", _, _, "A") => 1,       // Cylinder BAS
                    (_, "M3", _, _, "1") => 1,       // Cylinder BAS
                    (_, "M3", _, _, "A") => 1,       // Cylinder BAS
                    (_, "M4", _, _, "1") => 1,       // Cylinder BAS
                    (_, "M4", _, _, "A") => 1,       // Cylinder BAS
                    (_, "M5", _, _, "1") => 1,       // Cylinder BAS
                    (_, "M5", _, _, "A") => 1,       // Cylinder BAS
                    (_, "M6", _, _, "1") => 1,       // Cylinder BAS
                    (_, "M6", _, _, "A") => 1,       // Cylinder BAS
                    (_, "M2", _, _, "2") => 2,       // Cylinder WRK
                    (_, "M2", _, _, "B") => 2,       // Cylinder WRK
                    (_, "M3", _, _, "2") => 2,       // Cylinder WRK
                    (_, "M3", _, _, "B") => 2,       // Cylinder WRK
                    (_, "M4", _, _, "2") => 2,       // Cylinder WRK
                    (_, "M4", _, _, "B") => 2,       // Cylinder WRK
                    (_, "M5", _, _, "2") => 2,       // Cylinder WRK
                    (_, "M5", _, _, "B") => 2,       // Cylinder WRK
                    (_, "M6", _, _, "2") => 2,       // Cylinder WRK
                    (_, "M6", _, _, "B") => 2,       // Cylinder WRK
                    (_, _, "M71", _, "4") => 3,     // Axis absolute position
                    (_, _, "M72", _, "4") => 3,
                    (_, _, "M71", _, "5") => 4,     // Axis REL
                    (_, _, "M72", _, "5") => 4,
                    (_, _, "M71", _, "6") => 4,     // Axis REL
                    (_, _, "M72", _, "6") => 4,
                    (_, _, "M71", _, "7") => 5,     // Axis fixpos
                    (_, _, "M72", _, "7") => 5,     // Axis fixpos
                    (_, _, "M71", _, "12") => 6,     // Axis torque
                    (_, _, "M72", _, "12") => 6,
                    (_, _, "M71", _, "10") => 7,     // Axis torque
                    (_, _, "M72", _, "10") => 7,
                    (_, _, "B83", _, _) when parts.Variable40 != "A" && parts.Variable40 != "B" => 8,
                    (_, _, "B83", _, _) => 9,       //Simplified logic where A/B/C/D are all 9
                    (_, _, "B86", _, _) => 10,      // Scanner Read
                    (_, _, "M74", _, _) when parts.Variable40 != "A" => 15,
                    (_, _, "M74", _, "1") => 16,    
                    (_, _, "M74", _, "A") => 16,    
                    (_, _, "M85", _, _) when parts.Variable40 != "A" => 20,
                    (_, _, "M85", _, "1") => 21,   
                    (_, _, "M85", _, "A") => 21,     
                    (_, _, "A85", _, _) when parts.Variable40 != "A" => 22,
                    (_, _, "A74", _, _) when parts.Variable40 != "A" => 26,
                    (_, _, "A74", _, "1") => 27,
                    (_, _, "A74", _, "A") => 27,
                    (_, _, _, "M770", _) when parts.Variable40 != "A" => 30,
                    (_, _, _, "M770", "1") => 31,
                    (_, _, "A85", _, _) when parts.Variable40 != "A" => 40,
                    (_, _, "A85", _, "1") => 41,
                    (_, _, "A85", _, "A") => 41,
                    (_, _, _, "A776", _) when parts.Variable40 != "A" => 50,
                    (_, _, _, "A776", "1") => 51,
                    (_, _, _, "A776", "A") => 51,
                    (_, _, _, "A845", _) => 76,
                    (_, _, "S91", _, _) => 80,
                    (_, _, _, "B91", _) => 80,
                    (_, "K1", _, _, "1") => 100,        // Seperate
                    (_, "M1", _, _, "1") => 100,        // Seperate
                    (_, "K1", _, _, "2") => 101,        // Seperate Open
                    (_, "M1", _, _, "2") => 101,        // Seperate Open
                    (_, "K1", _, _, "3") => 102,        // Seperate Close
                    (_, "M1", _, _, "3") => 102,        // Seperate Close
                    (_, "K1", _, _, _) => 100,        // Seperate Close
                    (_, "M1", _, _, _) => 100,        // Seperate Close
                    _ => 1
                };
            }

            string ActualBmk = "";
            //Module5.Sqs_Module5_Homing 改成 Module5.Sqs_Homing
            if (bmk.ToUpper().Contains("SQS") || bmk.ToUpper().Contains("SQC"))
            {
                int pointIdx = bmk.IndexOf(".");
                if (pointIdx > 0)
                {
                    string first = bmk.Substring(0, pointIdx);
                    string second = bmk.Substring(pointIdx + 1);
                    string actSecond = second.Replace(first + "_", "");
                    ActualBmk = first + "." + actSecond;
                }
                else
                {
                    ActualBmk = bmk;
                }
            }
            else
            {
                int lastUnderscoreIndex = bmk.LastIndexOf('_');
                
                // 确保找到了下划线，并且下划线不是字符串的最后一个字符 Loc431M711_RotiAxis_12 / Loc431M711_RotiAxis_1
                if (lastUnderscoreIndex >= 0 && (lastUnderscoreIndex == (bmk.Length - 2) || lastUnderscoreIndex == (bmk.Length - 3)))
                {
                    ActualBmk = bmk.Substring(0,lastUnderscoreIndex);
                }
                else
                {
                    ActualBmk = bmk;
                }
            }
            //return GetActionExpression(objectType, peripheralType, bmk, branchId);//bmk
            return GetActionExpression(objectType, peripheralType, ActualBmk, branchId);//ActualBmk
        }

        public string GetActionExpression(int objectType, string peripheralType, string bmk, int branchId)
        {
            string returnVar = SfcGenerateTool.GetBranchExpressionRet(branchId);
            // retVal
            string retVar =  SfcGenerateTool.GetRetVariable(branchId);
            
            // Prefer using peripheralType as the key, otherwise fall back to using the parsed number string
            string lookupKey = !string.IsNullOrEmpty(peripheralType) ? peripheralType : objectType.ToString();

            return RenderTemplate(lookupKey, bmk, returnVar,retVar);
        }

        private string RenderTemplate(string key, string bmk, string returnVar, string retVar, string userVariable = "_userVariable")
        {
            if (!_templateMap.TryGetValue(key, out string template))
            {
                if (!_templateMap.TryGetValue("Default", out template))
                {
                    return $"// Error: Template not found for key [{key}] and no default available.";
                }
            }

            return template
                .Replace("{{ObjectName}}", bmk)
                .Replace("{{ReturnVar}}", returnVar)
                .Replace("{{RetVar}}", retVar)
                .Replace("_userVariable", userVariable);
        }

        /// <summary>
        /// parse comment string and extract variables for ciros-planner use
        /// </summary>
        private (string Variable1, string Variable2, string Variable3, string Variable4, string Variable40,string varibale0) ParseComment(string comment)
        {        //"=102+M-M711A servoAxis"
            if (string.IsNullOrEmpty(comment))
                return ("", "", "", "", "", "");

            int startIdx = comment.IndexOf('-') + 1;
            int endIdx = comment.IndexOf(' ');
            if ( endIdx == -1 && comment.Length >= startIdx + 4) endIdx = startIdx + 4;

            if (startIdx <= 0 || endIdx <= startIdx)
                return ("", "", "", "", "", "");

            string allVariable = comment.Substring(startIdx, endIdx - startIdx);//"M712A"

            int startIdx2 = comment.IndexOf('=') + 1;
            int endIdx2 = comment.IndexOf('+');

            if (startIdx2 <= 0 || endIdx2 <= startIdx2)
                return ("", "", "", "", "", "");

            string allVariable2 = comment.Substring(startIdx2, endIdx2 - startIdx2);//"102"

            // use SafeSubstring prevent index out of bounds
            return (
                SafeSubstring(allVariable, 0, 1),
                SafeSubstring(allVariable, 0, 2),
                SafeSubstring(allVariable, 0, 3),
                SafeSubstring(allVariable, 0, 4),
                SafeSubstring(allVariable, 4, 1),
                (allVariable2 + allVariable)
            );//"M","M1","M71","M711","A","102M711A"
        }
        /// <summary>
        /// parse comment string and extract variables for ciros-planner use
        /// </summary>
        private (string Variable1, string Variable2, string Variable3, string Variable4, string Variable40, string varibale0) ParseOesBmk(string OesBmk)
        {
            // 空值安全检查
            if (string.IsNullOrEmpty(OesBmk))
            {
                return ("", "", "", "", "", "");
            }
        
            // 1. 将输入字符串统一转换为大写 (e.g., "abc012d345_6_7" -> "ABC012D345_6_7")
            OesBmk = OesBmk.ToUpper();
        
            // 2. 提取最后一个下划线后面的数字
            string afterLastUnderscore = "";
            int lastUnderscoreIndex = OesBmk.LastIndexOf('_');
            
            // 确保找到了下划线，并且下划线不是字符串的最后一个字符
            if (lastUnderscoreIndex >= 0 && lastUnderscoreIndex < OesBmk.Length - 1)
            {
                afterLastUnderscore = OesBmk.Substring(lastUnderscoreIndex + 1);
                
                // 可选保护：如果最后一个下划线后面还混杂了字母（比如 "_6A"），只提取其中的纯数字
                // 如果你确信最后一段肯定是纯数字（比如 "_6"），这一行也可以省略。
                afterLastUnderscore = Regex.Match(afterLastUnderscore, @"\d+").Value;
            }
        
            // 3. 正则匹配前面的核心部分 (只关注开头的字母和核心 BMK，忽略后面的所有下划线)
            // ^[A-Z]+          : 匹配开头的字母前缀
            // (\d+)            : 捕获组1: 提取第一段数字 (如 012, 102) -> allVariable2
            // ([A-Z]\d+[A-Z]?) : 捕获组2: 提取字母+数字 (如 D345, M711A) -> allVariable
            var match = Regex.Match(OesBmk, @"^[A-Z]+(\d+)([A-Z]\d+[A-Z]?)");
        
            if (match.Success)
            {
                // 成功提取前置核心数据
                string allVariable2 = match.Groups[1].Value;      // 例如 "102" 或者 "012"
                string allVariable = match.Groups[2].Value;       // 例如 "M711A" 或者 "D345"
        
                // 返回 Tuple
                return (
                    SafeSubstring(allVariable, 0, 1),   // Variable1: 例如 "M" 或 "D"
                    SafeSubstring(allVariable, 0, 2),   // Variable2: 例如 "M7" 或 "D3"
                    SafeSubstring(allVariable, 0, 3),   // Variable3: 例如 "M71" 或 "D34"
                    SafeSubstring(allVariable, 0, 4),   // Variable4: 例如 "M711" 或 "D345"
                    afterLastUnderscore,                // Variable40: 最后一个下划线后的数字
                    (allVariable2 + allVariable)        // varibale0: 组合字符串，如 "102M711A"
                );
            }
        
            // 如果匹配失败，返回空
            return ("", "", "", "", "", "");
        }


        /// <summary>
        /// safety substring method, return empty or remaining part when length is insufficient, no exception thrown
        /// </summary>
        private string SafeSubstring(string input, int startIndex, int length)
        {
            if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
                return string.Empty;

            if (startIndex + length > input.Length)
                return input.Substring(startIndex);

            return input.Substring(startIndex, length);
        }


        public PeripheralConfig FindItemByUniqueId(string uniqueBmkToFind, List<PeripheralConfig> allItems)
        {
            if (string.IsNullOrEmpty(uniqueBmkToFind) || allItems == null)
            {
                return null;
            }

            return allItems.FirstOrDefault(row => ExtractLetterAndNumbers(row.Bmk) == uniqueBmkToFind);
        }

        // keep the utility methods as static or move to another utility class
        public static string ExtractLetterAndNumbers(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            // match : 3 digits + 1 letter + 3 digits
            var match = Regex.Match(input, @"\d{3}([A-Za-z]\d{3})", RegexOptions.Compiled);

            if (match.Success)
                return match.Groups[0].Value ; // pick M715 / B830
            else
                return string.Empty;
        }
    }
}