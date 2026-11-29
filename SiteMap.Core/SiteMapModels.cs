namespace SiteMap.Core.Models;

public enum BoothAvailabilityStatus
{
    Available,
    Busy
}

public enum ScanResult
{
    Started,            // new visit recorded, booth is now busy
    AlreadyInProgress,  // this visitor already scanned and the experience is still running
    AlreadyVisited,     // this visitor already completed this booth
    UnknownBooth
}

// Maps to a SQL table: Booths
public class BoothNode
{
    public string BoothCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Hall { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ExperienceMinutes { get; set; } = 5;   // later: loaded per booth from SQL
}

// Maps to a SQL table: BoothVisits (one row per visitor per booth)
public class BoothVisit
{
    public string VisitorId { get; set; } = string.Empty;
    public string BoothCode { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }
}

public record ScanOutcome(ScanResult Result, int RemainingSeconds, int ExperienceMinutes);

public class BoothMapStateDto
{
    public string BoothCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Hall { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ExperienceMinutes { get; set; }
    public BoothAvailabilityStatus Status { get; set; }
    public bool IsVisitedByCurrentUser { get; set; }
    public bool IsRecommended { get; set; }
    public int RemainingBusySeconds { get; set; }
}
