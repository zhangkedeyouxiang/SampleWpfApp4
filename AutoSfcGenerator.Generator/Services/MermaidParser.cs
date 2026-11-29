using AutoSfcGenerator.Generator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AutoSfcGenerator.Generator.Services;
public static class MermaidParser
{
    // 优化 1：将正则表达式提取为静态只读，避免每次调用 Parse 时重复编译正则引擎，极大提升性能
    private static readonly Regex NodeRegex = new Regex(@"^\s*([a-zA-Z0-9_]+)(?:\[(.*?)\]|\{(.*?)\})\s*$", RegexOptions.Compiled);
    private static readonly Regex EdgeRegex = new Regex(@"^\s*([a-zA-Z0-9_]+)\s*(?:-->|--\s*""?([^""]*)""?\s*-->)\s*([a-zA-Z0-9_]+)\s*$", RegexOptions.Compiled);

    public static Dictionary<string, GraphNode> Parse(string mermaidText)
    { 
        // 优化 2：【第一道防护】卫语句。如果文本为空、null 或全空格，直接返回空字典，防止 .Split 闪退
        if (string.IsNullOrWhiteSpace(mermaidText))
        {
            return new Dictionary<string, GraphNode>();
        }

        var nodes = new Dictionary<string, GraphNode>();
        var lines = mermaidText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines)
        {
            var nodeMatch = NodeRegex.Match(line);
            if (nodeMatch.Success)
            {
                var id = nodeMatch.Groups[1].Value;
                bool isDecision = nodeMatch.Groups[3].Success;
                var label = isDecision ? nodeMatch.Groups[3].Value : nodeMatch.Groups[2].Value;

                if (!nodes.ContainsKey(id)) 
                    nodes[id] = new GraphNode(id, label);
                else 
                    nodes[id].Label = label;
                    
                nodes[id].IsDecisionNode = isDecision;
                continue; // 匹配到节点就跳过后面的连线匹配，提高效率
            }

            var edgeMatch = EdgeRegex.Match(line);
            if (edgeMatch.Success)
            {
                var sourceId = edgeMatch.Groups[1].Value;
                var label = edgeMatch.Groups[2].Value;
                var targetId = edgeMatch.Groups[3].Value;

                if (!nodes.ContainsKey(sourceId)) 
                    nodes[sourceId] = new GraphNode(sourceId, sourceId);
                if (!nodes.ContainsKey(targetId)) 
                    nodes[targetId] = new GraphNode(targetId, targetId);

                var sourceNode = nodes[sourceId];
                var targetNode = nodes[targetId];

                // 优化 3：这里原有的 LINQ Any 判断很安全，防止了重复连线
                if (!sourceNode.OutgoingEdges.Any(e => e.Target == targetNode))
                    sourceNode.OutgoingEdges.Add(new GraphEdge(targetNode, label));
                    
                if (!targetNode.IncomingNodes.Contains(sourceNode))
                    targetNode.IncomingNodes.Add(sourceNode);
            }
        }
        
        return nodes;
    }
}