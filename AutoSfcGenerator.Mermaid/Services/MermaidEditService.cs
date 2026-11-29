using AutoSfcGenerator.Mermaid.Contracts.Services;
using AutoSfcGenerator.Core.Models;
using AutoSfcGenerator.Mermaid.Services.Helpers;

namespace AutoSfcGenerator.Mermaid.Services
{
    public class MermaidEditService : IMermaidEditService
    {
        // Internally holds an instance of the Helper class
        private SynchronizedGraphManager _graphManager;

        public bool IsInitialized => _graphManager != null;

        public void Initialize(List<RelationsSummaryRow> initialTable,ref bool isInitialSetup , Action<string> logCallback = null)
        {
            // A new Manager instance is created each time during initialization to ensure the state is reset.
            _graphManager = new SynchronizedGraphManager(initialTable,ref isInitialSetup, logCallback);
        }

        public string GenerateMermaidText()
        {
            EnsureInitialized();
            return _graphManager.GenerateMermaidText();
        }

        public bool InsertNode(string newNodeId, string previousNodeId, string nextNodeId,string BMK, bool replaceEdge = false)
        {
            EnsureInitialized();
            return _graphManager.InsertNode(newNodeId, previousNodeId, nextNodeId, BMK, replaceEdge);
        }

        public bool RemoveNode(string nodeId, string previousNodeId, string nextNodeId)
        {
            EnsureInitialized();
            return _graphManager.RemoveNode(nodeId,previousNodeId,nextNodeId);
        }

        public bool AddJump(string startNodeId, string endNodeId)
        {
            EnsureInitialized();
            return _graphManager.AddJump(startNodeId, endNodeId);
        }

        public bool RemoveJump(string startNodeId, string endNodeId)
        {
            EnsureInitialized();
            return _graphManager.RemoveJump(startNodeId, endNodeId);
        }

        public bool ToggleSplitNodeType(string nodeId)
        {
            EnsureInitialized();
            return _graphManager.ToggleSplitNodeType(nodeId);
        }

        public List<RelationsSummaryRow> GetCurrentTable()
        {
            EnsureInitialized();
            return _graphManager.Table;
        }

        private void EnsureInitialized()
        {
            if (_graphManager == null)
            {
                throw new InvalidOperationException("MermaidEditService has not been initialized. Please call Initialize() with data first.");
            }
        }
    }
}