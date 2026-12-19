// Writes every page of the published site as a real HTML file, so search engines, link previews and
// AI assistants can read it without running the app. Also writes sitemap.xml.
// Usage: dotnet run --project tools/Prerender -- release/wwwroot
using System.Reflection;
using System.Security;
using System.Text.Json;
using System.Text.RegularExpressions;
using LGDevLabs.Web;
using LGDevLabs.Web.Components;
using LGDevLabs.Web.Data;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;

if (args is not [var root] || !File.Exists(Path.Combine(root, "index.html")))
{
    Console.Error.WriteLine("Give the folder that holds the published index.html, for example release/wwwroot");
    return 1;
}

var template = File.ReadAllText(Path.Combine(root, "index.html"));
if (!template.Contains("app-loading"))
{
    Console.Error.WriteLine("This folder already holds finished pages. Publish the site again first.");
    return 1;
}

// Every @page address in the site, so a new page needs no extra setup here.
var routes = typeof(App).Assembly.GetTypes()
    .SelectMany(t => t.GetCustomAttributes<RouteAttribute>())
    .Select(r => r.Template.Trim('/'))
    .Order(StringComparer.Ordinal)
    .ToList();

if (routes.FirstOrDefault(r => r.Contains('{')) is { } dynamicRoute)
{
    throw new InvalidOperationException($"\"{dynamicRoute}\" has a parameter. Teach this tool which addresses to write for it.");
}

var sitemap = new List<string>();
foreach (var route in routes)
{
    var (head, body) = await Render(route);
    File.WriteAllText(Path.Combine(root, route == "" ? "index.html" : $"{route}.html"), Page(head, body, StructuredData(route)));

    // Old addresses, such as /work, point to another page with their canonical link and stay out of the sitemap.
    var address = Seo.BaseUrl + route;
    if (head.Contains($"rel=\"canonical\" href=\"{address}\""))
    {
        sitemap.Add(address);
    }
    Console.WriteLine($"/{route}");
}

var missing = await Render("404");
File.WriteAllText(Path.Combine(root, "404.html"), Page(missing.Head, missing.Body, null));

File.WriteAllText(Path.Combine(root, "sitemap.xml"),
    "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">\n" +
    string.Concat(sitemap.Select(a => $"  <url><loc>{SecurityElement.Escape(a)}</loc></url>\n")) + "</urlset>\n");

// Compressed copies of the empty page would be served instead of the finished one by some hosts.
File.Delete(Path.Combine(root, "index.html.br"));
File.Delete(Path.Combine(root, "index.html.gz"));
return 0;

static async Task<(string Head, string Body)> Render(string route)
{
    var services = new ServiceCollection();
    services.AddLogging(l => l.AddConsole().SetMinimumLevel(LogLevel.Warning));
    services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
    services.AddSingleton<NavigationManager>(new FixedAddress(route));
    services.AddSingleton<IJSRuntime, NoBrowser>();
    services.AddSingleton<INavigationInterception, NoBrowser>();
    services.AddSingleton<IScrollToLocationHash, NoBrowser>();
    services.AddScoped<HttpClient>();
    services.AddSupplyValueFromQueryProvider();

    await using var provider = services.BuildServiceProvider();
    await using var renderer = new HtmlRenderer(provider, provider.GetRequiredService<ILoggerFactory>());
    return await renderer.Dispatcher.InvokeAsync(async () =>
    {
        var head = await renderer.RenderComponentAsync<HeadOutlet>();
        var body = await renderer.RenderComponentAsync<App>();
        return (head.ToHtmlString(), body.ToHtmlString());
    });
}

string Page(string head, string body, object? structuredData)
{
    // index.html removes everything marked data-static once the app has started and added its own copy.
    head = Regex.Replace(head, "<(meta|link) ", "<$1 data-static ");
    if (structuredData is not null)
    {
        head += $"\n    <script type=\"application/ld+json\">{JsonSerializer.Serialize(structuredData)}</script>";
    }

    // Until the app has started, the form can't send and anything typed would be lost.
    body = body.Replace("<form ", "<form inert ");

    var page = ReplaceBetween(template, "<!-- page head -->", "<!-- /page head -->", head);
    return ReplaceBetween(page, "<!-- page body -->", "<!-- /page body -->", body);
}

static string ReplaceBetween(string text, string start, string end, string content)
{
    var from = text.IndexOf(start, StringComparison.Ordinal);
    var to = text.IndexOf(end, StringComparison.Ordinal);
    if (from < 0 || to < from)
    {
        throw new InvalidOperationException($"index.html no longer has {start} and {end}.");
    }
    return text[..from] + content.Trim() + text[(to + end.Length)..];
}

// Only facts that are also visible on the page itself.
static object? StructuredData(string route) => route switch
{
    "services" => new Dictionary<string, object>
    {
        ["@context"] = "https://schema.org",
        ["@graph"] = SiteData.Services.Select(s => new Dictionary<string, object>
        {
            ["@type"] = "Service",
            ["name"] = s.Title,
            ["description"] = s.Summary,
            ["url"] = Seo.BaseUrl + "services",
            ["provider"] = new Dictionary<string, object> { ["@id"] = Seo.BaseUrl + "#organization" },
        }).ToList(),
    },
    "pricing" => new Dictionary<string, object>
    {
        ["@context"] = "https://schema.org",
        ["@type"] = "FAQPage",
        ["mainEntity"] = SiteData.Faqs.Select(f => new Dictionary<string, object>
        {
            ["@type"] = "Question",
            ["name"] = f.Question,
            ["acceptedAnswer"] = new Dictionary<string, object> { ["@type"] = "Answer", ["text"] = f.Answer },
        }).ToList(),
    },
    _ => null,
};

sealed class FixedAddress : NavigationManager
{
    public FixedAddress(string route) => Initialize(Seo.BaseUrl, Seo.BaseUrl + route);
}

/// <summary>Stands in for the browser. Rendering to HTML never calls JavaScript.</summary>
sealed class NoBrowser : IJSRuntime, INavigationInterception, IScrollToLocationHash
{
    public ValueTask<T> InvokeAsync<T>(string identifier, object?[]? args) => throw new InvalidOperationException(identifier);
    public ValueTask<T> InvokeAsync<T>(string identifier, CancellationToken token, object?[]? args) => throw new InvalidOperationException(identifier);
    public Task EnableNavigationInterceptionAsync() => Task.CompletedTask;
    public Task RefreshScrollPositionForHash(string locationAbsolute) => Task.CompletedTask;
}
