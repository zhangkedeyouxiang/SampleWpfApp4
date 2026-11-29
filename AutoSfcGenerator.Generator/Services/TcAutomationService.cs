using Microsoft.Extensions.Logging;
using AutoSfcGenerator.Generator.Contracts.Services;
using AutoSfcGenerator.Core.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSfcGenerator.Generator.Services
{
    public class TcAutomationService : ITcAutomationService
    {
        private readonly ILogger<TcAutomationService> _logger;

        public TcAutomationService(ILogger<TcAutomationService> logger)
        {
            _logger = logger;
        }
        public async Task<bool> InitializeProjectAsync(string projectPath, string tempPlcPath, TwinCatIDEType twinCatTypeSel, Action<string> logCallback)
        {
            // Use Task.Run to ensure it runs on a background thread
            return await Task.Run(() =>
            {
                logCallback($"[Automation] Calling tools to initialize project...");

                string arguments = $"init \"{projectPath}\" \"{tempPlcPath}\"";

                // Call internal method to execute
                bool success = ExecuteAutomator(arguments, twinCatTypeSel, logCallback);

                if (success)
                {
                    logCallback("[Automation] Initialization successful!");
                }
                else
                {
                    logCallback("[Automation] Initialization failed.");
                }

                return success;
            });
        }

        public async Task<bool> ImportProjectAsync( string sfcFilePath, string projectPath, TwinCatIDEType twinCatTypeSel, Action<string> logCallback,string targetSubFolder = null)
        {
            // Use Task.Run to ensure it runs on a background thread
            return await Task.Run(() =>
            {
                logCallback($"[Automation] Calling tools to import project...");

                string arguments = $"import \"{sfcFilePath}\" \"{projectPath}\" \"{targetSubFolder}\"";

                // Call internal method to execute
                bool success = ExecuteAutomator(arguments, twinCatTypeSel, logCallback);

                if (success)
                {
                    logCallback("[Automation] Import successful!");
                }
                else
                {
                    logCallback("[Automation] Import failed.");
                }

                return success;
            });
        }
        private bool ExecuteAutomator(string arguments, TwinCatIDEType twinCatTypeSel, Action<string> logCallback)
        {
            try
            {
                // TODO: Change to your real exe name
                string exeName ;
                if (twinCatTypeSel == TwinCatIDEType.VS2019)
                {
                    exeName = "ConsoleApp2_19.exe";
                }
                else if (twinCatTypeSel == TwinCatIDEType.VS2013)
                {
                    exeName = "ConsoleApp2.exe";
                }
                else if (twinCatTypeSel == TwinCatIDEType.Shell)
                {
                    // Assume TC2 also has a corresponding exe, if not, you can give a default value or report an error
                    exeName = "ConsoleApp2_tcXae.exe";
                }
                else
                {
                    // Default case
                    exeName = "ConsoleApp2.exe";
                    logCallback($"[WARNING] Unknown TwinCAT type '{twinCatTypeSel}', using default: {exeName}");
                }
                string exePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tool", exeName);

                if (!File.Exists(exePath))
                {
                    logCallback($"[ERROR] Tool not found at {exePath}");
                    _logger.LogError("Tool not found at {Path}", exePath);
                    return false;
                }

                var startInfo = new ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = arguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (var process = Process.Start(startInfo))
                {
                    if (process == null) return false;

                    // Read output synchronously (for simplicity), and call the callback function to pass back the log
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (!string.IsNullOrEmpty(output)) logCallback($"[TOOL]: {output}");
                    if (!string.IsNullOrEmpty(error)) logCallback($"[TOOL ERROR]: {error}");

                    return process.ExitCode == 0;
                }
            }
            catch (Exception ex)
            {
                logCallback($"[EXCEPTION]: {ex.Message}");
                _logger.LogError(ex, "Error executing automator");
                return false;
            }
        }
    }
}
