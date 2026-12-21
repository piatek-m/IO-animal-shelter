namespace Shelter.Domain.Animals;

public class StatusHistoryEntry(string statusName, DateTimeOffset changedAt, string author, string? reason = null)
{
    public string StatusName { get; } = statusName;
    public DateTimeOffset ChangedAt { get; } = changedAt;
    public string Author { get; } = author;
    public string? Reason { get; } = reason;
}
