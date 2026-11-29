using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace AutoSfcGenerator.Core.Models
{
    public class RelationsSummaryRow
    {
        public int Number { get; set; }
        public string ObjectNameActionIoName { get; set; }
        public string Type { get; set; }
        public int Instance { get; set; }
        public int Relations { get; set; }
        public string InputIndex { get; set; }
        public string RelationName { get; set; }
        public double StartTime { get; set; }
        public double EndTime { get; set; }
        public string StepName { get; set; }
        public string RelType { get; set; }
        public string OutputIndex { get; set; }
        //todo
        
        public string UniqueId{ get; set; }
        // private string _uniqueId;
        // public string UniqueId
        // {
        //     get => !string.IsNullOrEmpty(_uniqueId)
        //         ? _uniqueId
        //         : $"{(ObjectNameActionIoName ?? "null_obj").Replace(".", "_").Replace("-", "_")}_{Instance}";
        //     set => _uniqueId = value;
        // }

        //public string TargetNodeId { get; set; } = string.Empty;

        ///// <summary>
        ///// 规则：目标节点标识 + '_' + Instance (例如 G_1)
        ///// </summary>
        //public string UniqueId
        //{
        //    get
        //    {
        //        string baseId = !string.IsNullOrEmpty(TargetNodeId) ? TargetNodeId : ObjectNameActionIoName;
        //        if (string.IsNullOrEmpty(baseId)) baseId = "null_obj";
        //        return $"{baseId}_{Instance}";
        //    }
        //}
        public string Comments { get; set; }
        public string BMK { get; set; }
        public string SourceId { get; set; }

        public bool IsJump { get; set; } = false;
     
    }
    public class RelationsSummaryRowResult
    {
        public ObservableCollection<RelationsSummaryRow> Rows { get; set; } = new ObservableCollection<RelationsSummaryRow>();
    }
}
