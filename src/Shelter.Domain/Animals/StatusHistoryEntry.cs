namespace Shelter.Domain.Animals;

public class StatusHistoryEntry(string statusName, DateTimeOffset changedAt, string author)
{
    public string StatusName { get; } = statusName;
    public DateTimeOffset ChangedAt { get; } = changedAt;
    public string Author { get; } = author;
}
