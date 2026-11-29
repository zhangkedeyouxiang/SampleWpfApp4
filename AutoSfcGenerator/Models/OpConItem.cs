using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using AutoSfcGenerator.Core.Models;

namespace AutoSfcGenerator.Models
{
    public enum ItemType
    {
        Unit,
        Chain
    }

    // Must use partial to work with the source generator
    public partial class OpConItem : ObservableObject
    {
        private bool _isExpanded;
        private bool _isSelected;

        [JsonIgnore]
        public bool IsExpanded
        {
            get => _isExpanded;
            set => SetProperty(ref _isExpanded, value);
        }

        [JsonIgnore]
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        //[NotifyPropertyChangedFor(nameof(Icon))] 
        private ItemType _type;


        [ObservableProperty]
        private  string _mermainCode = @"graph TD
    %% Node Declarations
    PrepareStart_1[PrepareStart]
    SqS_Module1_Cg_1[SqS_Module1_Cg]
    PrepareEnd_1[PrepareEnd]

    %% Edge Declarations
    PrepareStart_1 --> SqS_Module1_Cg_1
    SqS_Module1_Cg_1 --> PrepareEnd_1

";

        [ObservableProperty]
        private ObservableCollection<RelationsSummaryRow> _relationData = new()
        {
            new RelationsSummaryRow { Number = 1, ObjectNameActionIoName = "PrepareStart", Type = "5", RelationName = "PrepareStart", Instance =1,InputIndex ="0",Relations =1,StartTime =0,EndTime =10,RelType ="5",BMK ="PrepareStart",Comments ="Prepare Start",SourceId ="",OutputIndex="-1"},
            new RelationsSummaryRow { Number = 2, ObjectNameActionIoName = "SqS_Module1_Cg", Type = "5", RelationName = "PrepareStart", Instance =1,InputIndex ="0",Relations =1,StartTime =10,EndTime =20,RelType ="5",BMK ="SqS_Module1_Cg",Comments ="Call sequence",SourceId ="",OutputIndex="-1" },
            new RelationsSummaryRow { Number = 3, ObjectNameActionIoName = "PrepareEnd", Type = "5", RelationName = "SqS_Module1_Cg", Instance =1,InputIndex ="0",Relations =1,StartTime =20,EndTime =30,RelType ="5",BMK ="PrepareEnd",Comments ="Prepare End",SourceId ="",OutputIndex="-1" }
        };

        // Read-only property: The icon is determined by the type
        public string Icon => Type == ItemType.Unit ? "📁" : "🔗";

        // Collection of child nodes
        public ObservableCollection<OpConItem> Children { get; set; } = new();
    }
}