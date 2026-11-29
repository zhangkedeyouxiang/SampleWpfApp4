namespace AutoSfcGenerator.Mermaid.Contracts.Services
{
 public interface IMermaidHtmlService
 {
   Task<string> GenerateHtml(string mermaidCode);
   Task<string> GenerateHtmlId(string mermaidCode);
 }
}
