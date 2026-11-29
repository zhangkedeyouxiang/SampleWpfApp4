using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoSfcGenerator.Core.Models;
using AutoSfcGenerator.Generator.Models;
using System.Xml;
using System.Xml.Serialization;

namespace AutoSfcGenerator.Generator.Models
{


    /// <summary>
    /// New: Used to define the type of the current process branch.
    /// </summary>
    public enum BranchContext
    {
     /// <summary>
     /// Not in any branch (main process).
     /// </summary>
     None,
     /// <summary>
     /// Inside a parallel branch.
     /// </summary>
     Parallel,
     /// <summary>
     /// Inside a selection branch.
     /// </summary>
     Selection
    }
    // Class for <attributes /> content in AddData
    public class attributes
    {
        [XmlElement(ElementName = "attribute")]
        public List<AttributeItem> AttributeItems { get; set; } = new List<AttributeItem>();
    }

    public class AttributeItem
    {
        [XmlAttribute(AttributeName = "guid")]
        public string Guid { get; set; }

        [XmlText]
        public string Value { get; set; }
    }

    // Class for <addData />
    // Note: This is the nested AddData version from PlcopenSfcBodyGenerator
    public class AddData // Note: Re-declared here as it was also a top-level class. Using nested version.
    {
        [XmlElement(ElementName = "data")]
        public List<DataElement> DataElements { get; set; } = new List<DataElement>();
    }
    // C# 9.0+ record struct provides a more concise definition and automatically implements Equals/GetHashCode
    public readonly record struct DivergenceKey(string RelationName, double StartTime)
    {
        // Keep the comparison logic using tolerance
        public bool Equals(DivergenceKey other) =>
            RelationName == other.RelationName && Math.Abs(StartTime - other.StartTime) < 0.001;

        public override int GetHashCode() => (RelationName, StartTime).GetHashCode();
    }
    public readonly record struct ConvergenceKey(string ObjectNameActionIoName, double StartTime, double EndTime)
    {
        // Keep the comparison logic using tolerance
        public bool Equals(ConvergenceKey other) =>
            ObjectNameActionIoName == other.ObjectNameActionIoName &&
            Math.Abs(StartTime - other.StartTime) < 0.001 &&
            Math.Abs(EndTime - other.EndTime) < 0.001;

        public override int GetHashCode() => (ObjectNameActionIoName, StartTime, EndTime).GetHashCode();
    }
	public static class PlcopenXmlNamespaces
    {
        public const string Default = "http://www.plcopen.org/xml/tc6_0200";
        public const string Xhtml = "http://www.w3.org/1999/xhtml";
        public const string SfcElement = "http://www.3s-software.com/plcopenxml/sfc/element";
        public const string ObjectId = "http://www.3s-software.com/plcopenxml/objectid";
        public const string ProjectInformation = "http://www.3s-software.com/plcopenxml/projectinformation";
        public const string ProjectStructure = "http://www.3s-software.com/plcopenxml/projectstructure";
        public const string PouInheritance = "http://www.3s-software.com/plcopenxml/pouinheritance";
        public const string SfcSettings = "http://www.3s-software.com/plcopenxml/sfcsettings";
        public const string InterfaceAsPlainText = "http://www.3s-software.com/plcopenxml/interfaceasplaintext";
    }

    // Define PLCopen XML attribute GUID constants
    public static class PlcopenXmlGuids
    {
        public const string ElementNameExpression = "38391c6d-6d4a-42f8-8ee7-9f45e5adafa8";
        public const string EnableLimit = "01580b27-6378-448b-8ecb-0e4b795b58d6";
        public const string Counter = "bc882c11-1e91-4dd8-a6b8-2075724ed18b";
        public const string Flags = "62e1754b-7629-4e63-9cec-10ae0c536f1f";
        public const string Description = "7d894980-aeea-405c-a0f6-e2b26429c58f";
        public const string SetResetAction = "6844a48e-46c2-4cc8-a185-a478f3b99cc0";
        public const string ActionName = "700a583f-b4d4-43e4-8c14-629c7cd3bec8";
        public const string LastExecutedTransitionIndex = "8294df19-5962-4dee-a874-1051dabb0e3e";
        public const string simultaneDivergBranch = "23bdaa98-72ec-41f7-817b-9dede5697086";
    }

    // ====================================================================================================
    // START: PLCopen XML structure class definitions
    // These classes are kept as top-level classes, their AddData references will point to AddData

    // Define the namespace for the root element 'project'. SFCBodyGenerator only generates the SFC part, but it is defined here for completeness.
    [XmlRoot(ElementName = "project", Namespace = PlcopenXmlNamespaces.Default)]
    public class Project
    {
        [XmlElement(ElementName = "fileHeader")]
        public FileHeader FileHeader { get; set; } = new FileHeader();

        [XmlElement(ElementName = "contentHeader")]
        public ContentHeader ContentHeader { get; set; } = new ContentHeader();

        [XmlElement(ElementName = "types")]
        public Types Types { get; set; } = new Types();

        [XmlElement(ElementName = "instances")]
        public Instances Instances { get; set; } = new Instances();

        [XmlElement(ElementName = "addData")]
        public AddData AddData { get; set; } = new AddData();
    }

    public class FileHeader
    {
        [XmlAttribute(AttributeName = "companyName")]
        public string CompanyName { get; set; } = "Beckhoff Automation GmbH";
        [XmlAttribute(AttributeName = "productName")]
        public string ProductName { get; set; } = "TwinCAT PLC Control";
        [XmlAttribute(AttributeName = "productVersion")]
        public string ProductVersion { get; set; } = "3.5.13.21";
        [XmlAttribute(AttributeName = "creationDateTime")]
        public string CreationDateTime { get; set; } = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffffff");
    }

    public class ContentHeader
    {
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; } = "PlcProject";
        [XmlAttribute(AttributeName = "modificationDateTime")]
        public string ModificationDateTime { get; set; } = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffffff");

        [XmlElement(ElementName = "coordinateInfo")]
        public CoordinateInfo CoordinateInfo { get; set; } = new CoordinateInfo();

        [XmlElement(ElementName = "addData")]
        public AddData AddData { get; set; } = new AddData();
    }

    public class CoordinateInfo
    {
        [XmlElement(ElementName = "fbd")]
        public Scaling FbdScaling { get; set; } = new Scaling();
        [XmlElement(ElementName = "ld")]
        public Scaling LdScaling { get; set; } = new Scaling();
        [XmlElement(ElementName = "sfc")]
        public Scaling SfcScaling { get; set; } = new Scaling();
    }

    public class Scaling
    {
        [XmlElement(ElementName = "scaling")]
        public ScaleValues ScaleValues { get; set; } = new ScaleValues();
    }

    public class ScaleValues
    {
        [XmlAttribute(AttributeName = "x")]
        public string X { get; set; } = "1";
        [XmlAttribute(AttributeName = "y")]
        public string Y { get; set; } = "1";
    }

    public class Instances
    {
        [XmlElement(ElementName = "configurations")]
        public object Configurations { get; set; } = new object(); // Empty configurations tag
    }

    public class Types
    {
        [XmlElement(ElementName = "dataTypes")]
        public object DataTypes { get; set; } = new object(); // Empty dataTypes tag
        [XmlArray(ElementName = "pous")]
        [XmlArrayItem(ElementName = "pou")]
        public List<Pou> Pous { get; set; } = new List<Pou>();
    }

    [XmlType(TypeName = "pou")]
    public class Pou
    {
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        [XmlAttribute(AttributeName = "pouType")]
        public string PouType { get; set; }

        [XmlElement(ElementName = "interface")]
        public PouInterface Interface { get; set; } = new PouInterface();

        [XmlArray(ElementName = "actions")]
        [XmlArrayItem(ElementName = "action")]
        public List<SfcAction> Actions { get; set; } = new List<SfcAction>();

        [XmlElement(ElementName = "body")]
        public PouBody Body { get; set; } = new PouBody();

        // Additional data for PLCopen, can be filled as needed
        [XmlElement(ElementName = "addData")]
        public AddData AddData { get; set; } = new AddData();
    }

    public class PouInterface
    {
        [XmlElement(ElementName = "localVars")]
        public LocalVars LocalVars { get; set; } = new LocalVars();

        [XmlElement(ElementName = "addData")] // Add addData to PouInterface
        public AddData AddData { get; set; } = new AddData();
    }

    public class LocalVars
    {
        [XmlElement(ElementName = "variable")]
        public List<Variable> Variables { get; set; } = new List<Variable>();
    }

    public class Variable
    {
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "type")]
        public VariableType Type { get; set; } = new VariableType();
    }

    public class VariableType
    {
        [XmlElement(ElementName = "BOOL")]
        public object BoolType { get; set; } = new object(); // Representing <BOOL />
    }

    public class SfcAction
    {
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "body")]
        public SfcActionBody Body { get; set; } = new SfcActionBody();

        [XmlElement(ElementName = "addData")]
        public AddData AddData { get; set; } = new AddData(); // For ObjectId
    }

    public class SfcActionBody
    {
        [XmlElement(ElementName = "ST")]
        public StBody StBody { get; set; } = new StBody();
    }

    public class StBody
    {
        [XmlElement(ElementName = "xhtml", Namespace = PlcopenXmlNamespaces.Xhtml)]
        public XmlCDataSection XhtmlContent { get; set; } // Use CDATA to wrap ST code
    }

    // Class for <ProjectInformation />
    public class ProjectInformation
    {
        // This tag is usually empty. No properties needed unless it can have attributes/elements.
    }

    // Base class for items that can appear in the project structure
    public abstract class ProjectStructureItem { }

    // Class for <Folder> which can contain other folders or objects
    public class Folder : ProjectStructureItem
    {
        [XmlAttribute(AttributeName = "Name")]
        public string Name { get; set; }

        [XmlElement("Folder", typeof(Folder))]
        [XmlElement("Object", typeof(ProjectStructureObject))]
        public List<ProjectStructureItem> Items { get; set; } = new List<ProjectStructureItem>();
    }

    // Class for <ProjectStructure>
    public class ProjectStructure
    {
        [XmlElement("Folder", typeof(Folder))]
        [XmlElement("Object", typeof(ProjectStructureObject))]
        public List<ProjectStructureItem> Items { get; set; } = new List<ProjectStructureItem>();
    }

    // Class for <Object> within <ProjectStructure> (and nested Objects)
    public class ProjectStructureObject : ProjectStructureItem
    {
        [XmlAttribute(AttributeName = "Name")]
        public string Name { get; set; }
        [XmlAttribute(AttributeName = "ObjectId")]
        public string ObjectId { get; set; }

        [XmlElement(ElementName = "Object")] // For nested Objects
        public List<ProjectStructureObject> Objects { get; set; } = new List<ProjectStructureObject>();
    }

    public class Inheritance
    {
        [XmlElement(ElementName = "Extends")]
        public string Extends { get; set; }
    }

    public class SFCSettings
    {
        [XmlElement(ElementName = "LibTitle")]
        public string LibTitle { get; set; } = "IecSfc";
        [XmlElement(ElementName = "LibCompany")]
        public string LibCompany { get; set; } = "System";
        [XmlElement(ElementName = "LibVersion")]
        public string LibVersion { get; set; } = "3.4.2.0";
        [XmlElement(ElementName = "LibNamespace")]
        public string LibNamespace { get; set; } = "";
        [XmlElement(ElementName = "CalcActiveTransOnly")]
        public bool CalcActiveTransOnly { get; set; } = true;
        [XmlElement(ElementName = "UseDefaults")]
        public bool UseDefaults { get; set; } = false;
        [XmlElement(ElementName = "Flags")]
        public Flags Flags { get; set; } = new Flags();
    }

    public class Flags
    {
        [XmlElement(ElementName = "EnableLimit")]
        public FlagProperty EnableLimit { get; set; } = new FlagProperty { Declare = false, Use = false };
        [XmlElement(ElementName = "Init")]
        public FlagProperty Init { get; set; } = new FlagProperty { Declare = false, Use = true };
        [XmlElement(ElementName = "Reset")]
        public FlagProperty Reset { get; set; } = new FlagProperty { Declare = false, Use = false };
        [XmlElement(ElementName = "QuitError")]
        public FlagProperty QuitError { get; set; } = new FlagProperty { Declare = false, Use = false };
        [XmlElement(ElementName = "Pause")]
        public FlagProperty Pause { get; set; } = new FlagProperty { Declare = false, Use = true };
        [XmlElement(ElementName = "Error")]
        public FlagProperty Error { get; set; } = new FlagProperty { Declare = false, Use = false };
        [XmlElement(ElementName = "Trans")]
        public FlagProperty Trans { get; set; } = new FlagProperty { Declare = false, Use = false };
        [XmlElement(ElementName = "ErrorStep")]
        public FlagProperty ErrorStep { get; set; } = new FlagProperty { Declare = false, Use = false };
        [XmlElement(ElementName = "ErrorPOU")]
        public FlagProperty ErrorPOU { get; set; } = new FlagProperty { Declare = false, Use = false };
        [XmlElement(ElementName = "CurrentStep")]
        public FlagProperty CurrentStep { get; set; } = new FlagProperty { Declare = false, Use = true };
        [XmlElement(ElementName = "Tip")]
        public FlagProperty Tip { get; set; } = new FlagProperty { Declare = false, Use = false };
        [XmlElement(ElementName = "TipMode")]
        public FlagProperty TipMode { get; set; } = new FlagProperty { Declare = false, Use = false };
        [XmlElement(ElementName = "MaxFlags")]
        public FlagProperty MaxFlags { get; set; } = new FlagProperty { Declare = true, Use = false };
        [XmlElement(ElementName = "SFCErrorAnalyzation")]
        public FlagProperty SfcErrorAnalyzation { get; set; } = new FlagProperty { Declare = false, Use = false };
        [XmlElement(ElementName = "SFCErrorAnalyzationTable")]
        public FlagProperty SfcErrorAnalyzationTable { get; set; } = new FlagProperty { Declare = false, Use = false };
    }

    public class FlagProperty
    {
        [XmlAttribute(AttributeName = "Declare")]
        public bool Declare { get; set; }
        [XmlAttribute(AttributeName = "Use")]
        public bool Use { get; set; }
    }

    public class InterfaceAsPlainText
    {
        [XmlElement(ElementName = "xhtml", Namespace = PlcopenXmlNamespaces.Xhtml)]
        public XmlCDataSection XhtmlContent { get; set; }
    }

    public class PouBody
    {
        [XmlElement(ElementName = "SFC")]
        public SFC SFC { get; set; } = new SFC();
        //public XDocument SFC { get; set; } = new XDocument();
    }

    // Common base abstract class for all SFC elements
    public abstract class SfcElementBaseCommon
    {
        [XmlAttribute(AttributeName = "localId")]
        public string LocalId { get; set; }

        // Specify the position element as the first child element (Order = 1)
        [XmlElement(ElementName = "position", Order = 1)]
        public Position Position { get; set; } = new Position();
    }
    // Base abstract class for all SFC elements
    public abstract class SfcElementBase : SfcElementBaseCommon
    {
        // This class now only contains properties inherited from SfcElementBaseCommon (LocalId, Position),
        // and no longer directly contains the AddData property.
    }
    // New base abstract class for SFC elements, does not contain AddData
    // Base abstract class for SFC elements, does not contain AddData, but inherits from the common base
    public abstract class SfcElementBaseWithoutAddData : SfcElementBaseCommon // Change base class
    {
        // The LocalId and Position here are now inherited from SfcElementBaseCommon
    }
    public class Position
    {
        [XmlAttribute(AttributeName = "x")]
        public string X { get; set; } = "0"; // default coordinates
        [XmlAttribute(AttributeName = "y")]
        public string Y { get; set; } = "0"; // default coordinates
    }

    public class Connection
    {
        [XmlAttribute(AttributeName = "refLocalId")]
        public string RefLocalId { get; set; }

        [XmlAttribute(AttributeName = "formalParameter")]
        public string FormalParameter { get; set; } // For SFC connections like "sfc" or "in". Nullable in my implementation.
    }


    public abstract class SfcElementInVabiable // Might be a base class for InVariable, but the name has a typo
    {
        [XmlAttribute(AttributeName = "localId")]
        public string LocalId { get; set; }

        [XmlElement(ElementName = "position")]
        public Position Position { get; set; } = new Position();
    }
    public class SfcTransition : SfcElementBase
    {
        // connectionPointIn is after position and before condition (Order = 2)
        [XmlElement(ElementName = "connectionPointIn", Order = 2)]
        public ConnectionPoint ConnectionPointIn { get; set; } = new ConnectionPoint();

        // condition is after connectionPointIn, so Order=3 here
        [XmlElement(ElementName = "condition", Order = 3)]
        public Condition Condition { get; set; } = new Condition();

        // AddData is after all connection points/conditions, so Order=4 here
        [XmlElement(ElementName = "addData", Order = 4)]
        public AddData AddData { get; set; } = new AddData(); // Re-add AddData
    }
    public class InVariableOutputConnectionPoint
    {
        // This class is empty to ensure that <connectionPointOut /> is generated during XML serialization without any child elements or attributes
    }
    public class InVariable : SfcElementBaseWithoutAddData
    {
        // Change the type of ConnectionPointOut to InVariableOutputConnectionPoint
        [XmlElement("connectionPointOut", Order = 2)]
        public InVariableOutputConnectionPoint ConnectionPointOut { get; set; } = new InVariableOutputConnectionPoint();

        [XmlElement("expression", Order = 3)]
        public string Expression { get; set; }
    }

    public class Condition
    {
        [XmlElement(ElementName = "connectionPointIn")]
        public ConnectionPoint ConnectionPointIn { get; set; } = new ConnectionPoint();
    }

    // --- Base class for connection points ---
    public class ConnectionPoint
    {
        [XmlElement(ElementName = "connection")]
        public List<Connection> Connections { get; set; } = new List<Connection>();

    }

    // SfcStep specific connectionPointOut class
    public class SfcStepOutputConnectionPoint
    {
        [XmlAttribute(AttributeName = "formalParameter")]
        public string FormalParameter { get; set; } = "sfc"; // Default value set to "sfc"
    }


    public abstract class SfcDivergenceBase : SfcElementBase
    {
        [XmlElement(ElementName = "connectionPointIn", Order = 2)]
        //public List<ConnectionPoint> ConnectionPointIns { get; set; } = new List<ConnectionPoint>();
        public ConnectionPoint ConnectionPointIns { get; set; } = new ConnectionPoint();

        // connectionPointOut is after connectionPointIn, so Order=3 here
        [XmlElement(ElementName = "connectionPointOut", Order = 3)]
        public List<SfcStepOutputConnectionPoint> ConnectionPointOuts { get; set; } = new List<SfcStepOutputConnectionPoint>();

        // AddData is after all connection points, so Order=4 here
        [XmlElement(ElementName = "addData", Order = 4)]
        public AddData AddData { get; set; } = new AddData(); // Re-add AddData
    }
    public abstract class SfcConvergenceBase : SfcElementBase
    {
        [XmlElement(ElementName = "connectionPointIn", Order = 2)]
        public List<ConnectionPoint> ConnectionPointIns { get; set; } = new List<ConnectionPoint>();

        // connectionPointOut is after connectionPointIn, so Order=3 here
        [XmlElement(ElementName = "connectionPointOut", Order = 3)]
        public InVariableOutputConnectionPoint ConnectionPointOuts { get; set; } = new InVariableOutputConnectionPoint();

    }

    public class SimultaneousDivergence : SfcDivergenceBase
    {
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }
    }
 
    public class SelectionDivergence : SfcDivergenceBase
    {
        // Selection branch, need to add condition in selection
        //[XmlAttribute(AttributeName = "name")]
        //public string Name { get; set; }
    }

    public class SimultaneousConvergence : SfcConvergenceBase
    {
        // SimultaneousConvergence instance has no name attribute in the example XML
    }


    public class SelectionConvergence : SfcConvergenceBase
    {
        // Selection convergence
    }

    public class JumpStep : SfcElementBase
    {
        [XmlAttribute(AttributeName = "targetName")]
        public string TargetName { get; set; }

        // JumpStep's ConnectionPointIn also uses the ConnectionPoint type
        [XmlElement("connectionPointIn", Order = 2)]
        public ConnectionPoint ConnectionPointIn { get; set; } = new ConnectionPoint();

        // AddData is after connectionPointIn, so Order=3 here
        [XmlElement(ElementName = "addData", Order = 3)] // Order 3 because only one connection point here
        public AddData AddData { get; set; } = new AddData(); // Re-add AddData
    }
    // ====================================================================================================

    // SFC main body class - optimized to support interleaved output
    [XmlType(TypeName = "SFC")]
    public class SFC
    {
        // Use a single list to store all SFC elements, and use the XmlElement attribute to specify the corresponding XML tag name
        // XmlSerializer will serialize according to the order in which objects are added to the Elements list
        [XmlElement("step", typeof(SfcStep))]
        [XmlElement("inVariable", typeof(InVariable))]
        [XmlElement("transition", typeof(SfcTransition))]
        [XmlElement("simultaneousDivergence", typeof(SimultaneousDivergence))]
        [XmlElement("simultaneousConvergence", typeof(SimultaneousConvergence))]
        [XmlElement("selectionDivergence", typeof(SelectionDivergence))]
        [XmlElement("selectionConvergence", typeof(SelectionConvergence))]
        [XmlElement("jumpStep", typeof(JumpStep))]
        public List<SfcElementBaseCommon> Elements { get; set; } = new List<SfcElementBaseCommon>();
    }
public class SfcStep : SfcElementBase
{
    [XmlAttribute(AttributeName = "name")]
    public string Name { get; set; }
    // connectionPointIn remains unchanged
    [XmlAttribute(AttributeName = "initialStep")]
    public bool InitialStep { get; set; } = false;

    public bool ShouldSerializeInitialStep()
    {
        // Only serialize when true
        return InitialStep;
    }
    [XmlElement(ElementName = "connectionPointIn", Order = 1)]
    public ConnectionPoint ConnectionPointIn { get; set; } = new ConnectionPoint();

    // ****** Key change: Change the type of ConnectionPointOut to SfcStepOutputConnectionPoint ******
    [XmlElement(ElementName = "connectionPointOut", Order = 2)]
    public SfcStepOutputConnectionPoint ConnectionPointOut { get; set; } = new SfcStepOutputConnectionPoint(); // Type has been changed!

    // AddData remains unchanged
    [XmlElement(ElementName = "addData", Order = 3)]
    public AddData AddData { get; set; } = new AddData();
}


    // xml save
    // ============== MODIFIED DataElement class using IXmlSerializable ==============
    // Note: This is the nested DataElement version from PlcopenSfcBodyGenerator
    public class DataElement : IXmlSerializable
    {
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        [XmlAttribute(AttributeName = "handleUnknown")]
        public string HandleUnknown { get; set; }

        // Use XmlIgnore to mark these properties to prevent XmlSerializer from automatically serializing them.
        // We will manually control their output in the WriteXml method.
        [XmlIgnore]
        public string ObjectId { get; set; }
        [XmlIgnore]
        public attributes attributes { get; set; } // Reference to nested attributes
        [XmlIgnore]
        public ProjectInformation ProjectInformation { get; set; }
        [XmlIgnore]
        public ProjectStructure ProjectStructure { get; set; }
        [XmlIgnore]
        public Inheritance Inheritance { get; set; }
        [XmlIgnore]
        public SFCSettings SFCSettings { get; set; }
        [XmlIgnore]
        public InterfaceAsPlainText InterfaceAsPlainText { get; set; }

        // Implementation of the IXmlSerializable interface
        public System.Xml.Schema.XmlSchema GetSchema() { return null; }

        // ReadXml is used for deserialization, here is just a basic implementation
        public void ReadXml(XmlReader reader)
        {
            Name = reader.GetAttribute("name");
            HandleUnknown = reader.GetAttribute("handleUnknown");

            if (reader.IsEmptyElement)
            {
                reader.ReadStartElement(); // Consume the empty element
                return;
            }

            reader.ReadStartElement(); // Consume the 'data' start tag

            while (reader.NodeType != XmlNodeType.EndElement)
            {
                if (reader.NodeType == XmlNodeType.Element)
                {
                    switch (reader.LocalName)
                    {
                        case "ObjectId":
                            ObjectId = reader.ReadElementContentAsString();
                            break;
                        case "attributes":
                            // Use the nested attributes type for deserialization
                            XmlSerializer attributesSerializer = new XmlSerializer(typeof(attributes));
                            attributes = (attributes)attributesSerializer.Deserialize(reader);
                            break;
                        case "ProjectInformation":
                            XmlSerializer piSerializer = new XmlSerializer(typeof(ProjectInformation));
                            ProjectInformation = (ProjectInformation)piSerializer.Deserialize(reader);
                            break;
                        case "ProjectStructure":
                            XmlSerializer psSerializer = new XmlSerializer(typeof(ProjectStructure));
                            ProjectStructure = (ProjectStructure)psSerializer.Deserialize(reader);
                            break;
                        case "Inheritance":
                            XmlSerializer inhSerializer = new XmlSerializer(typeof(Inheritance));
                            Inheritance = (Inheritance)inhSerializer.Deserialize(reader);
                            break;
                        case "SFCSettings":
                            XmlSerializer sfcSettingsSerializer = new XmlSerializer(typeof(SFCSettings));
                            SFCSettings = (SFCSettings)sfcSettingsSerializer.Deserialize(reader);
                            break;
                        case "InterfaceAsPlainText":
                            XmlSerializer iapSerializer = new XmlSerializer(typeof(InterfaceAsPlainText));
                            InterfaceAsPlainText = (InterfaceAsPlainText)iapSerializer.Deserialize(reader);
                            break;
                        default:
                            reader.Skip(); // Skip any unexpected elements
                            break;
                    }
                }
                else
                {
                    reader.Read(); // Consume non-element nodes (e.g., whitespace)
                }
            }
            reader.ReadEndElement(); // Consume the 'data' end tag
        }

        // WriteXml is used for serialization, precisely controlling the output here
        public void WriteXml(XmlWriter writer)
        {
            // First, write the attributes
            writer.WriteAttributeString("name", Name);
            writer.WriteAttributeString("handleUnknown", HandleUnknown);

            // Precisely write the corresponding XML element based on which content property is not null
            // Ensure that each DataElement instance contains only one valid content type
            if (ObjectId != null)
            {
                writer.WriteElementString("ObjectId", ObjectId);
            }
            else if (attributes != null)
            {
                // Use the nested attributes type for serialization
                XmlSerializer attributesSerializer = new XmlSerializer(typeof(attributes));
                // When serializing internally, avoid adding unnecessary xmlns="" namespace declarations
                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                attributesSerializer.Serialize(writer, attributes, ns);
            }
            else if (ProjectInformation != null)
            {
                // ProjectInformation is an empty tag, write the start and end tags directly
                writer.WriteStartElement("ProjectInformation");
                writer.WriteEndElement();
            }
            else if (ProjectStructure != null)
            {
                XmlSerializer psSerializer = new XmlSerializer(typeof(ProjectStructure));
                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                psSerializer.Serialize(writer, ProjectStructure, ns);
            }
            else if (Inheritance != null)
            {
                XmlSerializer inhSerializer = new XmlSerializer(typeof(Inheritance));
                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                inhSerializer.Serialize(writer, Inheritance, ns);
            }
            else if (SFCSettings != null)
            {
                XmlSerializer sfcSettingsSerializer = new XmlSerializer(typeof(SFCSettings));
                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                sfcSettingsSerializer.Serialize(writer, SFCSettings, ns);
            }
            else if (InterfaceAsPlainText != null)
            {
                XmlSerializer iapSerializer = new XmlSerializer(typeof(InterfaceAsPlainText));
                XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                ns.Add("", "");
                iapSerializer.Serialize(writer, InterfaceAsPlainText, ns);
            }
        }
    }
}
