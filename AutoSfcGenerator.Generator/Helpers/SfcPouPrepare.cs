using AutoSfcGenerator.Generator.Services;
using AutoSfcGenerator.Generator.Models;
using AutoSfcGenerator.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AutoSfcGenerator.Generator.Helpers
{
    public class SfcPouPrepare
    {
        // --- dependence idtem ---
        private readonly SfcActionExpressionGenerator _actionGenerator;

        // --- states Field---
        private readonly List<RelationsSummaryRow> _sortedRows;
        private readonly Dictionary<string, GraphNode> _graph;

        private readonly SFC _sfcBody = new();
        private readonly HashSet<string> _processedNodes = new();
        private readonly Dictionary<string, SfcStep> _createdSteps = new();

        // Rendezvous Tracking
        private readonly HashSet<string> _convergenceNodeIds = new();
        private readonly HashSet<string> _targetOfConnectionIds = new(); // Extremely important optimization for fast lookup of Jump sources

        // calulator
        private int _localIdCounter = 1;
        private int _branchId = 0;
        private int _stepNoCounter = 9;
        private int _currentSelectIndex = -1;
        private BranchContext _tempContext;

        public List<SfcAction> PouActions { get; } = new();

        // --- constant define ---
        private const string InitialStepName = "N000";
        private const string FinishStepName = "N999";
        private const string DoneActionLine = "_env.ChainControl := OpconChainControl.DONE;";
        private const string AlternativeSelectLine = "//TODO add condition here \r\nIF TRUE\r\nTHEN\r\n  _retVal := OK;\r\nELSE\r\n  _retVal := JUMP1;\r\nEND_IF";
        private List<PeripheralConfig> _currentConfigurations;
        // --- pre-compile Regular Expression---
        private static readonly Regex _numberRegex = new Regex(@"\d+", RegexOptions.Compiled);

        /// <summary>
        /// constructor function
        /// </summary>
        public SfcPouPrepare(string mermaidText, List<RelationsSummaryRow> relations, List<PeripheralConfig> CurrentConfigurations)
        {
            // Initialize dependencies (in a real project, it is recommended to inject them through a DI container)
            _actionGenerator = new SfcActionExpressionGenerator();
            _currentConfigurations = CurrentConfigurations;
            _sortedRows = relations
                .OrderBy(s => s.StartTime)
                .ThenBy(s => s.Relations)
                .ThenBy(s => s.ObjectNameActionIoName)
                .ThenBy(s => s.UniqueId)
                .ToList();

            //("--- Step 1: Analysis Mermaid text ---");
            _graph = MermaidParser.Parse(mermaidText);
            //($"Parsing completed, {_graph.Count} nodes found.");

            PreAnalyzeGraph();
        }

        /// <summary>
        /// Pre-analyzes the graph structure to identify convergence points.
        /// </summary>
        private void PreAnalyzeGraph()
        {
            //("\n--- Step 1.5: Pre-analysis diagram structure ---");
            foreach (var node in _graph.Values)
            {
                if (node.IncomingNodes.Count > 1)
                {
                    _convergenceNodeIds.Add(node.Id);
                }
            }
            //($"Analysis finished, {_convergenceNodeIds.Count} potential convergence nodes found.");
        }

        public SFC GenerateSfc()
        {
            //("\n--- Step 2: Start generate SFC ---");

            // 1. Find the starting nodes
            var startNodes = _graph.Values.Where(n => n.IncomingNodes.Count == 0).ToList();
            if (!startNodes.Any() && _graph.Any())
            {
                startNodes.Add(_graph.Values.First());
            }

            // 2. Create the initial step
            CreateInitStep();

            // 3. Process the main flow
            foreach (var startNode in startNodes)
            {
                if (_processedNodes.Contains(startNode.Id)) continue;

                var startRow = FindRowByUniqueId(startNode.Id, _sortedRows);
                if (startRow != null)
                {
                    ProcessNode(startNode, startRow, null, BranchContext.None, false);
                }
                else
                {
                    var nextNode = FindNextNodes(startNode).FirstOrDefault();
                    if (nextNode != null)
                    {
                        var nextRow = FindRowByUniqueId(nextNode.Id, _sortedRows);
                        ProcessNode(nextNode, nextRow, null, BranchContext.None, false);
                    }
                }
            }

            // 4. Create the finish step and jump
            CreateFinishStep();
            AddJumpStepIfNeeded();

            return _sfcBody;
        }

        // Core recursive logic

        #region Core process control (retaining the original logical structure)

        private (SfcElementBaseCommon element, GraphNode node) ProcessNode(GraphNode currentNode, RelationsSummaryRow row, SfcElementBaseCommon previousElement, BranchContext context, bool skip, int branchIndex = -1)
        {
            if (currentNode == null) return (previousElement, null);

            // Convergence point check
            if (_convergenceNodeIds.Contains(currentNode.Id) && !_createdSteps.ContainsKey(currentNode.Id) && (branchIndex > -1) && !skip)
            {
                //($"Branch terminated before a known convergence point '{currentNode.Id}'.");
                _tempContext = context;
                return (previousElement, currentNode);
            }

            var successors = FindNextNodes(currentNode, false);

            // Branch handling
            if (currentNode.IsDecisionNode)
            {
                var startRow = FindRowByUniqueId(currentNode.Id, _sortedRows);
                _tempContext = context;
                return HandleSelectDivergence(currentNode, startRow, previousElement, successors, branchIndex, context);
            }
            if (currentNode.OutgoingEdges.Count > 1)
            {
                var startRow = FindRowByUniqueId(currentNode.Id, _sortedRows);
                _tempContext = context;
                return HandleDivergence(currentNode, startRow, previousElement, successors, branchIndex, context);
            }

            // Linear sequence processing
            var startRow1 = FindRowByUniqueId(currentNode.Id, _sortedRows);
            _tempContext = context;
            if (context == BranchContext.Selection)
            {
                //select
                return GenerateExtendedLinearSequenceSelect(currentNode, startRow1, previousElement, branchIndex, context);
            }
            //parallel
            return GenerateExtendedLinearSequence(currentNode, startRow1, previousElement, branchIndex, context);
        }

        private (SfcElementBaseCommon, GraphNode) HandleDivergence(GraphNode currentNode, RelationsSummaryRow row, SfcElementBaseCommon previousElement, List<GraphNode> branches, int branchIndex, BranchContext context)
        {
            _processedNodes.Add(currentNode.Id);
            var actRow = FindRowByUniqueId(currentNode.Id, _sortedRows);

            // Use the refactored method to create Steps
            var (mainStep, followUpStep) = CreateStepPair(actRow, previousElement, branchIndex);

            var transition = CreateTransition(followUpStep, branchIndex, 0, 0);
            _sfcBody.Elements.Add(transition);
            return GenerateDivergence(transition, branches, context, branchIndex);
        }

        private (SfcElementBaseCommon, GraphNode) HandleSelectDivergence(GraphNode currentNode, RelationsSummaryRow row, SfcElementBaseCommon previousElement, List<GraphNode> branches, int branchIndex, BranchContext context)
        {
            _processedNodes.Add(currentNode.Id);
            var actRow = FindRowByUniqueId(currentNode.Id, _sortedRows);

            var (mainStep, followUpStep) = CreateStepPair(actRow, previousElement, branchIndex);
            var selectStep = CreateSelectStep(actRow, followUpStep, branchIndex);
            _sfcBody.Elements.Add(selectStep);

            return GenerateSelectDivergence(selectStep, branches, currentNode, context, branchIndex);
        }

        private (SfcElementBaseCommon element, GraphNode node) GenerateExtendedLinearSequence(GraphNode currentNode, RelationsSummaryRow row, SfcElementBaseCommon previousElement, int branchIndex, BranchContext context)
        {
            _processedNodes.Add(currentNode.Id);
            var nextNode = FindNextNodes(currentNode).FirstOrDefault();
            bool isBranchEnd = nextNode == null || _convergenceNodeIds.Contains(nextNode.Id);

            if (isBranchEnd && branchIndex > -1)
            {
                // Special handling for branch end
                var step = CreateMainStep(row, previousElement, false, branchIndex);
                _sfcBody.Elements.Add(step);

                if (isBranchEnd)
                {
                    var transition = CreateTransition(step, branchIndex, 0, 0);
                    _sfcBody.Elements.Add(transition);

                    var (waitStep, branchStep) = CreateWaitBranchStepBlock(row, step, transition, branchIndex);
                    _stepNoCounter = GetStepNoIncrease(_stepNoCounter);
                    return (branchStep, currentNode);
                }

                var transition1 = CreateTransition(step, branchIndex, 0, 0);
                _sfcBody.Elements.Add(transition1);
                return ProcessNode(nextNode, row, transition1, context, false, branchIndex);
            }
            else
            {
                // Normal Steps A -> B logic
                var (mainStep, followUpStep) = CreateStepPair(row, previousElement, branchIndex);

                if (nextNode == null || _processedNodes.Contains(nextNode.Id))
                {
                    return (followUpStep, currentNode);
                }

                var transitionToNext = CreateTransition(followUpStep, branchIndex, 0, 0);
                _sfcBody.Elements.Add(transitionToNext);

                return ProcessNode(nextNode, row, transitionToNext, context, false, branchIndex);
            }
        }

        // ... GenerateExtendedLinearSequenceSelect (similar logic, omitted for brevity, logic remains unchanged) ...
        private (SfcElementBaseCommon element, GraphNode node) GenerateExtendedLinearSequenceSelect(GraphNode currentNode, RelationsSummaryRow row, SfcElementBaseCommon previousElement, int branchIndex, BranchContext context)
        {
            _processedNodes.Add(currentNode.Id);
            var nextNode = FindNextNodes(currentNode).FirstOrDefault();
            var nextNextNode = FindNextNodes(nextNode).FirstOrDefault();
            bool isBranchEnd = nextNode == null || _convergenceNodeIds.Contains(nextNode.Id);

            if ((isBranchEnd) && (branchIndex > -1))
            {
                var (mainStep, followUpStep) = CreateStepPair(row, previousElement, 0);
                var transitionToNext = CreateTransition(followUpStep, 0, 0, 0);
                _sfcBody.Elements.Add(transitionToNext);

                _currentSelectIndex = branchIndex;
                if (nextNode == null || _processedNodes.Contains(nextNode.Id) || nextNextNode == null)
                {
                    return (transitionToNext, currentNode);
                }

                if (branchIndex > -1) return (transitionToNext, nextNode);

                return ProcessNode(nextNode, row, transitionToNext, context, false, branchIndex);

            }
            else
            {
                if (currentNode != null)
                {
                    var (mainStep, followUpStep) = CreateStepPair(row, previousElement, 0);

                    if (nextNode == null || _processedNodes.Contains(nextNode.Id))
                    {
                        _currentSelectIndex = branchIndex;
                        return (followUpStep, currentNode);
                    }

                    var transitionToNext = CreateTransition(followUpStep, 0, 0, 0);
                    _sfcBody.Elements.Add(transitionToNext);
                    _currentSelectIndex = branchIndex;
                    return ProcessNode(nextNode, row, transitionToNext, context, false, branchIndex);
                }
                else
                {
                    _currentSelectIndex = branchIndex;
                    return (previousElement, currentNode);
                }
            }
        }

        private (SfcElementBaseCommon element, GraphNode node) GenerateDivergence(SfcElementBaseCommon previousElement, List<GraphNode> branches, BranchContext context, int branchIndex)
        {
            var divergence = new SimultaneousDivergence
            {
                LocalId = GetNextLocalId(),
                Name = $"Branch{GetNextBranchId()}",
                Position = new Position(),
                AddData = new AddData()
            };
            Connect(previousElement, divergence);
            divergence.AddData.DataElements.Add(CreateSfcDivergenceData(divergence.Name));
            _sfcBody.Elements.Add(divergence);

            var branchEnds = new List<(SfcElementBaseCommon element, GraphNode node)>();
            int i = 0;
            foreach (var branchStartNode in branches)
            {
                var actRow = FindRowByUniqueId(branchStartNode.Id, _sortedRows);
                var branchEndResult = ProcessNode(branchStartNode, actRow, divergence, BranchContext.Parallel, false, i);
                if (branchEndResult.element != null) branchEnds.Add(branchEndResult);
                i++;
            }
            return GenerateConvergence(branchEnds, context, branchIndex);
        }

        private (SfcElementBaseCommon element, GraphNode node) GenerateSelectDivergence(SfcElementBaseCommon previousElement, List<GraphNode> branches, GraphNode decisionNode, BranchContext context, int branchIndex)
        {
            var name = $"Branch{GetNextBranchId()}";
            var selectDivergence = new SelectionDivergence
            {
                LocalId = GetNextLocalId(),
                Position = new Position(),
                AddData = new AddData()
            };
            Connect(previousElement, selectDivergence);
            selectDivergence.AddData.DataElements.Add(CreateSfcDivergenceData(name));
            _sfcBody.Elements.Add(selectDivergence);

            var branchEnds = new List<(SfcElementBaseCommon element, GraphNode node)>();
            int i = 0;
            foreach (var edge in decisionNode.OutgoingEdges)
            {
                var transition = CreateTransition(selectDivergence, -1, 0, i);
                _sfcBody.Elements.Add(transition);

                var actRow = FindRowByUniqueId(edge.Target.Id, _sortedRows);
                var branchEndResult = ProcessNode(edge.Target, actRow, transition, BranchContext.Selection, false, i);
                if (branchEndResult.element != null) branchEnds.Add(branchEndResult);
                i++;
            }
            return GenerateSelectConvergence(branchEnds, context, branchIndex);
        }


        private (SfcElementBaseCommon element, GraphNode node) GenerateConvergence(List<(SfcElementBaseCommon element, GraphNode node)> branchEnds, BranchContext context, int branchIndex)
        {
            var validBranchEnds = branchEnds.Where(be => be.element != null && be.node != null).ToList();
            if (validBranchEnds.Count <= 1) return validBranchEnds.FirstOrDefault();

            var convergence = new SimultaneousConvergence
            {
                LocalId = GetNextLocalId(),
                Position = new Position(),
                ConnectionPointOuts = new InVariableOutputConnectionPoint()
            };

            foreach (var (element, _) in validBranchEnds) Connect(element, convergence);
            _sfcBody.Elements.Add(convergence);

            var commonSuccessors = FindCommonSuccessors(validBranchEnds);

            if (commonSuccessors.Count == 1)
            {
                var convergencePointNode = commonSuccessors.First();
                var actRow = FindRowByUniqueId(convergencePointNode.Id, _sortedRows);
                var transition = CreateTransition(convergence, -1, validBranchEnds.Count, 0);
                _sfcBody.Elements.Add(transition);
                return ProcessNode(convergencePointNode, actRow, transition, context, true, branchIndex);
            }

            return (convergence, null);
        }

        private (SfcElementBaseCommon element, GraphNode node) GenerateSelectConvergence(List<(SfcElementBaseCommon element, GraphNode node)> branchEnds, BranchContext context, int branchIndex)
        {
            //var validBranchEnds = branchEnds.Where(be => be.element != null && be.node != null).ToList();
            var validBranchEnds = branchEnds.Where(be => be.node != null).ToList();
            if (validBranchEnds.Count <= 1) return validBranchEnds.FirstOrDefault();

            var selectConvergence = new SelectionConvergence
            {
                LocalId = GetNextLocalId(),
                Position = new Position(),
                ConnectionPointOuts = new InVariableOutputConnectionPoint()
            };

            foreach (var (element, _) in validBranchEnds) Connect(element, selectConvergence);
            _sfcBody.Elements.Add(selectConvergence);

            //check no action branch
            var noActionBranch = branchEnds.Where(be => _convergenceNodeIds.Contains(be.node.Id.ToString())).ToList();
            var commonSuccessors = FindCommonSuccessors(validBranchEnds);
            if ((commonSuccessors.Count != 1) && (noActionBranch.Count == 0))
            {
                //("Selection convergence failed: No unique common successor.");
                return (null, null);
            }

            GraphNode convergencePointNode, nextNode;
            if (noActionBranch.Count == 0) { convergencePointNode = branchEnds[1].node; nextNode = FindNextNodes(convergencePointNode).FirstOrDefault(); }
            else { nextNode = noActionBranch[0].node; }
            
            var actRow = FindRowByUniqueId(nextNode.Id, _sortedRows);
            return ProcessNode(nextNode, actRow, selectConvergence, context, true, branchIndex);
        }

        private HashSet<GraphNode> FindCommonSuccessors(List<(SfcElementBaseCommon element, GraphNode node)> nodes)
        {
            if (!nodes.Any()) return new HashSet<GraphNode>();
            var successorLists = nodes.Select(be => FindNextNodes(be.node, false)).ToList();
            if (successorLists.Any(list => !list.Any())) return new HashSet<GraphNode>();

            var commonSuccessors = new HashSet<GraphNode>(successorLists.First());
            foreach (var list in successorLists.Skip(1)) commonSuccessors.IntersectWith(list);
            return commonSuccessors;
        }

        private List<GraphNode> FindNextNodes(GraphNode currentNode, bool checkProcessed = true)
        {
            if (currentNode == null) return new List<GraphNode>();
            var query = currentNode.OutgoingEdges.Select(e => e.Target);
            if (checkProcessed)
            {
                query = query.Where(next => !_processedNodes.Contains(next.Id) && !_createdSteps.ContainsKey(next.Id));
            }
            return query.ToList();
        }

        #endregion

        // ============================================================
        // ============= Refactored Creation Logic Below ==============
        // ============================================================

        /// <summary>
        /// Generic step creation method: Create Step -> Create Attribute -> Create Action -> Associate
        /// </summary>
        private SfcStep CreateAndRegisterStep(string stepName, string description, string actionContent, bool isInitial, SfcElementBaseCommon previousElement)
        {
            var step = new SfcStep
            {
                LocalId = GetNextLocalId(),
                Name = stepName,
                InitialStep = isInitial,
                Position = new Position(),
                AddData = new AddData()
            };

            string actionName = $"_a{stepName}_active";
            step.AddData.DataElements.Add(CreateSfcAttributesData(stepName, description, actionName, isInitial));

            if (previousElement != null)
            {
                Connect(previousElement, step);
            }

            // Register Action if not exists
            if (!string.IsNullOrEmpty(actionContent) && !PouActions.Any(a => a.Name == actionName))
            {
                string comment = string.Empty;
                if (!string.IsNullOrEmpty(description))
                {
                    // [\r\n]+ 表示匹配一个或多个换行/回车符，统一替换为一个空格
                    comment = Regex.Match(description, @"[\r\n]+").Success 
                              ? Regex.Replace(description, @"[\r\n]+", " ") 
                              : description;
                }
                comment = string.IsNullOrEmpty(comment) ? "" : $"// {comment} \n";
                PouActions.Add(new SfcAction
                {
                    Name = actionName,
                    Body = new SfcActionBody
                    {
                        StBody = new StBody
                        {
                            XhtmlContent = new XmlDocument().CreateCDataSection($"{comment}{actionContent}\n")
                        }
                    },
                    AddData = new AddData
                    {
                        DataElements = { new DataElement { Name = PlcopenXmlNamespaces.ObjectId, HandleUnknown = "discard", ObjectId = GenerateGuid() } }
                    }
                });
            }

            return step;
        }

        /// <summary>
        /// Creates a Step A (Start) and Step B (Wait Done) pair.
        /// </summary>
        private (SfcStep mainStep, SfcStep followUpStep) CreateStepPair(RelationsSummaryRow row, SfcElementBaseCommon previousElement, int branchIndex)
        {
            // 1. Create Step A
            var mainStep = CreateMainStep(row, previousElement, false, branchIndex);
            _sfcBody.Elements.Add(mainStep);

            // 2. Transition
            var transition = CreateTransition(mainStep, branchIndex, 0, 0);
            _sfcBody.Elements.Add(transition);

            // 3. Create Step B
            var followUpStep = CreateFollowUpStep(row, mainStep, branchIndex);
            Connect(transition, followUpStep);
            _sfcBody.Elements.Add(followUpStep);

            return (mainStep, followUpStep);
        }

        /// <summary>
        /// Creates a Wait and Branch Step block.
        /// </summary>
        private (SfcStep waitStep, SfcStep waitBranchStep) CreateWaitBranchStepBlock(RelationsSummaryRow row, SfcStep previousStep, SfcElementBaseCommon previousElement, int branchIndex)
        {
            // 1. Wait Step
            var waitStep = CreateMainWaitStep(row, previousStep, previousElement, false, branchIndex);
            _sfcBody.Elements.Add(waitStep);

            // 2. Transition
            var transition = CreateTransition(waitStep, branchIndex, 0, 0);
            _sfcBody.Elements.Add(transition);

            // 3. Branch Step
            var waitBranchStep = CreateWaitBranchStep(waitStep, branchIndex);
            Connect(transition, waitBranchStep);
            _sfcBody.Elements.Add(waitBranchStep);

            return (waitStep, waitBranchStep);
        }

        private SfcStep CreateMainStep(RelationsSummaryRow row, SfcElementBaseCommon previousElement, bool isInitial, int branchIndex)
        {
            row.Number = GetStepNo();
            var stepName = GetFullStepNumber(row.Number);

            // Find the previous connection element (if null)
            if (previousElement == null)
            {
                previousElement = FindLastSfcElement();
            }

            // Generate code using ActionGenerator
            //important! use datasummarytable.comments to find the correct action code, match the bmk name
            var actionCode = _actionGenerator.ActionExpressionCal(branchIndex, row.BMK, row.Comments, _currentConfigurations);

            return CreateAndRegisterStep(stepName, row.Comments, actionCode, isInitial, previousElement);
        }

        private SfcStep CreateMainWaitStep(RelationsSummaryRow row, SfcStep mainStep, SfcElementBaseCommon previousElement, bool isInitial, int branchIndex)
        {
            row.Number = isInitial ? 0 : GetStepNo();
            var stepName = isInitial ? InitialStepName : mainStep.Name.Substring(0, mainStep.Name.Length - 1) + "5";

            var actionCode = ActionCylinderWaitComment(branchIndex, row.BMK);

            return CreateAndRegisterStep(stepName, "wait done", actionCode, isInitial, previousElement);
        }

        private SfcStep CreateFollowUpStep(RelationsSummaryRow row, SfcStep mainStep, int branchIndex)
        {
            var stepName = mainStep.Name.Substring(0, mainStep.Name.Length - 1) + "5";
            // Note: The previous logic did not connect the transition here; the connection is made externally, so previousElement is passed as null.
            var actionCode = ActionCylinderWaitComment(branchIndex, row.BMK);

            return CreateAndRegisterStep(stepName, "wait done", actionCode, false, null);
        }

        private SfcStep CreateWaitBranchStep(SfcStep waitDoneStep, int branchIndex)
        {
            var stepName = waitDoneStep.Name.Substring(0, waitDoneStep.Name.Length - 1) + "9";
            var actionCode = SfcGenerateTool.GetBranchExpressionRet(branchIndex);

            return CreateAndRegisterStep(stepName, "wait other branch", actionCode, false, null);
        }

        private SfcStep CreateSelectStep(RelationsSummaryRow previousRow, SfcElementBaseCommon previousElement, int branchIndex)
        {
            var transition = CreateTransition(previousElement, branchIndex, 0, 0);
            _sfcBody.Elements.Add(transition);

            previousRow.Number = GetStepNo();
            string stepName = GetFullStepNumber(previousRow.Number);

            // Alternative Select Logic
            var step = CreateAndRegisterStep(stepName, "Alternative select", AlternativeSelectLine, false, transition);
            return step;
        }

        private void CreateInitStep()
        {
            string actionCode = SfcGenerateTool.GetBranchExpressionRet(-1); // usually "_retVal := OK;"
            if (string.IsNullOrEmpty(actionCode)) actionCode = "_retVal := OK;";

            var initStep = CreateAndRegisterStep(InitialStepName, "init step", actionCode, true, null);
            initStep.LocalId = "0";
            _sfcBody.Elements.Add(initStep);

            var transition = CreateTransition(initStep, -1, 0, 0);
            _sfcBody.Elements.Add(transition);
        }

        private void CreateFinishStep()
        {
            if (!_sfcBody.Elements.Any()) return;

            var lastElement = FindLastSfcElement();
            var initialStep = _sfcBody.Elements.OfType<SfcStep>().FirstOrDefault(s => s.InitialStep);

            if (lastElement != null && lastElement != initialStep)
            {
                var transition = CreateTransition(lastElement, -1, 0, 0);
                _sfcBody.Elements.Add(transition);

                var finishStep = CreateAndRegisterStep(FinishStepName, "finish step", DoneActionLine, false, transition);
                _sfcBody.Elements.Add(finishStep);
            }
        }

        private void AddJumpStepIfNeeded()
        {
            if (!_sfcBody.Elements.Any()) return;

            var lastElement = FindLastSfcElement();
            var initialStep = _sfcBody.Elements.OfType<SfcStep>().FirstOrDefault(s => s.InitialStep);

            if (lastElement != null && lastElement != initialStep)
            {
                var transition = CreateTransition(lastElement, -1, 0, 0);
                _sfcBody.Elements.Add(transition);

                var jumpStep = new JumpStep
                {
                    LocalId = GetNextLocalId(),
                    TargetName = InitialStepName,
                    Position = new Position(),
                    AddData = new AddData()
                };
                jumpStep.AddData.DataElements.Add(CreateSfcJumpStepData(jumpStep.TargetName));
                Connect(transition, jumpStep);
                _sfcBody.Elements.Add(jumpStep);
            }
        }

        private SfcElementBaseCommon FindLastSfcElement()
        {
            var allElementIds = _sfcBody.Elements.Select(e => e.LocalId).ToHashSet();
            allElementIds.ExceptWith(_targetOfConnectionIds);

            return allElementIds
                .Select(id => _sfcBody.Elements.First(e => e.LocalId == id))
                .OrderByDescending(e => int.TryParse(e.LocalId, out int val) ? val : 0)
                .FirstOrDefault();
        }

        // --- Helper Methods (Expression Generation) ---

        private SfcTransition CreateTransition(SfcElementBaseCommon previousElement, int branchIndex, int maxBranch, int jumpIndex)
        {
            string expression = "_retVal = OK"; // Default

            if (previousElement is SimultaneousConvergence) expression = GenerateParallelConditionExpression(maxBranch - 1);
            else if (previousElement is SfcStep) expression = GenerateConditionExpression(branchIndex); // Reuse logic if logic is same
            else if (previousElement is SelectionDivergence) expression = $"{GenerateConditionVariable(branchIndex)} = {GenerateJumpVariable(jumpIndex)}";

            var inVar = new InVariable
            {
                LocalId = GetNextLocalId(),
                Expression = expression,
                Position = new Position()
            };
            _sfcBody.Elements.Add(inVar);

            var transition = new SfcTransition
            {
                LocalId = GetNextLocalId(),
                Position = new Position(),
                AddData = new AddData()
            };
            transition.AddData.DataElements.Add(CreateSfcAttributesData(expression, null, null, false, true));

            Connect(previousElement, transition);

            // Connect Condition
            transition.Condition.ConnectionPointIn.Connections.Add(new Connection { RefLocalId = inVar.LocalId });
            _targetOfConnectionIds.Add(inVar.LocalId);

            return transition;
        }

        // Optimized ActionCylinderWaitComment with clearer logic
        public string ActionCylinderWaitComment(int branchId, string bmk)
        {
            // string objectName = "example";
            // var matches = _numberRegex.Matches(bmk); // Use compiled Regex
            // if (matches.Count >= 2)
            // {
            //     objectName = $"Loc{matches[0].Value}M{matches[1].Value}";
            // }
            // else
            // {
            //    //($"Format warning: BMK {bmk} does not match expected pattern.");
            // }
            
            string ActualBmk = "";


            //Module5.Sqs_Module5_Homing 改成 Module5.Sqs_Homing
            if (bmk.ToUpper().Contains("SQS") || bmk.ToUpper().Contains("SQC"))
            {
                int pointIdx = bmk.IndexOf(".");
                string first = bmk.Substring(0, pointIdx) ;
                string second = bmk.Substring(pointIdx + 1);
                string actSecond = second.Replace(first+ "_", "");
                if (pointIdx > 0)
                {
                    ActualBmk = first + "." + actSecond;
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
            string returnVar = GenerateConditionVariable(branchId);
            if ((bmk == "PrepareStart")||(bmk == "PrepareEnd")) { return $"{returnVar} := OK;";}
            else if (bmk.ToUpper().Contains("SQS") || bmk.ToUpper().Contains("SQC")) { return $"{returnVar} := CheckSubChainDone({ActualBmk});";}
            else if (bmk.ToUpper().Contains("T#") ) { return $"{returnVar} := OpconCheckTimeout(_delay);";}
            else if (bmk.ToUpper().Contains("BINIO.") ) { return $"{returnVar} := OK;";}
            else if (bmk.ToUpper().Contains("BOOL.") ) { return $"{returnVar} := OK;";}
            else if (bmk.ToUpper().Contains("RESERVE") ) { return $"{returnVar} := OK;";}
            else if (bmk.ToUpper().Contains("VARIABLE") ) { return $"{returnVar} := OK;";}
            else {return $"{returnVar} := CheckUnitDone({ActualBmk}.Unit, RepeatOnError := FALSE);";}
            
        }

        private string GenerateConditionVariable(int index)
        {
            if (index <= 0) return "_retVal";
            return $"_retVal{index + 1}";
        }

        private string GenerateParallelConditionExpression(int count)
        {
            // Dynamically generate AND expression, replacing the hardcoded switch
            // e.g. 2 -> _retVal = OK AND _retVal2 = OK
            if (count <= 0) return "_retVal = OK";

            var conditions = new List<string>();
            conditions.Add("_retVal = OK");
            for (int i = 2; i <= count + 1; i++)
            {
                conditions.Add($"_retVal{i} = OK");
            }
            return string.Join(" AND ", conditions);
        }
        private string GenerateConditionExpression(int count)
        {

            if (count <= 0) return "_retVal = OK";
            else return ($"_retVal{count+1} = OK");
        }

        private string GenerateJumpVariable(int index)
        {
            if (index <= 0) return "OK"; // Or JUMP1? Based on original code index 0 -> OK
            return $"JUMP{index}";
        }

        // --- Logic Helpers ---

        private string GetNextLocalId() => $"{_localIdCounter++}";
        private string GetNextBranchId() => $"{_branchId++}";
        private int GetStepNo() => ++_stepNoCounter;

        // Replaces the huge if-else
        private int GetStepNoIncrease(int current)
        {
            // Logic: round up to the nearest multiple of 5, with a minimum of 10
            if (current <= 5) return 10;
            int remainder = current % 5;
            if (remainder == 0) return current;
            return current + (5 - remainder);
        }

        private void Connect(SfcElementBaseCommon source, SfcElementBaseCommon target)
        {
            if (source == null || target == null) return;

            var connectionRef = new Connection { RefLocalId = source.LocalId };
            var transitionConnection = new Connection { RefLocalId = source.LocalId, FormalParameter = "sfc" };

            if (target is SfcStep step) step.ConnectionPointIn.Connections.Add(connectionRef);
            else if (target is SfcTransition trans) trans.ConnectionPointIn.Connections.Add(transitionConnection);
            else if (target is JumpStep jump) jump.ConnectionPointIn.Connections.Add(connectionRef);
            else if (target is SimultaneousDivergence div) div.ConnectionPointIns.Connections.Add(connectionRef);
            else if (target is SimultaneousConvergence conv) conv.ConnectionPointIns.Add(new ConnectionPoint { Connections = { transitionConnection } }); // Note: sfc param might be needed here?
            else if (target is SelectionDivergence sd) sd.ConnectionPointIns.Connections.Add(connectionRef);
            else if (target is SelectionConvergence sc) sc.ConnectionPointIns.Add(new ConnectionPoint { Connections = { transitionConnection } });

            _targetOfConnectionIds.Add(source.LocalId);
        }

        public RelationsSummaryRow FindRowByUniqueId(string uniqueIdToFind, List<RelationsSummaryRow> allRows)
        {
            if (string.IsNullOrEmpty(uniqueIdToFind) || allRows == null) return null;
            return allRows.FirstOrDefault(row => row.UniqueId == uniqueIdToFind);
        }

        // --- Static Helpers ---

        public static string GenerateGuid() => Guid.NewGuid().ToString();

        public static string GetFullStepNumber(int number)
        {
            if (number <= 0) return "N010";
            return $"N{number * 10:D3}";
        }

        // Helper to create standard SFC Attribute Data
        public static DataElement CreateSfcAttributesData(string elementName, string description, string actionName = null, bool isInitialStep = false, bool isTransition = false)
        {
            var data = new DataElement
            {
                Name = PlcopenXmlNamespaces.SfcElement,
                HandleUnknown = "implementation",
                attributes = new attributes()
            };

            var items = data.attributes.AttributeItems;
            items.Add(new AttributeItem { Guid = PlcopenXmlGuids.ElementNameExpression, Value = elementName });
            items.Add(new AttributeItem { Guid = PlcopenXmlGuids.EnableLimit, Value = "FALSE" });

            // Only add Counter/Flags if not a transition (simplified based on original code pattern)
            if (!isTransition)
            {
                items.Add(new AttributeItem { Guid = PlcopenXmlGuids.Counter, Value = "0" });
                items.Add(new AttributeItem { Guid = PlcopenXmlGuids.Flags, Value = "FALSE" });
            }

            if (!string.IsNullOrEmpty(description))
            {
                items.Add(new AttributeItem { Guid = PlcopenXmlGuids.Description, Value = description });
            }

            if (isInitialStep || !string.IsNullOrEmpty(actionName))
            {
                items.Add(new AttributeItem { Guid = PlcopenXmlGuids.SetResetAction, Value = isInitialStep ? "TRUE" : "FALSE" });
                if (!string.IsNullOrEmpty(actionName))
                    items.Add(new AttributeItem { Guid = PlcopenXmlGuids.ActionName, Value = actionName });
            }

            if (isTransition)
            {
                items.Add(new AttributeItem { Guid = PlcopenXmlGuids.LastExecutedTransitionIndex, Value = "0" });
            }

            return data;
        }

        public static DataElement CreateSfcJumpStepData(string elementName)
        {
            var data = new DataElement
            {
                Name = PlcopenXmlNamespaces.SfcElement,
                HandleUnknown = "implementation",
                attributes = new attributes()
            };
            data.attributes.AttributeItems.Add(new AttributeItem { Guid = PlcopenXmlGuids.ElementNameExpression, Value = elementName });
            data.attributes.AttributeItems.Add(new AttributeItem { Guid = PlcopenXmlGuids.EnableLimit, Value = "FALSE" });
            return data;
        }

        public static DataElement CreateSfcDivergenceData(string elementName)
        {
            var data = new DataElement
            {
                Name = PlcopenXmlNamespaces.SfcElement,
                HandleUnknown = "implementation",
                attributes = new attributes()
            };
            data.attributes.AttributeItems.Add(new AttributeItem { Guid = PlcopenXmlGuids.ElementNameExpression, Value = elementName });
            data.attributes.AttributeItems.Add(new AttributeItem { Guid = PlcopenXmlGuids.EnableLimit, Value = "FALSE" });
            data.attributes.AttributeItems.Add(new AttributeItem { Guid = PlcopenXmlGuids.simultaneDivergBranch, Value = "TRUE" });
            return data;
        }
    }
}