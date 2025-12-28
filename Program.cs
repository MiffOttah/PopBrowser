// Copyright (C) 2025 Miff <https://miffthefox.info/>
//
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.

using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using SharpWebview;
using SharpWebview.Content;

// TODO: More extensive command line parser
string target = args.Length > 0 ? args[0] : Environment.CurrentDirectory;
Uri targetUri;

try
{
    targetUri = new Uri(target);
}
catch (UriFormatException)
{
    if (Directory.Exists(target))
    {
        targetUri = new Uri(Path.GetFullPath(target));
    }
    else
    {
        Console.Error.WriteLine("PopBrowser: Provide a valid URI on the command line.");
        return 1;
    }
}

using var webView = new Webview(debug: true, interceptExternalLinks: true);
webView.SetTitle($"PopBrowser - {targetUri}"); // TODO: somehow extricate the document title from the WebView
webView.SetSize(1366, 768, WebviewHint.None); // TODO: allow setting size on command line

WebApplication? localHostWebApplication = null;

switch (targetUri.Scheme)
{
    case "http":
    case "https":
        webView.Navigate(new UrlContent(targetUri.ToString()));
        break;

    case "file" when !Directory.Exists(targetUri.LocalPath):
        Console.Error.WriteLine("PopBrowser: Directory '{0}' does not exist.", targetUri.LocalPath);
        return 3;

    case "file":
        {
            var localHostBuilder = WebApplication.CreateBuilder();
            localHostBuilder.WebHost.UseKestrel(opt => opt.Listen(IPAddress.Loopback, 0));
            localHostWebApplication = localHostBuilder.Build();

            localHostWebApplication.UseFileServer(new FileServerOptions
            {
                FileProvider = new PhysicalFileProvider(targetUri.LocalPath),
                RequestPath = "",
                EnableDefaultFiles = true,
                EnableDirectoryBrowsing = true
            });
            localHostWebApplication.Start();
            webView.Navigate(new UrlContent(localHostWebApplication.Urls.First()));
        }
        break;

    default:
        Console.Error.WriteLine("PopBrowser: Unsuppored URL scheme '{0}'", targetUri.Scheme);
        return 2;
}

webView.Run();
await (localHostWebApplication?.StopAsync() ?? Task.CompletedTask);

return 0;



