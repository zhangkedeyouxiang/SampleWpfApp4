using AutoSfcGenerator.Parse.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSfcGenerator.Parse.Helpers
{

    // =======================================================================
    // Data Extractor (DataExtractor.cs)
    // Encapsulates the logic for extracting data from SNode and populating the DeviceData model.
    // =======================================================================
    public class ModxDataExtractor
    {
        public List<DeviceData> Extract(List<SNode> objectNodes) 
        {
            var results = new List<DeviceData>();
            int serialNumber = 1;
    
            foreach (var objNode in objectNodes) 
            {
                if (objNode.Name == "object" && objNode.Values.Any()) 
                {
                    var objectName = objNode.Values.FirstOrDefault();
                    
                    var properties = objNode.Child("properties:"); 
                    
                    if (properties == null)
                    {
                        //($"warning: cannot find 'properties' node in device object '{objectName}'jump over this device object");
                        continue; 
                    }
    
                    results.Add(new DeviceData
                    {
                        Id = serialNumber++,
                        ObjectName = objectName ?? "N/A",
                        Bmk = Combine(GetProp(properties, "MConfOPResLabelInstallation"), GetProp(properties, "MConfOPResLabelLocation"), ""),
                        Di0 = Combine(GetProp(properties, "MConfOPResLabelInput0"), GetProp(properties, "MConfOPResLabelCommentInput0")),
                        Di1 = Combine(GetProp(properties, "MConfOPResLabelInput1"), GetProp(properties, "MConfOPResLabelCommentInput1")),
                        Di2 = Combine(GetProp(properties, "MConfOPResLabelInput2"), GetProp(properties, "MConfOPResLabelCommentInput2")), // New
                        Di3 = Combine(GetProp(properties, "MConfOPResLabelInput3"), GetProp(properties, "MConfOPResLabelCommentInput3")), // New
                        Di4 = Combine(GetProp(properties, "MConfOPResLabelInput4"), GetProp(properties, "MConfOPResLabelCommentInput4")), // New
                        Di5 = Combine(GetProp(properties, "MConfOPResLabelInput5"), GetProp(properties, "MConfOPResLabelCommentInput5")), // New
                        Do0 = Combine(GetProp(properties, "MConfOPResLabelOutput0"), GetProp(properties, "MConfOPResLabelCommentOutput0")),
                        Do1 = Combine(GetProp(properties, "MConfOPResLabelOutput1"), GetProp(properties, "MConfOPResLabelCommentOutput1")),
                        Do2 = Combine(GetProp(properties, "MConfOPResLabelOutput2"), GetProp(properties, "MConfOPResLabelCommentOutput2")), // New
                        Do3 = Combine(GetProp(properties, "MConfOPResLabelOutput3"), GetProp(properties, "MConfOPResLabelCommentOutput3")),  // New
                        Do4 = Combine(GetProp(properties, "MConfOPResLabelOutput4"), GetProp(properties, "MConfOPResLabelCommentOutput4")), // New
                        Do5 = Combine(GetProp(properties, "MConfOPResLabelOutput5"), GetProp(properties, "MConfOPResLabelCommentOutput5"))  // New
                    });
                }
        }
        return results;
    }
    
    // helper function: safely get property value
    private string GetProp(SNode propertiesNode, string key)
    {
        var childNode = propertiesNode.Child(key);
        if (childNode != null && childNode.Values.Count > 1)
        {
            return childNode.Values[1]; // get the second value (index is 1)
        }
        else if (childNode != null && childNode.Values.Any())
        {
            return childNode.Values[0]; // get the first value (only one value present)
        }
        return ""; 
    }

    // helper function: combine two values based on rules
    private string Combine(string val1, string val2, string separator = " ")
    {
        var parts = new List<string>();
        if (!string.IsNullOrEmpty(val1)) parts.Add(val1);
        if (!string.IsNullOrEmpty(val2)) parts.Add(val2);
        
        return parts.Any() ? string.Join(separator, parts) : "N/A";
    }
  }
}
