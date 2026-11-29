using SiteMap.Core.Models;

namespace SiteMap.Core.Services;

/// <summary>
/// Data access boundary. Today: in-memory. Later: implement this with SQL
/// (EF Core / Dapper) and swap the DI registration. Nothing else changes.
/// </summary>
public interface IBoothRepository
{
    Task<IReadOnlyList<BoothNode>> GetBoothsAsync();
    Task<BoothNode?> GetBoothAsync(string boothCode);
    Task<IReadOnlyList<BoothVisit>> GetVisitsByVisitorAsync(string visitorId);
    Task<IReadOnlyList<BoothVisit>> GetActiveVisitsAsync(DateTime nowUtc);   // EndsAtUtc > now
    Task AddVisitAsync(BoothVisit visit);
}

public class InMemoryBoothRepository : IBoothRepository
{
    private readonly Dictionary<string, BoothNode> _booths = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<BoothVisit> _visits = new();
    private readonly object _lock = new();

    public InMemoryBoothRepository()
    {
        for (int i = 1; i <= 30; i++)
        {
            var code = $"R{i}";
            _booths[code] = new BoothNode
            {
                BoothCode = code,
                Name = $"Research Display {code}",
                Hall = "Research Screen Hall",
                Description = "AI & Digital Technology, Research & Education, Innovations in Machine Learning and Computer Vision.",
                ExperienceMinutes = 5
            };
        }
        for (int i = 1; i <= 15; i++)
        {
            var code = $"S{i}";
            _booths[code] = new BoothNode
            {
                BoothCode = code,
                Name = $"Sponsor Booth {code}",
                Hall = "Sponsor Hall",
                Description = "Meet our sponsor and explore their products, services and opportunities.",
                ExperienceMinutes = 5
            };
        }
    }

    public Task<IReadOnlyList<BoothNode>> GetBoothsAsync()
        => Task.FromResult<IReadOnlyList<BoothNode>>(_booths.Values.ToList());

    public Task<BoothNode?> GetBoothAsync(string boothCode)
        => Task.FromResult(_booths.TryGetValue(boothCode, out var b) ? b : null);

    public Task<IReadOnlyList<BoothVisit>> GetVisitsByVisitorAsync(string visitorId)
    {
        lock (_lock)
            return Task.FromResult<IReadOnlyList<BoothVisit>>(_visits.Where(v => v.VisitorId == visitorId).ToList());
    }

    public Task<IReadOnlyList<BoothVisit>> GetActiveVisitsAsync(DateTime nowUtc)
    {
        lock (_lock)
            return Task.FromResult<IReadOnlyList<BoothVisit>>(_visits.Where(v => v.EndsAtUtc > nowUtc).ToList());
    }

    public Task AddVisitAsync(BoothVisit visit)
    {
        lock (_lock) _visits.Add(visit);
        return Task.CompletedTask;
    }
}
