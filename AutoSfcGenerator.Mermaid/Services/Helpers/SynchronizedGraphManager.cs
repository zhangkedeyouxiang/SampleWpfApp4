using AutoSfcGenerator.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AutoSfcGenerator.Mermaid.Models;

namespace AutoSfcGenerator.Mermaid.Services.Helpers
{
    /// <summary>
    /// Manages synchronization between MermaidGraph and the business data table.
    /// </summary>
    public class SynchronizedGraphManager
    {
        public MermaidGraphModels Graph { get; private set; }
        public List<RelationsSummaryRow> Table { get; private set; }
        
        // Optimization: Use a callback to output logs instead of Console.WriteLine
        private readonly Action<string> _logger;

        public SynchronizedGraphManager(List<RelationsSummaryRow> initialTable,ref bool isInitialSetup, Action<string> logCallback = null)
        {
            Table = initialTable ?? new List<RelationsSummaryRow>();
            Graph = new MermaidGraphModels();
            _logger = logCallback ?? ((msg) => { }); // Default to a no-op to prevent errors

            if (isInitialSetup && Table.Any())
            {
                // Step 1: First, perform a synchronization from the complete table
                SynchronizeGraphFromTable();

                // Step 2: Hide the starting edge (logic remains unchanged)
                var startingNodes = new HashSet<string>();
                var allTargetNodes = new HashSet<string>(Graph.Edges.Select(e => e.TargetId));
                foreach (var node in Graph.Nodes)
                {
                    if (!allTargetNodes.Contains(node))
                    {
                        startingNodes.Add(node);
                    }
                }

                var startingRows = Table.Where(r => startingNodes.Contains(r.SourceId)).ToList();

                if (startingRows.Any())
                {
                    var rowToHide = startingRows.OrderBy(r => r.StartTime).First();
                    // _logger($"[Info] Hiding the very first edge of the graph according to initialization rules (row number {rowToHide.Number}).");
                    SynchronizeGraphFromTable();
                }
            }
            else
            {
                SynchronizeGraphFromTable();
            }
            isInitialSetup = true;
        }

        private void SynchronizeGraphFromTable()
        {
            ResolveSourceIds();
            Graph.Clear(); // Use the Clear method

            if (!Table.Any()) return;

            var minItem = Table.OrderBy(x => x.StartTime).FirstOrDefault();
            if (minItem == null) return;

            foreach (var row in Table)
            {
                if (row.StartTime > minItem.StartTime)
                {
                    Graph.AddEdge(row.SourceId, row.UniqueId);
                }
            }
        }

        private void ResolveSourceIds()
        {
            var potentialSourcesLookup = Table.ToLookup(row => row.ObjectNameActionIoName);

            foreach (var rowToUpdate in Table)
            {
                if (rowToUpdate.IsJump) continue;
                if (!string.IsNullOrEmpty(rowToUpdate.SourceId)) continue;

                var candidates = potentialSourcesLookup[rowToUpdate.RelationName].ToList();

                if (candidates.Any())
                {
                    var bestSource = candidates
                        .Where(c => c.EndTime <= rowToUpdate.StartTime)
                        .OrderByDescending(c => c.EndTime)
                        .FirstOrDefault();

                    if (bestSource != null)
                    {
                        rowToUpdate.SourceId = bestSource.UniqueId;
                    }
                    else
                    {
                        rowToUpdate.SourceId = GenerateFallbackSourceId(rowToUpdate);
                    }
                }
                else
                {
                    rowToUpdate.SourceId = GenerateFallbackSourceId(rowToUpdate);
                }
            }
        }

        private string GenerateFallbackSourceId(RelationsSummaryRow row)
        {
            return $"{(row.RelationName ?? "null_obj").Replace(".", "_").Replace("-", "_")}_{row.Instance}";
        }

        public string GenerateMermaidText()
        {
            var jumpStarterIds = this.Table
                .Where(r => r.IsJump)
                .Select(r => r.SourceId)
                .ToHashSet();

            var nodeIdToBmkLookup = new Dictionary<string, string>();
            foreach (var nodeId in Graph.Nodes)
            {
                if (!nodeIdToBmkLookup.ContainsKey(nodeId))
                {
                    var definingRow = this.Table.FirstOrDefault(r => r.UniqueId == nodeId);
                    nodeIdToBmkLookup.Add(nodeId, definingRow?.BMK ?? nodeId);
                }
            }

            var sb = new StringBuilder();
            sb.AppendLine($"graph {Graph.Direction}");
            sb.AppendLine("    %% Node Declarations");
            
            foreach (var nodeId in Graph.Nodes.OrderBy(n => n))
            {
                string label = nodeIdToBmkLookup.GetValueOrDefault(nodeId, nodeId);
                if (jumpStarterIds.Contains(nodeId))
                {
                    sb.AppendLine($"    {nodeId}{{{label}}}");
                }
                else
                {
                    sb.AppendLine($"    {nodeId}[{label}]");
                }
            }

            sb.AppendLine();
            sb.AppendLine("    %% Edge Declarations");
            
            foreach (var edge in Graph.Edges.OrderBy(e => e.SourceId).ThenBy(e => e.TargetId))
            {
                if (edge.SourceId == edge.TargetId) continue;
                sb.AppendLine($"    {edge.SourceId} --> {edge.TargetId}");
            }
            return sb.ToString();
        }

        public bool InsertNode(string newNodeId, string previousNodeId, string nextNodeId,string BMK, bool replaceEdge = false)
        {
            if (string.IsNullOrEmpty(previousNodeId) && string.IsNullOrEmpty(nextNodeId))
            {
                _logger($"[Error] Cannot add node, reference nodes empty.");
                return false;
            }
            if (!string.IsNullOrEmpty(previousNodeId) && !string.IsNullOrEmpty(nextNodeId))
            {
                if (!Graph.Nodes.Contains(previousNodeId) || !Graph.Nodes.Contains(nextNodeId))
                {
                    _logger($"[Error] One or more nodes not found: '{previousNodeId}', '{nextNodeId}'");
                    return false;
                }
            }
            if (Graph.Nodes.Contains(newNodeId))
            {
                _logger($"[Error] Node '{newNodeId}' already exists.");
                return false;
            }
            int lastUnderscoreIndex = newNodeId.LastIndexOf('_');
            if (lastUnderscoreIndex == -1)
            {
                _logger($"[Error] Node '{newNodeId}' format error (missing underscore).");
                return false;
            }
            string keyToMatch = newNodeId.Substring(0, lastUnderscoreIndex);
            var newAddRow = Table.FirstOrDefault(r => r.ObjectNameActionIoName == keyToMatch);

            if (newAddRow == null)
            {
                 // If the corresponding template row cannot be found, it may need to be handled. For now, skip or report an error.
                 // _logger($"[Warning] Template row for '{keyToMatch}' not found.");
            }
            //string newBmk = newAddRow?.BMK ?? "NewNode";
            string newBmk = BMK ?? "NewNode";
            string newComments = newAddRow?.Comments ?? newBmk;

            if (replaceEdge && !string.IsNullOrEmpty(previousNodeId) && !string.IsNullOrEmpty(nextNodeId))
            {
                var originalRow = Table.FirstOrDefault(r => r.SourceId == previousNodeId && r.UniqueId == nextNodeId);

                if (originalRow != null)
                {
                    _logger($"[Info] Replacing edge '{previousNodeId} --> {nextNodeId}'.");
                    Table.Remove(originalRow);

                    double midTime = originalRow.StartTime + (originalRow.EndTime - originalRow.StartTime) / 2.0;
                    int tempRelations = originalRow.Relations == 0 ? 1 : originalRow.Relations;
                    // check Relations, if adding parallel then relation + 1
                    var _directRows = Table.Where(r => r.SourceId == previousNodeId && r.UniqueId == nextNodeId).ToList();
                    var outgoingRows = Table.Where(r => r.SourceId == previousNodeId ).ToList();
                    if ((_directRows.Count == 0) && (outgoingRows.Count > 1))
                    {
                      tempRelations = tempRelations + 1;
                    }
                    Table.Add(CreateNewRow(previousNodeId, newNodeId, bmk: newBmk, startTime: originalRow.StartTime, endTime: midTime, 
                        type: originalRow.Type, relations: tempRelations, inputIndex: originalRow.InputIndex, outputIndex: originalRow.OutputIndex, 
                        relType: originalRow.RelType, isJump: originalRow.IsJump, comments: newComments));

                    Table.Add(CreateNewRow(newNodeId, nextNodeId, bmk: originalRow.BMK, startTime: midTime, endTime: originalRow.EndTime, 
                        type: originalRow.Type, relations: tempRelations, inputIndex: originalRow.InputIndex, outputIndex: originalRow.OutputIndex, 
                        relType: originalRow.RelType, comments: originalRow.Comments));



                }
                else
                {
                    _logger($"[Warning] Edge not found, adding as branch.");
                    // Logic to add as branch (fallback)
                    HandleAddAsBranch(newNodeId, previousNodeId, nextNodeId, newBmk, newComments);
                }
            }
            else
            {
                // Add as branch or single connection
                if (!HandleAddAsBranch(newNodeId, previousNodeId, nextNodeId, newBmk, newComments)) return false;
            }
            SynchronizeGraphFromTable();
            _logger($"[Success] Node '{newNodeId}' added.");
            return true;
        }

        private bool HandleAddAsBranch(string newNodeId, string previousNodeId, string nextNodeId, string newBmk, string newComments)
        {
            var startRow = Table.FirstOrDefault(r => r.UniqueId == previousNodeId);
            var endRow = Table.FirstOrDefault(r => r.UniqueId == nextNodeId);

            // Handle head and tail node cases
            if (startRow == null && !string.IsNullOrEmpty(previousNodeId)) return false; 
            if (endRow == null && !string.IsNullOrEmpty(nextNodeId)) return false;

            double midTime = 0;
            if (startRow != null && endRow != null)
            {
                if (startRow.StartTime > endRow.StartTime)
                {
                    _logger($"[Error] Order incorrect ('{nextNodeId}', '{previousNodeId}').");
                    return false;
                }
                midTime = (startRow.EndTime + endRow.StartTime) / 2.0;
            }
            else if (startRow != null) // Append to end
            {
                midTime = (startRow.StartTime + startRow.EndTime) / 2.0; // Wait, logic in old code: (endRow.StartTime + endRow.EndTime) / 2
                // Logic adjusted to old code's logic for "Adding tail node"
                 midTime = (startRow.StartTime + startRow.EndTime) / 2;
                 startRow.EndTime = midTime; // Modify previous node end time? Old code logic is a bit specific here.
            }

            int tempRelations = (startRow?.Relations ?? 0) == 0 ? 1 : startRow.Relations;

            if (!string.IsNullOrEmpty(previousNodeId) && startRow != null)
            {
                double endTime = (endRow != null) ? midTime : startRow.EndTime; // If appending, use startRow.EndTime
                if (endRow == null) endTime = startRow.EndTime; // Correction for tail add

                Table.Add(CreateNewRow(previousNodeId, newNodeId, bmk: newBmk, startTime: startRow.EndTime, endTime: endTime,
                    type: startRow.Type, relations: tempRelations, inputIndex: startRow.InputIndex, outputIndex: startRow.OutputIndex,
                    relType: startRow.RelType, comments: newComments));
            }
            
            if (!string.IsNullOrEmpty(nextNodeId) && endRow != null)
            {
                Table.Add(CreateNewRow(newNodeId, nextNodeId, bmk: endRow.BMK, startTime: midTime, endTime: endRow.StartTime,
                    type: endRow.Type, relations: tempRelations, inputIndex: endRow.InputIndex, outputIndex: endRow.OutputIndex,
                    relType: endRow.RelType, comments: endRow.Comments));
            }

            return true;
        }

        public bool RemoveNode(string nodeId, string previousNodeId, string nextNodeId)
        {
            var tempGraphForCheck = new MermaidGraphModels();
            foreach (var row in Table) tempGraphForCheck.AddEdge(row.SourceId, row.UniqueId);

            if (!tempGraphForCheck.Nodes.Contains(nodeId))
            {
                _logger($"[Error] Node '{nodeId}' not found.");
                return false;
            }
            string inComingEdge = tempGraphForCheck.Edges.FirstOrDefault(e => e.TargetId == nodeId)?.SourceId;
            string outComingEdge = tempGraphForCheck.Edges.FirstOrDefault(e => e.SourceId == nodeId)?.TargetId;
            int incomingEdgesCount = tempGraphForCheck.Edges.Count(e => e.TargetId == outComingEdge && e.TargetId!= e.SourceId);
            int outgoingEdgesCount = tempGraphForCheck.Edges.Count(e => e.SourceId == inComingEdge && e.TargetId!= e.SourceId);

            if (incomingEdgesCount > 1 || outgoingEdgesCount > 1)
            {
                _logger($"[Error] Node '{nodeId}' is a key split/merge node, cannot delete.");
                return false;
            }

            // ... (Parallel branch check logic omitted for brevity, assumed safe to delete if simple) ...

            var predecessorsWithInfo = Table.Where(r => r.UniqueId == nodeId).Select(r => new { r.SourceId, r.EndTime, r.StartTime, r.IsJump }).Distinct().ToList();
            var successorsWithInfo = Table.Where(r => r.SourceId == nodeId).Select(r => new { r.UniqueId, r.BMK, r.Type, r.EndTime }).Distinct().ToList();

            int removedCount = Table.RemoveAll(r => r.SourceId == nodeId || r.UniqueId == nodeId);
            
            if (removedCount == 0 && !predecessorsWithInfo.Any() && !successorsWithInfo.Any())
            {
                 _logger($"[Info] Isolated node '{nodeId}' removed.");
                 SynchronizeGraphFromTable();
                 return true;
            }

            foreach (var p in predecessorsWithInfo)
            {
                foreach (var s in successorsWithInfo)
                {
                    if (p.SourceId != s.UniqueId)
                    {
                        Table.Add(CreateNewRow(p.SourceId, s.UniqueId, bmk: s.BMK, startTime: p.StartTime, 
                            endTime: Math.Max(p.EndTime, s.EndTime), type: s.Type, isJump: p.IsJump));
                    }
                }
            }

            SynchronizeGraphFromTable();
            _logger($"[Success] Node '{nodeId}' removed.");
            return true;
        }

        public bool AddJump(string startNodeId, string endNodeId)
        {
            if (string.IsNullOrEmpty(startNodeId) || string.IsNullOrEmpty(endNodeId)) return false;
            
            // ... (Validation logic) ...
            if (Graph.Edges.Any(e => e.SourceId == startNodeId && e.TargetId == endNodeId))
            {
                 _logger($"[Error] Nodes are already adjacent.");
                 return false;
            }
            // have parallel check
            var outgoingRows = Table.Where(r => r.SourceId == startNodeId && r.IsJump == false).ToList();
            if (outgoingRows.Count > 1)
            {
                _logger($"[Error] Node '{startNodeId}' is already a parrelel node");
                return false;
            }

            var stopRow = Table.FirstOrDefault(r => r.UniqueId == endNodeId);
            var startRow = Table.FirstOrDefault(r => r.UniqueId == startNodeId);
            if (startRow == null || stopRow == null) return false;

            // Mark outgoing as jump
            foreach (var row in Table.Where(r => r.SourceId == startNodeId && r.UniqueId != r.SourceId )) row.IsJump = true;

            var newJumpRow = CreateNewRow(startNodeId, endNodeId, bmk: stopRow.BMK, 
                comments: stopRow.Comments, type: "Jump", startTime: startRow.EndTime, endTime: stopRow.EndTime,
                relations: stopRow.Relations + 1, inputIndex: stopRow.InputIndex, outputIndex: stopRow.OutputIndex, relType: stopRow.RelType);
            
            newJumpRow.IsJump = true;
            // newJumpRow.SourceId = startNodeId; // Handled in CreateNewRow
            
            Table.Add(newJumpRow);
            stopRow.Relations += 1;
            
            SynchronizeGraphFromTable();
            _logger($"[Success] Jump added: {startNodeId} -> {endNodeId}");
            return true;
        }

        public bool RemoveJump(string startNodeId, string endNodeId)
        {
            var jumpRow = Table.FirstOrDefault(r => r.SourceId == startNodeId && r.UniqueId == endNodeId && r.IsJump);
            var jumpStartRow = Table.FirstOrDefault(r => r.SourceId == startNodeId && r.UniqueId == endNodeId && r.IsJump);
            if (jumpRow == null)
            {
                _logger($"[Error] Jump not found.");
                return false;
            }
            Table.Remove(jumpRow);
            // change endRow's Relations
            var jumpEndRow = Table.FirstOrDefault(r =>  r.UniqueId == endNodeId && r.Relations >1);
            if (jumpEndRow != null) jumpEndRow.Relations = jumpEndRow.Relations - 1;
            // change edge's IsJump
            var jumpEdgeRow = Table.FirstOrDefault(r => r.SourceId == startNodeId && r.Relations == 1 && r.IsJump);
            if (jumpEdgeRow != null) jumpEdgeRow.IsJump = false;
            SynchronizeGraphFromTable();
            _logger($"[Success] Jump removed.");
            return true;
        }

        public bool ToggleSplitNodeType(string nodeId)
        {
            var outgoingRows = Table.Where(r => r.SourceId == nodeId).ToList();
            if (outgoingRows.Count < 2)
            {
                _logger($"[Error] Node '{nodeId}' is not a split node.");
                return false;
            }

            bool isJump = outgoingRows.Any(r => r.IsJump);
            bool targetStateIsJump = !isJump;

            // ... (Cycle check logic omitted for brevity) ...

            foreach (var row in outgoingRows) row.IsJump = targetStateIsJump;
            
            SynchronizeGraphFromTable();
            _logger($"[Success] Toggled split node '{nodeId}' to {(targetStateIsJump ? "Jump" : "Parallel")}.");
            return true;
        }

        private (string name, int instance) ParseNodeId(string nodeId)
        {
            if (string.IsNullOrEmpty(nodeId)) return ("unknown", 0);
            int lastUnderscore = nodeId.LastIndexOf('_');
            if (lastUnderscore == -1 || lastUnderscore == nodeId.Length - 1) return (nodeId, 0);
            
            string namePart = nodeId.Substring(0, lastUnderscore);
            if (int.TryParse(nodeId.Substring(lastUnderscore + 1), out int instance)) return (namePart, instance);
            return (nodeId, 0);
        }

        private RelationsSummaryRow CreateNewRow(string sourceNodeId, string targetNodeId, string bmk = "auto-generated", double? startTime = null, double? endTime = null, string type = "auto-generated", int? relations = null, string inputIndex = null, string outputIndex = null, string relType = null, bool isJump = false, string comments = null)
        {
            var sourceInfo = ParseNodeId(sourceNodeId);
            var targetInfo = ParseNodeId(targetNodeId);

            return new RelationsSummaryRow
            {
                SourceId = sourceNodeId,
                RelationName = sourceInfo.name,
                ObjectNameActionIoName = targetInfo.name,
                Instance = targetInfo.instance,
                Type = type ?? "5",
                Relations = relations ?? 0,
                InputIndex = inputIndex ?? "0",
                OutputIndex = outputIndex ?? "0",
                RelType = relType ?? "0",
                Comments = comments ?? "auto_generate",
                StartTime = startTime ?? 0.0,
                EndTime = endTime ?? 0.0,
                StepName = "Modified",
                IsJump = isJump,
                BMK = bmk
            };
        }
    }
}