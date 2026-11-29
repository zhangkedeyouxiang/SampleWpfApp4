using System.IO;
using System.Text.Json;
using AutoSfcGenerator.Models;
using AutoSfcGenerator.Core.Models;

namespace AutoSfcGenerator.Services;

public class PeripheralCatalogService : IPeripheralCatalogService
{
    public PeripheralCatalogResult Load(string filePath)
    {
        try
        {
            var items = JsonSerializer.Deserialize<List<PeripheralDefinition>>(File.ReadAllText(filePath))
                ?? throw new InvalidDataException("Peripheral catalog must be an array.");
            if (items.Any(peripheral => peripheral == null || string.IsNullOrWhiteSpace(peripheral.Name) ||
                peripheral.Vendors == null || peripheral.Vendors.Any(vendor => vendor == null ||
                string.IsNullOrWhiteSpace(vendor.Name) || vendor.Types == null ||
                vendor.Types.Any(type => type == null || string.IsNullOrWhiteSpace(type.Name)))))
            {
                throw new InvalidDataException("Peripheral catalog contains invalid names or lists.");
            }
            return new PeripheralCatalogResult(items);
        }
        catch (Exception exception)
        {
            return new PeripheralCatalogResult(Array.Empty<PeripheralDefinition>(), exception.Message);
        }
    }
}