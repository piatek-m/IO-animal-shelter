namespace Shelter.Domain.Animals;

/// <summary>
/// Single entry in the status history of an animal.
/// </summary>
/// <param name="statusName">Name of the status that was set.</param>
/// <param name="changedAt">Date and time of the change.</param>
/// <param name="author">Person who made the change.</param>
/// <param name="reason">Optional justification of the change.</param>
public class StatusHistoryEntry(string statusName, DateTimeOffset changedAt, string author, string? reason = null)
{
    /// <summary>
    /// Name of the status that was set.
    /// </summary>
    public string StatusName { get; } = statusName;
    /// <summary>
    /// Date and time of the change.
    /// </summary>
    public DateTimeOffset ChangedAt { get; } = changedAt;
    /// <summary>
    /// Person who made the change.
    /// </summary>
    public string Author { get; } = author;
    /// <summary>
    /// Justification of the change, or <see langword="null"/> if none was given.
    /// </summary>
    public string? Reason { get; } = reason;
}
