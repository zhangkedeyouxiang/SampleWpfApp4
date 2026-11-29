using AutoSfcGenerator.Generator.Helpers;
using AutoSfcGenerator.Generator.Services.Helpers;
using AutoSfcGenerator.Generator.Contracts.Services;
using AutoSfcGenerator.Generator.Models;
using AutoSfcGenerator.Core.Models;
using System.IO;
using System.Xml;

namespace AutoSfcGenerator.Services.Helpers
{
    // This is an internal helper, it doesn't need an interface and is not registered in DI.
    // It is only instantiated and used by SfcGenerateService.
    internal class SfcPouGenerate
    {
        // We can pass and modify the results through a reference to AnalysisResult
        private readonly string _mermaidGraph;
        private readonly string _pouName;
        private readonly string _sequenceTreeFolder;
        private readonly List<RelationsSummaryRow> _relationsList;
        private readonly List<PeripheralConfig> _currentConfigurations;
        private readonly SfcPouGenerateResult _result;

        public SfcPouGenerate(string PouName, List<RelationsSummaryRow> relationsList, string mermaidGraph, List<PeripheralConfig> currentConfigurations, string sequenceTreeFolder, SfcPouGenerateResult result)
        {
            _relationsList = relationsList;
            _pouName = PouName;
            _sequenceTreeFolder = sequenceTreeFolder;
            _mermaidGraph = mermaidGraph;
            _currentConfigurations = currentConfigurations;
            _result = result;
        }

        public void Execute()
        {
            // ------------------------------------------
            //
            // All your complex `analysisCts()` logic goes here
            //
            // ------------------------------------------
            // 1.Generate sfc.pou data
            var generator = new SfcPouPrepare(_mermaidGraph, _relationsList, _currentConfigurations);
            var sfcBody = generator.GenerateSfc();
            string actPouName = _pouName.Trim(); // Trim whitespace from the POU name
            string pouName = actPouName;
            string pouObjectId = Guid.NewGuid().ToString();
            var pou = new Pou
            {
                Name = pouName,
                PouType = "functionBlock",
                Body = new PouBody { SFC = sfcBody }, // Assign the generated SFC object
                Actions = generator.PouActions, // Assign the actions created during generation

                Interface = new PouInterface
                {
                    LocalVars = new LocalVars
                    {
                        Variables = new List<Variable>
                          {
                              new Variable { Name = "_testBool", Type = new VariableType { BoolType = new object() } }
                          }
                    },
                    // Add PouInheritance to PouInterface's AddData
                    AddData = new AddData
                    {
                        DataElements =
                          {
                              new DataElement
                              {
                                  Name = PlcopenXmlNamespaces.PouInheritance,
                                  HandleUnknown = "implementation",
                                  Inheritance = new Inheritance { Extends = "OpconSfcChain" }
                              }
                          }
                    }
                },
                AddData = new AddData
                {
                    DataElements =
                      {
                          new DataElement { Name = PlcopenXmlNamespaces.ObjectId, HandleUnknown = "discard", ObjectId = pouObjectId },
                          // Add SFCSettings
                          new DataElement
                          {
                              Name = PlcopenXmlNamespaces.SfcSettings,
                              HandleUnknown = "implementation",
                              SFCSettings = new SFCSettings()
                          },
                          // Add InterfaceAsPlainText
                          new DataElement
                          {
                              Name = PlcopenXmlNamespaces.InterfaceAsPlainText,
                              HandleUnknown = "implementation",
                              InterfaceAsPlainText = new InterfaceAsPlainText
                              {
                                  XhtmlContent = new XmlDocument().CreateCDataSection(
                                      $"FUNCTION_BLOCK {pouName} EXTENDS OpconSfcChain\n//\nVAR\n\t_testBool   : BOOL;\n\t_delay   : OpconTon;\n\t_eventPlc   : ARRAY [0..3] OF DINT;\nEND_VAR"
                                  )
                              }
                          }
                      }
                }
            };
            _result.DetailLogs.Add("--- Generate sfc.Pou data done ---");

            // 2. Create the final Project object
            // Create Project object
            Project project = new Project();
            project.Types.Pous.Add(pou);
            // Ensure that ContentHeader's AddData only contains ProjectInformation
            project.ContentHeader.AddData.DataElements.Add(new DataElement
            {
                Name = PlcopenXmlNamespaces.ProjectInformation,
                HandleUnknown = "implementation",
                ProjectInformation = new ProjectInformation() // Explicitly set only the ProjectInformation property
                                                              // Other properties of DataElement (ObjectId, attributes, ProjectStructure, Inheritance, SFCSettings, InterfaceAsPlainText)
                                                              // will not be explicitly set here, and since DataElement implements IXmlSerializable, they will never be output
            });
            // Add ProjectStructure to the main Project's AddData
            CreatProjectStruct myProjectStruct = new CreatProjectStruct();
            var projectStructure = myProjectStruct.CreateProjectStructure(pou, _sequenceTreeFolder);

            project.AddData.DataElements.Add(new DataElement
            {
                Name = PlcopenXmlNamespaces.ProjectStructure,
                HandleUnknown = "discard",
                ProjectStructure = projectStructure
            });



            _result.SfcProjectResult = project;
            // Analysis complete
            _result.IsSuccess = true; 

            _result.DetailLogs.Add("--- Generate final sfc Project done ---");
        }
    }
}