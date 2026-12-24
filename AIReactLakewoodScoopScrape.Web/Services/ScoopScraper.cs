using System.Globalization;
using System.Text.RegularExpressions;
using AngleSharp.Html.Parser;
using AIReactLakewoodScoopScrape.Web.Models;
using Microsoft.Extensions.Caching.Memory;

namespace AIReactLakewoodScoopScrape.Web.Services;

public class ScoopScraper(IHttpClientFactory clients, IMemoryCache cache, ILogger<ScoopScraper> logger)
{
    private const string HomeUrl = "https://thelakewoodscoop.com/";
    private const string JinaUrl = "https://r.jina.ai/" + HomeUrl;
    private const string CacheKey = "scoop-home";
    private readonly SemaphoreSlim gate = new(1, 1);

    public async Task<ScoopFeed> GetFeedAsync(bool refresh, CancellationToken cancellationToken)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            if (!refresh && cache.TryGetValue<ScoopFeed>(CacheKey, out var cached) && cached != null)
                return cached;

            using var client = clients.CreateClient("Jina");
            var html = await client.GetStringAsync(JinaUrl, cancellationToken);
            var articles = Parse(html);
            if (articles.Count == 0)
                throw new HttpRequestException("Jina returned no recognizable article blocks.");

            var feed = new ScoopFeed(articles, DateTimeOffset.UtcNow);
            cache.Set(CacheKey, feed, TimeSpan.FromMinutes(3));
            logger.LogInformation("Scraped {Count} Lakewood Scoop articles", articles.Count);
            return feed;
        }
        finally
        {
            gate.Release();
        }
    }

    public static IReadOnlyList<ScoopArticle> Parse(string html)
    {
        var document = new HtmlParser().ParseDocument(html);
        var articles = new List<ScoopArticle>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var block in document.QuerySelectorAll(".td_module_wrap"))
        {
            var link = block.QuerySelector(".td-module-title a");
            var url = ResolveUrl(link?.GetAttribute("href"), article: true);
            var title = Clean(link?.TextContent);
            if (url == null || string.IsNullOrEmpty(title) || !seen.Add(url))
                continue;

            var image = block.QuerySelector("[data-img-url]");
            var img = block.QuerySelector(".td-module-thumb img, .td-image-container img");
            var imageUrl = ResolveUrl(image?.GetAttribute("data-img-url"))
                ?? ResolveUrl(img?.GetAttribute("data-src"))
                ?? ResolveUrl(img?.GetAttribute("src"));
            var commentText = Clean(block.QuerySelector(".td-module-comments")?.TextContent);
            int? comments = int.TryParse(commentText?.Replace(",", ""), NumberStyles.None,
                CultureInfo.InvariantCulture, out var count) && count >= 0 ? count : null;
            var published = block.QuerySelector("time[datetime]")?.GetAttribute("datetime");
            articles.Add(new ScoopArticle(title, url, imageUrl,
                Clean(block.QuerySelector(".td-excerpt")?.TextContent), comments, published));
        }
        return articles;
    }

    private static string? Clean(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        return Regex.Replace(value, @"\s+", " ").Trim();
    }

    private static string? ResolveUrl(string? value, bool article = false)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            !Uri.TryCreate(new Uri(HomeUrl), value, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            return null;
        if (article && !uri.Host.Equals("thelakewoodscoop.com", StringComparison.OrdinalIgnoreCase)
            && !uri.Host.Equals("www.thelakewoodscoop.com", StringComparison.OrdinalIgnoreCase))
            return null;
        if (article && uri.AbsolutePath == "/") return null;
        return article ? new UriBuilder(uri) { Fragment = "" }.Uri.AbsoluteUri : uri.AbsoluteUri;
    }
}
