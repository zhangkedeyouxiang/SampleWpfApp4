using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using System.Windows;

namespace AutoSfcGenerator.Behaviors
{

    public static class WebViewBehavior
    {
        public static readonly DependencyProperty HtmlContentProperty =
            DependencyProperty.RegisterAttached(
                "HtmlContent",
                typeof(string),
                typeof(WebViewBehavior),
                new PropertyMetadata(null, OnHtmlContentChanged));

        public static string GetHtmlContent(DependencyObject obj)
        {
            return (string)obj.GetValue(HtmlContentProperty);
        }

        public static void SetHtmlContent(DependencyObject obj, string value)
        {
            obj.SetValue(HtmlContentProperty, value);
        }

        private static async void OnHtmlContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is WebView2 webView)
            {
                // 1. ensure CoreWebView2 has initialized
                if (webView.CoreWebView2 == null)
                {
                    await webView.EnsureCoreWebView2Async();
                    
                    // set virtual link
                    // Map the virtual domain name 'app.local' to the current program's running directory (bin/Debug/...)
                    // This way, WebView can access local files through https://app.local/mermaid.min.js.
                    webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                        "app.local", 
                        AppDomain.CurrentDomain.BaseDirectory, 
                        CoreWebView2HostResourceAccessKind.Allow);
                }

                var html = e.NewValue as string;
                if (!string.IsNullOrEmpty(html))
                {
                    webView.NavigateToString(html);
                }
                else
                {
                    webView.NavigateToString("<html><body></body></html>");
                }
            }
        }
    }
}