using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoSfcGenerator.Models;

namespace AutoSfcGenerator.Contracts.Services
{
 public interface IPlcNodeCsvService
 {
    Task<OperationResult<IReadOnlyList<PlcNodeModel>>> ImportAsync(
        string filePath,
        CancellationToken cancellationToken = default);

    Task<OperationResult> ExportAsync(
        string filePath,
        IReadOnlyCollection<PlcNodeModel> nodes,
        CancellationToken cancellationToken = default);
 }
}
