using AIReactLakewoodScoopScrape.Web.Services;

const string html = """
    <div class="td_module_wrap">
      <h3 class="td-module-title"><a href="/news/first/"> A &amp; B </a></h3>
      <span data-img-url="https://cdn.example.com/photo.jpg"></span>
      <div class="td-excerpt"> A   short excerpt. </div>
      <span class="td-module-comments"><a>1,234</a></span>
      <time datetime="2026-12-23T12:00:00-05:00"></time>
    </div>
    <div class="td_module_wrap">
      <h3 class="td-module-title"><a href="/news/first/#comments">Duplicate</a></h3>
    </div>
    <div class="td_module_wrap">
      <h3 class="td-module-title"><a href="/news/second/">Second</a></h3>
      <img class="unused" src="https://example.com/unrelated.jpg">
      <span class="td-module-comments">0</span>
    </div>
    <div class="td_module_wrap">
      <h3 class="td-module-title"><a href="https://example.com/news/">External</a></h3>
    </div>
    <div class="td_module_wrap">
      <h3 class="td-module-title"><a href="/news/third/">Third</a></h3>
      <span data-img-url="javascript:alert(1)"></span>
      <span class="td-module-comments">unknown</span>
    </div>
    """;

var articles = ScoopScraper.Parse(html);
Check(articles.Count == 3, "Duplicates and external links are excluded");
Check(articles[0].Title == "A & B", "HTML entities are decoded");
Check(articles[0].Url == "https://thelakewoodscoop.com/news/first/", "Relative links are resolved");
Check(articles[0].ImageUrl == "https://cdn.example.com/photo.jpg", "Thumbnail is extracted");
Check(articles[0].Blurb == "A short excerpt.", "Excerpt whitespace is normalized");
Check(articles[0].CommentCount == 1234, "Comment counts support thousands separators");
Check(articles[0].PublishedAt != null, "Publication time is extracted");
Check(articles[1].CommentCount == 0 && articles[1].ImageUrl == null && articles[1].Blurb == null,
    "Missing fields remain optional and zero comments is preserved");
Check(articles[2].ImageUrl == null && articles[2].CommentCount == null,
    "Unsafe images and invalid counts are rejected");
Check(ScoopScraper.Parse("<html><body>No articles</body></html>").Count == 0, "Empty pages are handled");
Console.WriteLine("All parser checks passed.");

static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}
