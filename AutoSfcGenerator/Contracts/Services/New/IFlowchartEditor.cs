using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoSfcGenerator.Models;

namespace AutoSfcGenerator.Contracts.Services
{
 public interface IFlowchartEditor
 {
    Task InitializeAsync(CancellationToken cancellationToken = default);

    Task SetDiagramAsync(
        string mermaidCode,
        CancellationToken cancellationToken = default);

    Task ExecuteAsync(
        DiagramCommand command,
        CancellationToken cancellationToken = default);

    Task<DiagramValidationResult> ValidateAsync(
        string mermaidCode,
        CancellationToken cancellationToken = default);

    event EventHandler<DiagramMessageEventArgs>? MessageReceived;
 }
}
