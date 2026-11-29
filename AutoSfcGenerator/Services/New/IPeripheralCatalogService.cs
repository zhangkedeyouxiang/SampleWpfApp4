using AutoSfcGenerator.Core.Models;

namespace AutoSfcGenerator.Services;

public interface IPeripheralCatalogService
{
    PeripheralCatalogResult Load(string filePath);
}

public record PeripheralCatalogResult(IReadOnlyList<PeripheralDefinition> Items, string? Error = null)
{
    public bool Success => Error == null;
}