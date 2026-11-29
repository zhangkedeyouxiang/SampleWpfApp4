using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Wpf;
using AutoSfcGenerator.Models;
using AutoSfcGenerator.Contracts.Services;

namespace AutoSfcGenerator.Services;

/// <summary>
/// 基于 WebView2 的流程图编辑器服务实现
/// </summary>
public class WebView2FlowchartEditor : IFlowchartEditor
{
    private readonly WebView2 _webView;
    private bool _isReady;

    public event EventHandler<DiagramMessageEventArgs>? MessageReceived;

    /// <summary>
    /// 构造函数通过依赖注入或直接传入前端的 WebView2 控件实例
    /// </summary>
    public WebView2FlowchartEditor(WebView2 webView)
    {
        _webView = webView ?? throw new ArgumentNullException(nameof(webView));
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_isReady) return;
        cancellationToken.ThrowIfCancellationRequested();

        var wwwroot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
        foreach (var relativePath in new[] { "index.html", Path.Combine("js", "editor.js"), Path.Combine("js", "vendor", "mermaid.min.js"), Path.Combine("css", "styles.css") })
        {
            var filePath = Path.Combine(wwwroot, relativePath);
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"图形资源不存在: {filePath}。请重新生成项目，确认 wwwroot 已复制到输出目录。", filePath);
        }

        await _webView.EnsureCoreWebView2Async();
        _webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
            "mermaidapp.local", wwwroot,
            Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.Allow);

        _webView.CoreWebView2.WebMessageReceived -= CoreWebView2_WebMessageReceived;
        _webView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;

        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        EventHandler<Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs> navigationCompleted = (sender, args) =>
        {
            if (args.IsSuccess)
                tcs.TrySetResult();
            else
                tcs.TrySetException(new InvalidOperationException($"图形页面加载失败: {args.WebErrorStatus}，资源目录: {wwwroot}"));
        };

        _webView.CoreWebView2.NavigationCompleted += navigationCompleted;
        try
        {
            _webView.CoreWebView2.Navigate("https://mermaidapp.local/index.html");
            await tcs.Task.WaitAsync(TimeSpan.FromSeconds(30), cancellationToken);
            var engineReady = await _webView.CoreWebView2.ExecuteScriptAsync(
                "typeof mermaid !== 'undefined' && typeof mermaid.render === 'function' && typeof window.__mermaidEditor !== 'undefined'");
            if (engineReady != "true")
                throw new InvalidOperationException($"图形页面已加载，但 Mermaid 引擎未就绪。请检查本地 js/vendor/mermaid.min.js 和 js/editor.js，资源目录: {wwwroot}");
            _isReady = true;
        }
        catch
        {
            _webView.CoreWebView2.WebMessageReceived -= CoreWebView2_WebMessageReceived;
            throw;
        }
        finally
        {
            _webView.CoreWebView2.NavigationCompleted -= navigationCompleted;
        }
    }

    public Task SetDiagramAsync(string mermaidCode, CancellationToken cancellationToken = default)
    {
        if (!_isReady) return Task.CompletedTask;

        // 符合原协议的 setCode 格式：{ type: "setCode", code: "..." }
        var payload = new { type = "setCode", code = mermaidCode };
        var json = JsonSerializer.Serialize(payload);
        
        _webView.CoreWebView2.PostWebMessageAsJson(json);
        return Task.CompletedTask;
    }

    public Task ExecuteAsync(DiagramCommand command, CancellationToken cancellationToken = default)
    {
        if (!_isReady) return Task.CompletedTask;

        // 符合原协议的 command 格式：{ type: "command", name: "xxx", value: yyy }
        var payload = new 
        { 
            type = "command", 
            name = command.CommandName, 
            value = command.Payload 
        };
        var json = JsonSerializer.Serialize(payload);
        
        _webView.CoreWebView2.PostWebMessageAsJson(json);
        return Task.CompletedTask;
    }

    public async Task<DiagramValidationResult> ValidateAsync(string mermaidCode, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_isReady)
            return new DiagramValidationResult(false, "图形编辑器尚未就绪，请等待加载完成后重试。");

        var requestId = Guid.NewGuid().ToString("N");
        var completion = new TaskCompletionSource<DiagramValidationResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        void OnValidationResult(object sender, DiagramMessageEventArgs args)
        {
            if (args.MessageType != "validationResult" ||
                !args.Payload.TryGetProperty("requestId", out var requestProperty) ||
                requestProperty.ValueKind != JsonValueKind.String || requestProperty.GetString() != requestId)
                return;

            var success = args.Payload.TryGetProperty("success", out var successProperty) && successProperty.ValueKind == JsonValueKind.True;
            var message = args.Payload.TryGetProperty("message", out var messageProperty) && messageProperty.ValueKind == JsonValueKind.String
                ? messageProperty.GetString() ?? "编译检查未返回详细信息。"
                : "编译检查未返回详细信息。";
            completion.TrySetResult(new DiagramValidationResult(success, message));
        }

        MessageReceived += OnValidationResult;
        try
        {
            await ExecuteAsync(new DiagramCommand("validateDiagram", new { requestId, code = mermaidCode ?? string.Empty }), cancellationToken);
            return await completion.Task.WaitAsync(TimeSpan.FromSeconds(30), cancellationToken);
        }
        catch (TimeoutException)
        {
            return new DiagramValidationResult(false, "编译检查超时，已停止后续操作。");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return new DiagramValidationResult(false, $"编译检查通信失败: {exception.Message}");
        }
        finally
        {
            MessageReceived -= OnValidationResult;
        }
    }

    private void CoreWebView2_WebMessageReceived(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs e)
    {
        try
        {
            // 解析由 JS 传回来的 JSON
            using var doc = JsonDocument.Parse(e.WebMessageAsJson);
            var rootElement = doc.RootElement.Clone(); // Clone 确保生命周期不随 using 结束
            var type = rootElement.GetProperty("type").GetString() ?? "unknown";

            // 抛出强类型事件供 ViewModel 或 UI 层订阅处理
            MessageReceived?.Invoke(this, new DiagramMessageEventArgs(type, rootElement));
        }
        catch (Exception ex)
        {
            // 处理异常情况，转为 error 类型的内部消息
            using var errorDoc = JsonDocument.Parse(JsonSerializer.Serialize(new { type = "error", message = $"通信解析失败: {ex.Message}" }));
            MessageReceived?.Invoke(this, new DiagramMessageEventArgs("error", errorDoc.RootElement.Clone()));
        }
    }
}