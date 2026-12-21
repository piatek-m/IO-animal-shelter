namespace Shelter.Domain.Animals.Statuses;

/// <summary>
/// Status of an animal with an adoption process in progress.
/// </summary>
public class AdoptionInProgress : AnimalStatus
{
    /// <inheritdoc/>
    public override string GetName() => "AdoptionInProgress";

    /// <inheritdoc/>
    public override TransitionResult RevertToAvailableForAdoption(Animal animal, string author)
        => ChangeStatus(animal, new AvailableForAdoption(), author);

    /// <inheritdoc/>
    public override TransitionResult RejectAdoption(Animal animal, string author, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            return TransitionResult.Failure("Odrzucenie wniosku adopcyjnego wymaga uzasadnienia.");
        }

        return ChangeStatus(animal, new AvailableForAdoption(), author, reason);
    }

    /// <inheritdoc/>
    public override TransitionResult RegisterHandover(Animal animal, string author)
        => ChangeStatus(animal, new Adopted(), author);

    /// <inheritdoc/>
    public override TransitionResult MarkAsDeceased(Animal animal, string author)
        => ChangeStatus(animal, new Deceased(), author);
}
