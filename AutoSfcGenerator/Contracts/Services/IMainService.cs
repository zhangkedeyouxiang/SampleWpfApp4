using AutoSfcGenerator.Core.Models;

namespace AutoSfcGenerator.Contracts.Services;

public interface IMainService
{
    void Generate(string startTime, string stopTime, string startLine, string stopLine, string addLine,string deleteLine);
    void Analyze(string startTime, string stopTime);


    void GetModetree(string startTime, string stopTime);
    Task<List<string>> OpenTwincat(string projectPath,TwinCatIDEType twinCatTypeSel);
    Task<List<string>> ImportTwincat(string sfcFilePath,string projectPath,TwinCatIDEType twinCatTypeSel,string targetSubFolder = null);
}