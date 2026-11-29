using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AutoSfcGenerator.Contracts.Services;

namespace AutoSfcGenerator.ViewModels;
public class MermaidGraphViewModel : ObservableObject 
{

    private string _mermaidCode = @"graph TD
    %% Node Declarations
    PrepareStart_1[PrepareStart]
    SqS_Module1_Cg_1[SqS_Module1_Cg]
    PrepareEnd_1[PrepareEnd]

    %% Edge Declarations
    PrepareStart_1 --> SqS_Module1_Cg_1
    SqS_Module1_Cg_1 --> PrepareEnd_1

";

    public string MermaidCode
    {
        get => _mermaidCode;
        set => SetProperty(ref _mermaidCode, value);
    }

    private string _mermaidHtmlSource;
    public string MermaidHtmlSource
    {
        get => _mermaidHtmlSource;
        private set => SetProperty(ref _mermaidHtmlSource, value);
    }
    public ISharedDataService SharedService { get; }
    public IAsyncRelayCommand GenerateCommand { get; }
    public IAsyncRelayCommand GenerateCommandId { get; }
    public IRelayCommand GetMermaidCommand { get; }

}