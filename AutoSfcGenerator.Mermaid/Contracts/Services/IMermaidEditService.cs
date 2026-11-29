using AutoSfcGenerator.Core.Models;
using System;
using System.Collections.Generic;

namespace AutoSfcGenerator.Mermaid.Contracts.Services
{
    public interface IMermaidEditService
    {
        /// <summary>
        ///check if the service has intialized data
        /// </summary>
        bool IsInitialized { get; }

        /// <summary>
        /// use data table initialization service
        /// </summary>
        /// <param name="initialTable">initialize data table</param>
        /// <param name="logCallback">log callback function for returning logs</param>
        /// <param name="isInitialSetup">whether it is the first setup (whether to apply initialization rules such as hiding the first node)</param>
        void Initialize(List<RelationsSummaryRow> initialTable,ref bool isInitialSetup , Action<string> logCallback = null);

        /// <summary>
        /// Generate  Mermaid text
        /// </summary>
        string GenerateMermaidText();

        /// <summary>
        /// insert node
        /// </summary>
        bool InsertNode(string newNodeId, string previousNodeId, string nextNodeId,string BMK, bool replaceEdge = false);

        /// <summary>
        /// delete node
        /// </summary>
        bool RemoveNode(string nodeId, string previousNodeId, string nextNodeId);

        /// <summary>
        /// add alternative
        /// </summary>
        bool AddJump(string startNodeId, string endNodeId);

        /// <summary>
        /// remove jump
        /// </summary>
        bool RemoveJump(string startNodeId, string endNodeId);

        /// <summary>
        /// Toggle branch type (parallel/jump)
        /// </summary>
        bool ToggleSplitNodeType(string nodeId);

        /// <summary>
        /// get current data table
        /// </summary>
        List<RelationsSummaryRow> GetCurrentTable();
    }
}