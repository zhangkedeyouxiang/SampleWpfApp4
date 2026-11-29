using System;
using System.Collections.Generic;
using AutoSfcGenerator.Core.Models;

namespace AutoSfcGenerator.Models;

public class PeripheralCatalog
{
    public IReadOnlyList<PeripheralDefinition> Items { get; init; } = Array.Empty<PeripheralDefinition>();
}

// 补充 JSON 反序列化所需的基础层级结构
//public class PeripheralDefinition
//{
//    public string Name { get; init; } = string.Empty;
//    public IReadOnlyList<PeripheralVendor> Vendors { get; init; } = Array.Empty<PeripheralVendor>();
//}

public class PeripheralVendor
{
    public string Name { get; init; } = string.Empty;
    public IReadOnlyList<PeripheralType> Types { get; init; } = Array.Empty<PeripheralType>();
}

public class PeripheralType
{
    public string Name { get; init; } = string.Empty;
}