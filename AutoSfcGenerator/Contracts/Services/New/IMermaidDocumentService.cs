using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoSfcGenerator.Models;

namespace AutoSfcGenerator.Contracts.Services
{
 internal interface IMermaidDocumentService
 {
    Task<OperationResult<string>> ReadAsync(
        string filePath,
        CancellationToken cancellationToken = default);

    Task<OperationResult> WriteAsync(
        string filePath,
        string content,
        CancellationToken cancellationToken = default);
 }
}
