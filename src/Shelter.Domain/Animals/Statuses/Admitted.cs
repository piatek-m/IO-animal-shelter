namespace Shelter.Domain.Animals.Statuses;

/// <summary>
/// Initial status of an animal admitted to the shelter.
/// </summary>
public class Admitted : AnimalStatus
{
    /// <inheritdoc/>
    public override string GetName() => "Admitted";

    /// <inheritdoc/>
    public override TransitionResult StartQuarantine(Animal animal, string author)
        => ChangeStatus(animal, new Quarantined(), author);

    /// <inheritdoc/>
    public override TransitionResult MarkAvailableForAdoption(Animal animal, string author)
        => TryMarkAvailableForAdoption(animal, author);

    /// <inheritdoc/>
    public override TransitionResult MarkAsDeceased(Animal animal, string author)
        => ChangeStatus(animal, new Deceased(), author);
}
