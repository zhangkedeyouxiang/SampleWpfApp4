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
    private static readonly Regex EdgeRegex = new Regex(
        @"^\s*([a-zA-Z0-9_]+)(?:\[(.*?)\]|\{(.*?)\})?\s*(?:(-->|-\.->|==>)(?:\|([^|]*)\|)?|--\s*""?([^""]*)""?\s*-->)\s*([a-zA-Z0-9_]+)(?:\[(.*?)\]|\{(.*?)\})?\s*$",
        RegexOptions.Compiled);

    public static Dictionary<string, GraphNode> Parse(string mermaidText)
    { 
        // 优化 2：【第一道防护】卫语句。如果文本为空、null 或全空格，直接返回空字典，防止 .Split 闪退
        if (string.IsNullOrWhiteSpace(mermaidText))
        {
            return new Dictionary<string, GraphNode>();
        }

        var nodes = new Dictionary<string, GraphNode>();
        var lines = mermaidText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith("%%") ||
                line.StartsWith("graph ", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("flowchart ", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var nodeMatch = NodeRegex.Match(line);
            if (nodeMatch.Success)
            {
                var id = nodeMatch.Groups[1].Value;
                bool isDecision = nodeMatch.Groups[3].Success;
                var label = isDecision ? nodeMatch.Groups[3].Value : nodeMatch.Groups[2].Value;

                RegisterOrUpdateNode(nodes, id, label, isDecision, hasDeclaration: true);
                continue; // 匹配到节点就跳过后面的连线匹配，提高效率
            }

            var edgeMatch = EdgeRegex.Match(line);
            if (edgeMatch.Success)
            {
                var sourceId = edgeMatch.Groups[1].Value;
                bool sourceHasDecl = edgeMatch.Groups[2].Success || edgeMatch.Groups[3].Success;
                bool sourceIsDecision = edgeMatch.Groups[3].Success;
                var sourceLabel = sourceIsDecision ? edgeMatch.Groups[3].Value : (edgeMatch.Groups[2].Success ? edgeMatch.Groups[2].Value : sourceId);

                var arrowSymbol = edgeMatch.Groups[4].Success ? edgeMatch.Groups[4].Value : "-->";
                var label = edgeMatch.Groups[5].Success ? edgeMatch.Groups[5].Value.Trim() : (edgeMatch.Groups[6].Success ? edgeMatch.Groups[6].Value.Trim() : string.Empty);

                var targetId = edgeMatch.Groups[7].Value;
                bool targetHasDecl = edgeMatch.Groups[8].Success || edgeMatch.Groups[9].Success;
                bool targetIsDecision = edgeMatch.Groups[9].Success;
                var targetLabel = targetIsDecision ? edgeMatch.Groups[9].Value : (edgeMatch.Groups[8].Success ? edgeMatch.Groups[8].Value : targetId);

                var sourceNode = RegisterOrUpdateNode(nodes, sourceId, sourceLabel, sourceIsDecision, sourceHasDecl);
                var targetNode = RegisterOrUpdateNode(nodes, targetId, targetLabel, targetIsDecision, targetHasDecl);

                // 优化 3：这里原有的 LINQ Any 判断很安全，防止了重复连线
                if (!sourceNode.OutgoingEdges.Any(e => e.Target == targetNode))
                    sourceNode.OutgoingEdges.Add(new GraphEdge(targetNode, label, arrowSymbol));
                    
                if (!targetNode.IncomingNodes.Contains(sourceNode))
                    targetNode.IncomingNodes.Add(sourceNode);
            }
        }
        
        return nodes;
    }

    private static GraphNode RegisterOrUpdateNode(Dictionary<string, GraphNode> nodes, string id, string label, bool isDecision, bool hasDeclaration)
    {
        if (!nodes.TryGetValue(id, out var node))
        {
            node = new GraphNode(id, label) { IsDecisionNode = hasDeclaration && isDecision };
            nodes[id] = node;
        }
        else if (hasDeclaration)
        {
            node.Label = label;
            node.IsDecisionNode = isDecision;
        }
        return node;
    }
}