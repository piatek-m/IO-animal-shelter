namespace Shelter.Domain.Animals.Statuses;

/// <summary>
/// Status of an animal that can be adopted.
/// </summary>
public class AvailableForAdoption : AnimalStatus
{
    /// <inheritdoc/>
    public override string GetName() => "AvailableForAdoption";

    /// <inheritdoc/>
    public override TransitionResult StartQuarantine(Animal animal, string author)
        => ChangeStatus(animal, new Quarantined(), author);

    /// <inheritdoc/>
    public override TransitionResult StartAdoption(Animal animal, string author)
        => ChangeStatus(animal, new AdoptionInProgress(), author);

    /// <inheritdoc/>
    public override TransitionResult MarkAsDeceased(Animal animal, string author)
        => ChangeStatus(animal, new Deceased(), author);
}
