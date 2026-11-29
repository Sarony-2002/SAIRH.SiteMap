using Microsoft.AspNetCore.Mvc;
using SiteMap.Core.Services;

namespace SiteMap.ApiTester.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MapController : ControllerBase
{
    private const string VisitorCookie = "sairh_vid";
    private readonly ISiteMapService _siteMapService;

    public MapController(ISiteMapService siteMapService) => _siteMapService = siteMapService;

    // Read-only: the map only ever displays state.
    [HttpGet("status")]
    public async Task<IActionResult> GetStatus()
    {
        var visitorId = GetOrCreateVisitorId();
        var mockRoadmap = new List<string> { "R6", "R12", "R18", "R24", "S15" }; // TODO: load from DB per visitor
        return Ok(await _siteMapService.GetMapStatusAsync(visitorId, mockRoadmap));
    }

    // The ONLY way a booth changes state: the page opened by an NFC tag calls this.
    [HttpPost("scan")]
    public async Task<IActionResult> RecordScan([FromQuery] string boothCode)
    {
        var visitorId = GetOrCreateVisitorId();
        var outcome = await _siteMapService.RegisterScanAsync(boothCode, visitorId);
        return Ok(new
        {
            boothCode,
            result = outcome.Result.ToString(),
            remainingSeconds = outcome.RemainingSeconds,
            experienceMinutes = outcome.ExperienceMinutes
        });
    }

    // Temporary anonymous identity. When integrated with the summit site, replace with the logged-in user's ID.
    private string GetOrCreateVisitorId()
    {
        if (Request.Cookies.TryGetValue(VisitorCookie, out var id) && Guid.TryParse(id, out _))
            return id;

        id = Guid.NewGuid().ToString("N");
        Response.Cookies.Append(VisitorCookie, id, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,   // Lax so the cookie is sent when an NFC tap opens the URL
            MaxAge = TimeSpan.FromDays(30),
            IsEssential = true
        });
        return id;
    }
}
