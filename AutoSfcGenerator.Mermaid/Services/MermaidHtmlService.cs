using AutoSfcGenerator.Mermaid.Contracts.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.IO;

namespace AutoSfcGenerator.Mermaid.Services
{
 public class MermaidHtmlService : IMermaidHtmlService
 {
        public Task<string> GenerateHtml(string mermaidCode)
        {
            if (string.IsNullOrWhiteSpace(mermaidCode)) return Task.FromResult(string.Empty);

            string scriptContent;
            
            // Check if mermaid.min.js exists locally
            string localJsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "mermaid.min.js");

            if (File.Exists(localJsPath))
            {
                // WebView2 will map https://app.local/ to the local bin directory
                scriptContent = "<script src='https://app.local/mermaid.min.js'></script>";
            }
            else
            {
                // [Online Mode]: If the local file is not found, use CDN
                scriptContent = "<script src='https://cdnjs.cloudflare.com/ajax/libs/mermaid/10.9.0/mermaid.min.js'></script>";
            }

            string html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta http-equiv='X-UA-Compatible' content='IE=edge'>
    <style>
        body {{ margin: 0; padding: 0; font-family: 'Segoe UI', sans-serif; overflow: hidden; }}
        .mermaid {{ visibility: hidden; }} 
        #error-message {{
            display: none; color: #721c24; background-color: #f8d7da; border: 1px solid #f5c6cb;
            padding: 15px; margin: 10px; border-radius: 4px; font-size: 14px;
        }}
    </style>
    
    {scriptContent}

</head>
<body>
    <div id='error-message'>
        <strong>Unable to load chart component</strong><br>
        1. Please ensure 'mermaid.min.js' is located in the program directory (bin folder).<br>
        2. Or check your network connection.<br>
    </div>

    <div class='mermaid'>
{mermaidCode}
    </div>

    <script>
        window.addEventListener('load', function () {{
            if (typeof mermaid === 'undefined') {{
                document.getElementById('error-message').style.display = 'block';
                var mDiv = document.querySelector('.mermaid');
                mDiv.style.visibility = 'visible';
                mDiv.style.whiteSpace = 'pre-wrap';
                mDiv.style.fontFamily = 'Consolas, monospace';
                return;
            }}
            try {{
                mermaid.initialize({{ 
                    startOnLoad: true, 
                    theme: 'default',
                    securityLevel: 'loose',
                    flowchart: {{ useMaxWidth: false, htmlLabels: true }}
                }});
                document.querySelector('.mermaid').style.visibility = 'visible';
            }} catch (e) {{
                alert('Mermaid Init Error: ' + e.message);
            }}
        }});
    </script>
</body>
</html>";

            return Task.FromResult(html);
        }

        public Task<string> GenerateHtmlId(string mermaidCode)
        {
            if (string.IsNullOrWhiteSpace(mermaidCode)) return Task.FromResult(string.Empty);
            var lines = mermaidCode.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var processedLines = new List<string>();
            var nodeRegex = new Regex(@"([a-zA-Z0-9_]+)(?:\[(.*?)\]|\{(.*?)\})");

            foreach (var line in lines)
            {
                string processedLine = nodeRegex.Replace(line, match =>
                {
                    var id = match.Groups[1].Value;
                    if (match.Groups[2].Success) return $"{id}[{id}]";
                    else if (match.Groups[3].Success) return $"{id}{{{id}}}";
                    return match.Value;
                });
                processedLines.Add(processedLine);
            }
            var mermaidCodeNew = processedLines.Count > 0 ? string.Join(Environment.NewLine, processedLines) : mermaidCode;
            return GenerateHtml(mermaidCodeNew);
        }

 }
}
