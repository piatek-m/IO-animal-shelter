namespace Shelter.Domain.Animals.Statuses;

/// <summary>
/// Final status of a deceased animal. No further changes are allowed.
/// </summary>
public class Deceased : AnimalStatus
{
    /// <inheritdoc/>
    public override string GetName() => "Deceased";
}
