using SiteMap.Core.Models;

namespace SiteMap.Core.Services;

public interface ISiteMapService
{
    Task<ScanOutcome> RegisterScanAsync(string boothCode, string visitorId);
    Task<List<BoothMapStateDto>> GetMapStatusAsync(string visitorId, IEnumerable<string> userRoadmap);
}

public class SiteMapService : ISiteMapService
{
    private readonly IBoothRepository _repo;

    public SiteMapService(IBoothRepository repo) => _repo = repo;

    // Called ONLY when an NFC tag is scanned.
    public async Task<ScanOutcome> RegisterScanAsync(string boothCode, string visitorId)
    {
        var booth = await _repo.GetBoothAsync(boothCode);
        if (booth is null) return new ScanOutcome(ScanResult.UnknownBooth, 0, 0);

        var now = DateTime.UtcNow;
        var mine = (await _repo.GetVisitsByVisitorAsync(visitorId))
            .FirstOrDefault(v => v.BoothCode.Equals(booth.BoothCode, StringComparison.OrdinalIgnoreCase));

        if (mine is not null)
        {
            // Idempotent: re-tapping never restarts the timer or un-visits a booth.
            return mine.EndsAtUtc > now
                ? new ScanOutcome(ScanResult.AlreadyInProgress, (int)(mine.EndsAtUtc - now).TotalSeconds, booth.ExperienceMinutes)
                : new ScanOutcome(ScanResult.AlreadyVisited, 0, booth.ExperienceMinutes);
        }

        await _repo.AddVisitAsync(new BoothVisit
        {
            VisitorId = visitorId,
            BoothCode = booth.BoothCode,
            StartedAtUtc = now,
            EndsAtUtc = now.AddMinutes(booth.ExperienceMinutes)
        });
        return new ScanOutcome(ScanResult.Started, booth.ExperienceMinutes * 60, booth.ExperienceMinutes);
    }

    public async Task<List<BoothMapStateDto>> GetMapStatusAsync(string visitorId, IEnumerable<string> userRoadmap)
    {
        var now = DateTime.UtcNow;
        var roadmap = new HashSet<string>(userRoadmap, StringComparer.OrdinalIgnoreCase);

        var booths = await _repo.GetBoothsAsync();

        // Busy = ANY visitor's experience is still running at that booth (shared by everyone).
        var busyUntil = (await _repo.GetActiveVisitsAsync(now))
            .GroupBy(v => v.BoothCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Max(v => v.EndsAtUtc), StringComparer.OrdinalIgnoreCase);

        // Visited = THIS visitor's experience has finished (time elapsed). Personal to each visitor.
        var visited = new HashSet<string>(
            (await _repo.GetVisitsByVisitorAsync(visitorId)).Where(v => v.EndsAtUtc <= now).Select(v => v.BoothCode),
            StringComparer.OrdinalIgnoreCase);

        return booths.Select(b =>
        {
            var isBusy = busyUntil.TryGetValue(b.BoothCode, out var until);
            return new BoothMapStateDto
            {
                BoothCode = b.BoothCode,
                Name = b.Name,
                Hall = b.Hall,
                Description = b.Description,
                ExperienceMinutes = b.ExperienceMinutes,
                Status = isBusy ? BoothAvailabilityStatus.Busy : BoothAvailabilityStatus.Available,
                RemainingBusySeconds = isBusy ? (int)Math.Ceiling((until - now).TotalSeconds) : 0,
                IsVisitedByCurrentUser = visited.Contains(b.BoothCode),
                IsRecommended = roadmap.Contains(b.BoothCode)
            };
        }).ToList();
    }
}
