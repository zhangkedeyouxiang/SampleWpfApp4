using AutoSfcGenerator.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSfcGenerator.Mermaid.Models
{
    public class MermaidEdge
    {
        public string SourceId { get; set; }
        public string TargetId { get; set; }

        public MermaidEdge(string sourceId, string targetId)
        {
            SourceId = sourceId;
            TargetId = targetId;
        }
    }
    public class MermaidGraphModels
    {
        public string Direction { get; set; } = "TD"; // Default is top to bottom
        public HashSet<string> Nodes { get; set; } = new HashSet<string>();
        public List<MermaidEdge> Edges { get; set; } = new List<MermaidEdge>();

        public void AddEdge(string sourceId, string targetId)
        {
            if (!Nodes.Contains(sourceId)) Nodes.Add(sourceId);
            if (!Nodes.Contains(targetId)) Nodes.Add(targetId);
            Edges.Add(new MermaidEdge(sourceId, targetId));
        }

        public void Clear()
        {
            Nodes.Clear();
            Edges.Clear();
        }
    }
}
