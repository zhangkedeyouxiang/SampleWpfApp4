using AutoSfcGenerator.Generator.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace AutoSfcGenerator.Helpers
{
    public class SerializeToSfcXml
    {

        public  string Serialize<T>(T obj)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add("", PlcopenXmlNamespaces.Default);

            XmlWriterSettings settings = new XmlWriterSettings
            {
                Indent = true,
                Encoding = new UTF8Encoding(false), // 不带 BOM
                OmitXmlDeclaration = false
            };

            using (var ms = new MemoryStream())
            using (var xmlWriter = XmlWriter.Create(ms, settings))
            {
                serializer.Serialize(xmlWriter, obj, ns);
                xmlWriter.Flush();
                return Encoding.UTF8.GetString(ms.ToArray());
            }
        }
    }
}
