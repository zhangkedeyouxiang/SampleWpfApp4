using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSfcGenerator.Models
{
    // The lowest-level "Type" node
    public class TypeNode
    {
        public string Name { get; set; }
    }

    // "Vendor" node, contains a set of Types
    public class VendorNode
    {
        public string Name { get; set; }
        public List<TypeNode> Types { get; set; } = new List<TypeNode>();
    }

    // The top-level "Peripheral" node, contains a set of Bmks
    public class PeripheralNode
    {
        public string Name { get; set; }
        public List<VendorNode> Vendors { get; set; } = new List<VendorNode>();
    }


}
