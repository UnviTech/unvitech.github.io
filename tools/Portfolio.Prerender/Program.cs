// Writes the rendered page into the published index.html, so the content shows before
// WebAssembly loads and search engines and link previews can read it.
// Usage: dotnet run --project tools/Portfolio.Prerender -- <published wwwroot>

using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Portfolio.Web;

const string Start = "<!--prerender:start-->";
const string End = "<!--prerender:end-->";
const string ManifestPrefix = "self.assetsManifest = ";

if (args is not [var root])
{
    Console.Error.WriteLine("Pass the published wwwroot folder as the only argument.");
    return 1;
}

await using var services = new ServiceCollection().AddLogging().BuildServiceProvider();
await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());
var body = await renderer.Dispatcher.InvokeAsync(async () =>
    (await renderer.RenderComponentAsync<App>()).ToHtmlString());

var indexPath = Path.Combine(root, "index.html");
var index = await File.ReadAllTextAsync(indexPath);
var from = index.IndexOf(Start, StringComparison.Ordinal);
var to = index.IndexOf(End, StringComparison.Ordinal);
if (from < 0 || to < from)
{
    Console.Error.WriteLine($"{indexPath} has no prerender markers.");
    return 1;
}

await File.WriteAllTextAsync(indexPath, index[..(from + Start.Length)] + body + index[to..]);

// The compressed copies hold the old page.
File.Delete(indexPath + ".br");
File.Delete(indexPath + ".gz");

// The service worker checks every file against this list, so index.html needs its new hash.
var manifestPath = Path.Combine(root, "service-worker-assets.js");
var script = (await File.ReadAllTextAsync(manifestPath)).Trim();
if (!script.StartsWith(ManifestPrefix, StringComparison.Ordinal))
{
    Console.Error.WriteLine($"{manifestPath} has an unexpected format.");
    return 1;
}

var manifest = JsonNode.Parse(script[ManifestPrefix.Length..].TrimEnd(';'))!;
var entry = manifest["assets"]!.AsArray().Single(asset => (string?)asset!["url"] == "index.html")!;
entry["hash"] = "sha256-" + Convert.ToBase64String(SHA256.HashData(await File.ReadAllBytesAsync(indexPath)));
await File.WriteAllTextAsync(manifestPath,
    ManifestPrefix + manifest.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + ";\n");
File.Delete(manifestPath + ".br");
File.Delete(manifestPath + ".gz");

Console.WriteLine($"Prerendered {body.Length:N0} characters into {indexPath}");
return 0;
