namespace AutoTracker.Api;

public record CarLogEntryDto(
    int Id,
    string Title,
    string? Vehicle,
    string? Category,
    DateOnly? EntryDate,
    decimal? TotalCost
);