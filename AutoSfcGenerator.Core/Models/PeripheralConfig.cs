using System;
using System.Collections.Generic;
using System.Text;

namespace AutoSfcGenerator.Core.Models
{
    // Final configuration result class
    public class PeripheralConfig
    {
        public string Peripheral { get; set; }
        public string Bmk { get; set; }
        public string Vendor { get; set; }
        public string Type { get; set; }
    }
    public class PeripheralDefinition
    {
        public string Name { get; set; } = string.Empty;
        public List<PeripheralVendorDefinition> Vendors { get; set; } = new();
    }

    public class PeripheralVendorDefinition
    {
        public string Name { get; set; } = string.Empty;
        public List<PeripheralTypeDefinition> Types { get; set; } = new();
    }

    public class PeripheralTypeDefinition
    {
        public string Name { get; set; } = string.Empty;
    }
}
