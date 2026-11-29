using AutoSfcGenerator.Core.Models;
using AutoSfcGenerator.Generator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSfcGenerator.Generator.Services.Helpers
{
 public class CreatProjectStruct
 {
    public ProjectStructure CreateProjectStructure(Pou pou, string sequenceFolder)
    {
        var projectStructure = new ProjectStructure();

        var pouObject = new ProjectStructureObject
        {
            Name = pou.Name,
            ObjectId = pou.AddData.DataElements.FirstOrDefault(d => d.Name == PlcopenXmlNamespaces.ObjectId)?.ObjectId ?? Guid.NewGuid().ToString(),
            Objects = pou.Actions.Select(a => new ProjectStructureObject
            {
                Name = a.Name,
                ObjectId = a.AddData.DataElements.FirstOrDefault(d => d.Name == PlcopenXmlNamespaces.ObjectId)?.ObjectId ?? Guid.NewGuid().ToString()
            }).ToList()
        };

        if (string.IsNullOrWhiteSpace(sequenceFolder))
        {
            // No folder hierarchy, add the POU object directly.
            projectStructure.Items.Add(pouObject);
        }
        else
        {
            // Build the folder hierarchy.
            var folderNames = sequenceFolder.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
            if (folderNames.Length > 0)
            {
                var rootFolder = new Folder { Name = folderNames[0] };
                projectStructure.Items.Add(rootFolder);
                var currentFolder = rootFolder;

                for (int i = 1; i < folderNames.Length; i++)
                {
                    var newFolder = new Folder { Name = folderNames[i] };
                    currentFolder.Items.Add(newFolder);
                    currentFolder = newFolder;
                }

                // Add the POU object to the innermost folder.
                currentFolder.Items.Add(pouObject);
            }
            else
            {
                // If splitting results in no folders (e.g., input was just "/"), add directly.
                projectStructure.Items.Add(pouObject);
            }
        }

        return projectStructure;
    }

 }
}
