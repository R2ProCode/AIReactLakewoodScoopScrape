using AIReactLakewoodScoopScrape.Web.Models;
using AIReactLakewoodScoopScrape.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIReactLakewoodScoopScrape.Web.Controllers;

[ApiController]
[Route("api/scoop")]
public class ScoopController(ScoopScraper scraper, ILogger<ScoopController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ScoopFeed>> Get([FromQuery] bool refresh = false, CancellationToken cancellationToken = default)
    {
        try
        {
            return Ok(await scraper.GetFeedAsync(refresh, cancellationToken));
        }
        catch (Exception ex) when (ex is HttpRequestException || ex is OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(ex, "Unable to retrieve the Lakewood Scoop feed");
            return Problem(statusCode: StatusCodes.Status502BadGateway,
                title: "The Lakewood Scoop feed is temporarily unavailable.");
        }
    }
}
