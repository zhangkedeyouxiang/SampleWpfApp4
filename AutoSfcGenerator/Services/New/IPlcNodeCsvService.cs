using System.Collections.Generic;
using AutoSfcGenerator.Models;

namespace AutoSfcGenerator.Services;

/// <summary>
/// CSV 操作通用结果封装
/// </summary>
public class CsvOperationResult<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }

    public static CsvOperationResult<T> Ok(T data, string? message = null) => new()
    {
        Success = true,
        Data = data,
        Message = message
    };

    public static CsvOperationResult<T> Fail(string message) => new()
    {
        Success = false,
        Message = message
    };
}

/// <summary>
/// PLC 节点 CSV 导入导出服务接口
/// </summary>
public interface IPlcNodeCsvService
{
    /// <summary>
    /// 从 CSV 文本内容解析 PLC 节点列表
    /// </summary>
    CsvOperationResult<List<PlcNodeModel>> ImportFromCsvString(string csvContent);

    /// <summary>
    /// 从 CSV 文件中读取并解析 PLC 节点列表
    /// </summary>
    CsvOperationResult<List<PlcNodeModel>> ImportFromFile(string filePath);

    /// <summary>
    /// 将 PLC 节点列表序列化为 CSV 格式文本
    /// </summary>
    CsvOperationResult<string> ExportToCsvString(IEnumerable<PlcNodeModel> nodes);

    /// <summary>
    /// 将 PLC 节点列表导出到指定 CSV 文件（采用 UTF-8 带 BOM 编码以便 Excel 正常打开）
    /// </summary>
    CsvOperationResult<bool> ExportToFile(string filePath, IEnumerable<PlcNodeModel> nodes);
}
