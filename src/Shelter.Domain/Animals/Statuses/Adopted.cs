namespace Shelter.Domain.Animals.Statuses;

/// <summary>
/// Final status of an adopted animal. No further changes are allowed.
/// </summary>
public class Adopted : AnimalStatus
{
    /// <inheritdoc/>
    public override string GetName() => "Adopted";
}
