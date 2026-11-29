using AutoSfcGenerator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AutoSfcGenerator.Services
{
    public class OesXmlParserService
    {
        public IReadOnlyList<PlcNodeModel> ParsePlcNodes(string xmlContent)
        {
            return ParsePlcNodes(XDocument.Parse(xmlContent));
        }

        public IReadOnlyList<PlcNodeModel> ParsePlcNodes(XDocument document)
        {
            var root = document.Root;
            var xmlNamespace = root?.Name.Namespace ?? XNamespace.None;
            var units = root?.Name.LocalName == "Units" ? root : root?.Element(xmlNamespace + "Units");
            if (units == null) throw new FormatException("OES XML must contain a root Units element.");

            var nodes = new List<PlcNodeModel>();
            ParsePlcUnits(units, nodes, xmlNamespace);
            for (var index = 0; index < nodes.Count; index++)
                nodes[index].Id = (index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
            return nodes;
        }

        private void ParsePlcUnits(XElement units, List<PlcNodeModel> nodes, XNamespace xmlNamespace)
        {
            foreach (var unit in units.Elements(xmlNamespace + "Unit"))
            {
                var unitName = unit.Attribute("name")?.Value ?? string.Empty;
                var nestedUnits = unit.Element(xmlNamespace + "Units");
                var hasChildUnits = nestedUnits?.Elements(xmlNamespace + "Unit").Any() == true;
                var entries = unit.Element(xmlNamespace + "ChainAnalysis")?.Descendants()
                    .Where(element => element.Attribute("chainName") != null ||
                        element.Name.LocalName == "CommandChain").ToArray() ?? Array.Empty<XElement>();
                var chains = entries.Where(element => !string.IsNullOrWhiteSpace(element.Attribute("chainName")?.Value)).ToArray();
                var commands = entries.Where(element => element.Name.LocalName == "CommandChain" &&
                    string.IsNullOrWhiteSpace(element.Attribute("chainName")?.Value)).ToArray();

                if (hasChildUnits && chains.Length > 0)
                    nodes.Add(new PlcNodeModel
                    {
                        NodeType = PlcNodeType.CallUnit,
                        Name = unitName ,
                        BMK = unitName ,
                        CommandIdx = null,
                        Comment = "Call " + unitName + " Unit"
                    });

                foreach (var chain in chains)
                {
                    var chainName = chain.Attribute("chainName")!.Value;
                    if (chainName.StartsWith("SqC", StringComparison.OrdinalIgnoreCase)) continue;
                    if (chainName.StartsWith("SqM", StringComparison.OrdinalIgnoreCase)) continue;

                    nodes.Add(new PlcNodeModel
                    {
                        NodeType = PlcNodeType.CallSequence,
                        Name = chainName.StartsWith("SqS", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(unitName)
                            ? $"{unitName}.{chainName}" : chainName,
                        CommandIdx = null,
                        Comment = chain.Attribute("name")?.Value ?? string.Empty
                    });
                }

                if (!hasChildUnits)
                {
                    foreach (var command in commands)
                        nodes.Add(new PlcNodeModel
                        {
                            NodeType = PlcNodeType.Action,
                            BMK = unitName,
                            CommandIdx = int.TryParse(command.Attribute("id")?.Value, out var commandIndex) ? commandIndex : null,
                            Comment = command.Attribute("name")?.Value ?? string.Empty
                        });

                    if (chains.Length == 0 && commands.Length == 0)
                        nodes.Add(new PlcNodeModel { NodeType = PlcNodeType.Action, BMK = unitName, CommandIdx = null });
                }

                if (nestedUnits != null) ParsePlcUnits(nestedUnits, nodes, xmlNamespace);
            }
        }

        /// <summary>
        /// Parses an XML string and returns a tree structure.
        /// </summary>
        public IEnumerable<OpConItem> ParseConfig(string xmlContent)
        {
            var doc = XDocument.Parse(xmlContent);
            
            // Get all Units containers under the root directory
            var rootUnits = doc.Descendants("Units").FirstOrDefault();
            
            if (rootUnits == null) return new List<OpConItem>();

            // Start recursively parsing the first-level Units under the root Units
            return ParseUnitsRecursive(rootUnits);
        }

        /// <summary>
        /// Recursively parses Unit nodes.
        /// </summary>
        private List<OpConItem> ParseUnitsRecursive(XElement unitsElement)
        {
            var items = new List<OpConItem>();

            // Find direct Unit child nodes under the current node
            var unitElements = unitsElement.Elements("Unit");

            foreach (var unitXml in unitElements)
            {
                var unitName = unitXml.Attribute("name")?.Value ?? "Unknown Unit";
                
                var unitItem = new OpConItem
                {
                    Name = unitName,
                    Type = ItemType.Unit
                };

                // 1. Parse ChainAnalysis under the current Unit (as a leaf node or child node)
                var chains = ParseChains(unitXml);
                foreach (var chain in chains)
                {
                    unitItem.Children.Add(chain);
                }

                // 2. Recursively find nested <Units> nodes inside the current Unit
                var nestedUnitsContainer = unitXml.Element("Units");
                if (nestedUnitsContainer != null)
                {
                    var nestedItems = ParseUnitsRecursive(nestedUnitsContainer);
                    foreach (var nested in nestedItems)
                    {
                        unitItem.Children.Add(nested);
                    }
                }

                items.Add(unitItem);
            }

            return items;
        }

        /// <summary>
        /// Parses chainName in ChainAnalysis.
        /// </summary>
        private List<OpConItem> ParseChains(XElement unitXml)
        {
            var chainItems = new List<OpConItem>();
            var chainAnalysis = unitXml.Element("ChainAnalysis");

            if (chainAnalysis != null)
            {
                // Find all descendant nodes with the chainName attribute (ModeChain, CommandChain, SubChain, etc.)
                // Ignore hierarchy, as long as it is under ChainAnalysis and has the chainName attribute
                var chainElements = chainAnalysis.Descendants()
                                                 .Where(x => x.Attribute("chainName") != null);

                foreach (var chain in chainElements)
                {
                    chainItems.Add(new OpConItem
                    {
                        Name = chain.Attribute("chainName")?.Value,
                        Type = ItemType.Chain
                    });
                }
            }
            return chainItems;
        }
    }
}
