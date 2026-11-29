using AutoSfcGenerator.Helpers;
using AutoSfcGenerator.Generator.Contracts.Services;
using AutoSfcGenerator.Generator.Models;
using AutoSfcGenerator.Core.Models;
using AutoSfcGenerator.Services.Helpers;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace AutoSfcGenerator.Generator.Services
{
    public class SfcGenerateService : ISfcGenerateService
    {
        public SfcGenerateResult SfcGenerate(string PouName, List<RelationsSummaryRow> calculateRelationsData, string mermaidGraph, List<PeripheralConfig> currentConfigurations, string generateFilePath, string sequenceTreeFolder)
        {
            var result = new SfcGenerateResult();
            var sfcPouProjectesult = new SfcPouGenerateResult();

            // 1.Generate sfc pou/project data
            var sfcProjectGenerator = new SfcPouGenerate(PouName, calculateRelationsData, mermaidGraph, currentConfigurations, sequenceTreeFolder, sfcPouProjectesult);
            sfcProjectGenerator.Execute();
            // if failed ,we can get back early
            if (!sfcPouProjectesult.IsSuccess) return result;
            result.DetailLogs.AddRange(sfcPouProjectesult.DetailLogs);
            result.DetailLogs.Add("--- sfc pou/project done ---");


            // 2. Serialize the complete project object to XML string
            SerializeToSfcXml serializeToXml = new SerializeToSfcXml();
            string plcopenXml = serializeToXml.Serialize(sfcPouProjectesult.SfcProjectResult);
            //generate sfc.xml File extension

            string timeh_m = DateTime.Now.ToString("HH_mm");
            string fileName = PouName + "_" + timeh_m + ".xml";
            string filePath1 = Path.Combine(generateFilePath, fileName);
            try
            {
                File.WriteAllText(filePath1, plcopenXml, new System.Text.UTF8Encoding());
                result.DetailLogs.Add("--- Serialize the complete project done ---");
                result.DetailLogs.Add($"XML  file has successfully saved to: {filePath1}");
                result.GeneratePath = filePath1;
                result.IsSuccess = true;
                // analysis done
                result.DetailLogs.Add("--- sfc.xml file generating Finished ---");
                return result;
            }
            catch (Exception ex)
            {
                result.DetailLogs.Add($"error occured when saving xml file: {ex.Message}");
                return result;
            }


        }
    }
}


