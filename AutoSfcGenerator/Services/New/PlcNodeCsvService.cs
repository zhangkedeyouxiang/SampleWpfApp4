using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using AutoSfcGenerator.Models;
using AutoSfcGenerator.Core.Models;

namespace AutoSfcGenerator.Services;

/// <summary>
/// PLC 节点 CSV 导入导出服务实现
/// </summary>
public class PlcNodeCsvService : IPlcNodeCsvService, AutoSfcGenerator.Contracts.Services.IPlcNodeCsvService
{
    private const string DefaultHeader = "Id,NodeType,Name,BMK,CommandIdx,Comment,Peripheral,Vendor,Type";

    public async Task<OperationResult<IReadOnlyList<PlcNodeModel>>> ImportAsync(string filePath, CancellationToken cancellationToken = default)
    {
        try
        {
            var content = await File.ReadAllTextAsync(filePath, Encoding.UTF8, cancellationToken);
            var result = ImportFromCsvString(content);
            return result.Success && result.Data != null
                ? OperationResult<IReadOnlyList<PlcNodeModel>>.Success(result.Data)
                : OperationResult<IReadOnlyList<PlcNodeModel>>.Failure(result.Message ?? "CSV import failed.");
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception exception)
        {
            return OperationResult<IReadOnlyList<PlcNodeModel>>.Failure(exception.Message);
        }
    }

    public async Task<OperationResult> ExportAsync(string filePath, IReadOnlyCollection<PlcNodeModel> nodes, CancellationToken cancellationToken = default)
    {
        try
        {
            var result = ExportToCsvString(nodes);
            if (!result.Success || result.Data == null)
                return OperationResult.Failure(result.Message ?? "CSV export failed.");
            await File.WriteAllTextAsync(filePath, result.Data, new UTF8Encoding(true), cancellationToken);
            return OperationResult.Success();
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception exception)
        {
            return OperationResult.Failure(exception.Message);
        }
    }

    public CsvOperationResult<List<PlcNodeModel>> ImportFromFile(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                return CsvOperationResult<List<PlcNodeModel>>.Fail($"文件不存在: {filePath}");
            }

            var content = File.ReadAllText(filePath, Encoding.UTF8);
            return ImportFromCsvString(content);
        }
        catch (Exception ex)
        {
            return CsvOperationResult<List<PlcNodeModel>>.Fail($"读取 CSV 文件失败: {ex.Message}");
        }
    }

    public CsvOperationResult<List<PlcNodeModel>> ImportFromCsvString(string csvContent)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(csvContent))
            {
                return CsvOperationResult<List<PlcNodeModel>>.Ok(new List<PlcNodeModel>(), "CSV 内容为空");
            }

            var records = ParseCsvRecords(csvContent);
            if (records.Count == 0)
            {
                return CsvOperationResult<List<PlcNodeModel>>.Ok(new List<PlcNodeModel>(), "无有效记录");
            }

            // 分析首行是否为表头
            int idCol = 0;
            int typeCol = 1;
            int nameCol = 2;
            int bmkCol = 3;
            int cmdCol = 4;
            int commentCol = 5;
            int peripheralCol = 6;
            int vendorCol = 7;
            int peripheralTypeCol = 8;

            int startRowIndex = 0;
            var firstRow = records[0];
            bool hasHeader = false;

            for (int i = 0; i < firstRow.Count; i++)
            {
                var col = firstRow[i].Trim().TrimStart('\uFEFF').ToLowerInvariant().Replace("_", "").Replace(" ", "");
                if (col is "id" or "nodetype" or "type" or "name" or "bmk" or "commandidx" or "commandindex" or "cmdidx")
                {
                    hasHeader = true;
                    break;
                }
            }

            if (hasHeader)
            {
                startRowIndex = 1;
                idCol = -1;
                typeCol = -1;
                nameCol = -1;
                bmkCol = -1;
                cmdCol = -1;
                commentCol = -1;
                peripheralCol = -1;
                vendorCol = -1;
                peripheralTypeCol = -1;
                bool hasNodeTypeColumn = firstRow.Exists(header =>
                    header.Trim().Replace("_", "").Replace(" ", "").Equals("NodeType", StringComparison.OrdinalIgnoreCase));
                // 根据表头动态映射列索引
                for (int i = 0; i < firstRow.Count; i++)
                {
                    var col = firstRow[i].Trim().TrimStart('\uFEFF').ToLowerInvariant().Replace("_", "").Replace(" ", "");
                    switch (col)
                    {
                        case "id":
                            idCol = i;
                            break;
                        case "nodetype":
                            typeCol = i;
                            break;
                        case "type":
                            if (hasNodeTypeColumn) peripheralTypeCol = i;
                            else typeCol = i;
                            break;
                        case "name":
                            nameCol = i;
                            break;
                        case "bmk":
                            bmkCol = i;
                            break;
                        case "commandidx" or "commandindex" or "cmdidx":
                            cmdCol = i;
                            break;
                        case "comment":
                            commentCol = i;
                            break;
                        case "peripheral":
                            peripheralCol = i;
                            break;
                        case "vendor":
                            vendorCol = i;
                            break;
                    }
                }
            }

            var result = new List<PlcNodeModel>();
            for (int r = startRowIndex; r < records.Count; r++)
            {
                var row = records[r];
                // 忽略完全空白行
                if (row.Count == 0 || row.All(string.IsNullOrWhiteSpace))
                {
                    continue;
                }

                string GetField(int idx) => idx >= 0 && idx < row.Count ? row[idx].Trim() : string.Empty;

                var idStr = GetField(idCol);
                var typeStr = GetField(typeCol);
                var nameStr = GetField(nameCol);
                var bmkStr = GetField(bmkCol);
                var cmdStr = GetField(cmdCol);

                // 解析枚举
                PlcNodeType nodeType = PlcNodeType.CallSequence;
                if (!string.IsNullOrEmpty(typeStr))
                {
                    if (typeStr.Equals("Sequence", StringComparison.OrdinalIgnoreCase))
                    {
                        nodeType = PlcNodeType.CallSequence;
                    }
                    else if (typeStr.Equals("Transition", StringComparison.OrdinalIgnoreCase))
                    {
                        nodeType = PlcNodeType.CallUnit;
                    }
                    else if (Enum.TryParse<PlcNodeType>(typeStr, ignoreCase: true, out var parsedType) && Enum.IsDefined(parsedType))
                    {
                        nodeType = parsedType;
                    }
                    else
                    {
                        throw new InvalidDataException($"CSV 第 {r + 1} 条记录的 NodeType 无效: {typeStr}");
                    }
                }

                // 解析 CommandIdx
                int.TryParse(cmdStr, out int cmdIdx);
                if (!string.IsNullOrEmpty(cmdStr) && !int.TryParse(cmdStr, out cmdIdx))
                    throw new InvalidDataException($"CSV 第 {r + 1} 条记录的 CommandIdx 必须是整数: {cmdStr}");

                var node = new PlcNodeModel
                {
                    Id = !string.IsNullOrEmpty(idStr) ? idStr : (result.Count + 1).ToString(),
                    NodeType = nodeType,
                    BMK = bmkStr,
                    CommandIdx = string.IsNullOrEmpty(cmdStr) && nodeType == PlcNodeType.Action ? null : cmdIdx,
                    Comment = commentCol >= 0 && commentCol < row.Count ? row[commentCol] : string.Empty,
                    Peripheral = GetField(peripheralCol),
                    Vendor = GetField(vendorCol),
                    Type = GetField(peripheralTypeCol)
                };

                // 设置 Name
                if (nodeType == PlcNodeType.Action)
                {
                    // 若 BMK 为空但 Name 中含有 "BMK_Idx" 格式，则尝试从 Name 还原
                    if (string.IsNullOrEmpty(node.BMK))
                    {
                        node.Name = nameStr;
                    }
                }
                else
                {
                    node.Name = nameStr;
                }

                result.Add(node);
            }

            return CsvOperationResult<List<PlcNodeModel>>.Ok(result, $"成功导入 {result.Count} 条记录");
        }
        catch (Exception ex)
        {
            return CsvOperationResult<List<PlcNodeModel>>.Fail($"解析 CSV 内容失败: {ex.Message}");
        }
    }

    public CsvOperationResult<string> ExportToCsvString(IEnumerable<PlcNodeModel> nodes)
    {
        try
        {
            var sb = new StringBuilder();
            sb.AppendLine(DefaultHeader);

            foreach (var node in nodes)
            {
                var fields = new string[]
                {
                    EscapeCsvField(node.Id),
                    EscapeCsvField(node.NodeType.ToString()),
                    EscapeCsvField(node.Name),
                    EscapeCsvField(node.BMK),
                    node.CommandIdx?.ToString() ?? string.Empty,
                    EscapeCsvField(node.Comment),
                    EscapeCsvField(node.Peripheral),
                    EscapeCsvField(node.Vendor),
                    EscapeCsvField(node.Type)
                };
                sb.AppendLine(string.Join(",", fields));
            }

            return CsvOperationResult<string>.Ok(sb.ToString());
        }
        catch (Exception ex)
        {
            return CsvOperationResult<string>.Fail($"生成 CSV 字符串失败: {ex.Message}");
        }
    }

    public CsvOperationResult<bool> ExportToFile(string filePath, IEnumerable<PlcNodeModel> nodes)
    {
        try
        {
            var exportRes = ExportToCsvString(nodes);
            if (!exportRes.Success || exportRes.Data == null)
            {
                return CsvOperationResult<bool>.Fail(exportRes.Message ?? "生成 CSV 失败");
            }

            // 使用带 BOM 的 UTF-8 编码，确保在 Windows Excel 中打开中文/特殊符号不乱码
            File.WriteAllText(filePath, exportRes.Data, new UTF8Encoding(true));
            return CsvOperationResult<bool>.Ok(true, "导出成功");
        }
        catch (Exception ex)
        {
            return CsvOperationResult<bool>.Fail($"导出 CSV 文件失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 标准 RFC 4180 CSV 记录分词解析器（支持引号、逗号转义、换行符）
    /// </summary>
    private static List<List<string>> ParseCsvRecords(string text)
    {
        var records = new List<List<string>>();
        var currentRecord = new List<string>();
        var currentField = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        currentField.Append('"');
                        i++; // 跳过转义的双引号
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    currentField.Append(c);
                }
            }
            else
            {
                if (c == '"')
                {
                    inQuotes = true;
                }
                else if (c == ',')
                {
                    currentRecord.Add(currentField.ToString());
                    currentField.Clear();
                }
                else if (c == '\r')
                {
                    if (i + 1 < text.Length && text[i + 1] == '\n')
                    {
                        i++; // 跳过 \n
                    }
                    currentRecord.Add(currentField.ToString());
                    currentField.Clear();
                    records.Add(currentRecord);
                    currentRecord = new List<string>();
                }
                else if (c == '\n')
                {
                    currentRecord.Add(currentField.ToString());
                    currentField.Clear();
                    records.Add(currentRecord);
                    currentRecord = new List<string>();
                }
                else
                {
                    currentField.Append(c);
                }
            }
        }

        if (inQuotes) throw new InvalidDataException("CSV contains an unterminated quoted field.");

        // 处理最后剩余的字段与记录
        if (currentField.Length > 0 || currentRecord.Count > 0)
        {
            currentRecord.Add(currentField.ToString());
            records.Add(currentRecord);
        }

        return records;
    }

    /// <summary>
    /// 转义 CSV 单元格内容
    /// </summary>
    private static string EscapeCsvField(string? field)
    {
        if (string.IsNullOrEmpty(field)) return string.Empty;
        if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
        {
            return $"\"{field.Replace("\"", "\"\"")}\"";
        }
        return field;
    }
}
