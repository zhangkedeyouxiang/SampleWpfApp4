using AutoSfcGenerator.Models;
using AutoSfcGenerator.Core.Models;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace AutoSfcGenerator.Services
{
    /// <summary>
    /// Responsible for file interactions: dialogs, reading and writing, serialization
    /// </summary>
    public class OesXmlFileService
    {
        // read text content from file
        public async Task<string> ReadTextAsync(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return null;
            return await File.ReadAllTextAsync(path);
        }

        // save project (serialization logic encapsulated here)
        public async Task SaveProjectAsync(ProjectShareDataModels projectData, string filePath)
        {

                    var options = new JsonSerializerOptions { WriteIndented = true };
                    string jsonString = JsonSerializer.Serialize(projectData, options);
                    await File.WriteAllTextAsync(filePath, jsonString);
        }

        // open project (serialization logic encapsulated here)
        public async Task<ProjectShareDataModels> OpenProjectAsync(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("找不到指定的项目文件。");

            string jsonString = await File.ReadAllTextAsync(filePath);
            return JsonSerializer.Deserialize<ProjectShareDataModels>(jsonString);
        }


    }
}