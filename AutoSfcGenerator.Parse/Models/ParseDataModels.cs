using System.Collections.Generic;
using AutoSfcGenerator.Core.Models;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using AutoSfcGenerator.Parse.Models;

namespace AutoSfcGenerator.Parse.Models
{
    public struct RelationData
    {
        public string RelationType { get; set; }
        public string RelInstanceStartTime { get; set; }
        public string RelInstanceDuration { get; set; }
        public string RelActionOutputIndex { get; set; }
        public string RelActionType { get; set; }
        public string InputIndex { get; set; }
        public string RelSeqObjectType { get; set; }
        public string RelationName { get; set; }

        public RelationData(Dictionary<string, string> dict)
        {
            dict.TryGetValue("relationtype", out string relationType);
            RelationType = relationType;

            dict.TryGetValue("relinstancestarttime", out string relInstanceStartTime);
            RelInstanceStartTime = relInstanceStartTime;

            dict.TryGetValue("relinstanceduration", out string relInstanceDuration);
            RelInstanceDuration = relInstanceDuration;

            dict.TryGetValue("relactionoutputindex", out string relActionOutputIndex);
            RelActionOutputIndex = relActionOutputIndex;

            dict.TryGetValue("relactiontype", out string relActionType);
            RelActionType = relActionType;

            dict.TryGetValue("relactioninputindex", out string relActionInputIndex);
            InputIndex = relActionInputIndex;

            dict.TryGetValue("relseqobjecttype", out string relSeqObjectType);
            RelSeqObjectType = relSeqObjectType;

            dict.TryGetValue("relseqobjectname", out string relSeqObjectName);
            RelationName = relSeqObjectName;
        }
    }

    // RelationInstance class
    public class RelationInstance
    {
        public int Instance { get; set; }
        public Dictionary<string, RelationData> Relations { get; set; } = new Dictionary<string, RelationData>();
        public int NumberOfRelations { get; set; }
        public string Start { get; set; }
        public string Duration { get; set; }
        public string TimingElement { get; set; }
        public string LoggingElement { get; set; }
        public string ChartAlternative { get; set; }
        public string Logging { get; set; }
    }

    // ActionObject class
    public class ActionObject
    {
        public int ActionId { get; set; }
        public Dictionary<string, RelationInstance> Instances { get; set; } = new Dictionary<string, RelationInstance>();
        public string Type { get; set; }
        public int NrInstances { get; set; }
        public string IoName { get; set; }
        public string Changed { get; set; }
        public int NrTransitions { get; set; }
        public int NrActions { get; set; }
        public int BMK { get; set; }
        public int Comment { get; set; }
    }

    // SequencerObject class
    public class SequencerObject
    {
        public int ObjectId { get; set; }
        public Dictionary<string, ActionObject> Actions { get; set; } = new Dictionary<string, ActionObject>();
        public string Type { get; set; }
        public int NrActions { get; set; }
        public string Name { get; set; }
    }

    // CTSequencerData top-level container class
    public class CTSequencerData
    {
        public Dictionary<string, SequencerObject> SequencerObjects { get; set; } = new Dictionary<string, SequencerObject>();
        public string CTSeqFileFormatVersion { get; set; }
        public int NrSeqObjects { get; set; }
        public Dictionary<string, string> OtherTopLevelProperties { get; set; } = new Dictionary<string, string>();
        public Dictionary<string, Dictionary<string, string>> CycleTimeChartItems { get; set; } = new Dictionary<string, Dictionary<string, string>>();
        public int SeqListNrItemsCycleTimeChart { get; set; }

        public Dictionary<string, Dictionary<string, string>> CircuitDiagramItems { get; set; } = new Dictionary<string, Dictionary<string, string>>();
        public int SeqListNrItemsCircuitDiagram { get; set; }

        public Dictionary<string, Dictionary<string, string>> UniversalIOItems { get; set; } = new Dictionary<string, Dictionary<string, string>>();
        public int SeqListNrItemsUniversalIO { get; set; }
    }

    // ActionSummaryRow data struct
    public class ActionSummaryRow
    {
        public int Number { get; set; }
        public string CombinedName { get; set; }
        public string BMK { get; set; }
        public string Comment { get; set; }
    }
    // =======================================================================
    //  Data Model (DeviceData.cs)
    // Used to store each row of structured data extracted from the file.
    // =======================================================================
    public class DeviceData
    {
        public int Id { get; set; }
        public string ObjectName { get; set; }
        public string Bmk { get; set; }
        public string Di0 { get; set; }
        public string Di1 { get; set; }
        public string Di2 { get; set; }
        public string Di3 { get; set; }
        public string Di4 { get; set; }
        public string Di5 { get; set; }
        public string Do0 { get; set; }
        public string Do1 { get; set; }
        public string Do2 { get; set; }
        public string Do3 { get; set; }
        public string Do4 { get; set; }
        public string Do5 { get; set; }
    }
    public class CtsData
    {
        public int Id { get; set; }
        public string ObjectName { get; set; }
        public string Bmk { get; set; }
        public string Comments { get; set; }
    }



    #region S-Expression Parser Core (No changes needed)
    // =======================================================================
    // Parser core code (SParser.cs & SNode.cs)
    // This part is the same as before, no changes needed.
    // =======================================================================
    public class SNode
    {
        public string Name { get; set; }
        public List<string> Values { get; } = new List<string>();
        public List<SNode> Children { get; } = new List<SNode>();
        public SNode Child(string name) => Children.FirstOrDefault(c => c.Name == name);
        public List<SNode> FindChildren(string name) => Children.Where(c => c.Name == name).ToList();
    }
    
    public class SParser
    {
        private List<string> _tokens = new List<string>();
        private int _position = 0;
        public List<SNode> Parse(string input) { _tokens = Tokenize(input); _position = 0; var n = new List<SNode>(); while (_position < _tokens.Count) n.Add(ParseNode()); return n; }
        private List<string> Tokenize(string input) { var p = @"\(|\)|""(?:\\.|[^""])*""|[^\s()]+"; return Regex.Matches(input, p).Cast<Match>().Select(m => m.Value).ToList(); }
        private SNode ParseNode() { if (_tokens[_position++] != "(") throw new FormatException("Node must start with '('."); var n = new SNode { Name = _tokens[_position++] }; if (_tokens[_position] == ":") _position++; while (_tokens[_position] != ")") { if (_position >= _tokens.Count) throw new FormatException("Missing ')'."); if (_tokens[_position] == "(") n.Children.Add(ParseNode()); else { string v = _tokens[_position++]; if (n.Name == "properties" && _position < _tokens.Count && _tokens[_position] == "=") { var p = new SNode { Name = v }; _position++; p.Values.Add(CleanToken(_tokens[_position++])); n.Children.Add(p); } else n.Values.Add(CleanToken(v)); } } _position++; return n; }
        private string CleanToken(string t) { if (t.StartsWith("\"") && t.EndsWith("\"")) return t.Substring(1, t.Length - 2); return t; }
    }
    #endregion








}