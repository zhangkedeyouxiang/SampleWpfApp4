using System;
using System.Text.Json;

namespace AutoSfcGenerator.Models;

public class DiagramMessageEventArgs : EventArgs
{
    /// <summary>
    /// 消息类型，例如 "addNode", "codeUpdated", "status", "error" 等
    /// </summary>
    public string MessageType { get; }

    /// <summary>
    /// 将原始 JSON 的 RootElement 暴露出来，方便在使用端提取所需的字段 (如 code, message, format 等)
    /// </summary>
    public JsonElement Payload { get; }

    public DiagramMessageEventArgs(string messageType, JsonElement payload)
    {
        MessageType = messageType;
        Payload = payload;
    }

    // 辅助方法：快速安全地获取 Payload 中的字符串属性
    public string? GetStringProperty(string propertyName)
    {
        if (Payload.ValueKind == JsonValueKind.Object && Payload.TryGetProperty(propertyName, out var prop))
        {
            return prop.GetString();
        }
        return null;
    }
}