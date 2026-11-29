using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoSfcGenerator.Models;

namespace AutoSfcGenerator.Contracts.Services
{
 internal interface IPeripheralCatalogService
 {
    Task<OperationResult<PeripheralCatalog>> LoadAsync(
        string filePath,
        CancellationToken cancellationToken = default);
 }
}
