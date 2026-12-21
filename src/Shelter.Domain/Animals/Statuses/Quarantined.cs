namespace Shelter.Domain.Animals.Statuses;

/// <summary>
/// Status of an animal in quarantine.
/// </summary>
public class Quarantined : AnimalStatus
{
    /// <inheritdoc/>
    public override string GetName() => "Quarantined";

    /// <inheritdoc/>
    public override TransitionResult MarkAvailableForAdoption(Animal animal, string author)
        => TryMarkAvailableForAdoption(animal, author);

    /// <inheritdoc/>
    public override TransitionResult MarkAsDeceased(Animal animal, string author)
        => ChangeStatus(animal, new Deceased(), author);
}
