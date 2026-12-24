namespace AIReactLakewoodScoopScrape.Web.Models;

public record ScoopArticle(
    string Title,
    string Url,
    string? ImageUrl,
    string? Blurb,
    int? CommentCount,
    string? PublishedAt);

public record ScoopFeed(IReadOnlyList<ScoopArticle> Articles, DateTimeOffset FetchedAt);
