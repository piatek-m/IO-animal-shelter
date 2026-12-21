namespace Shelter.Domain.Animals.Statuses;

public class AdoptionInProgress : AnimalStatus
{
    public override string GetName() => "AdoptionInProgress";

    public override TransitionResult RevertToAvailableForAdoption(Animal animal, string author)
        => ChangeStatus(animal, new AvailableForAdoption(), author);

    public override TransitionResult RejectAdoption(Animal animal, string author, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            return TransitionResult.Failure("Odrzucenie wniosku adopcyjnego wymaga uzasadnienia.");
        }

        var newStatus = new AvailableForAdoption();
        animal.SetStatus(newStatus, author, reason);
        return TransitionResult.Success($"Zmieniono status na: {newStatus.GetName()}.");
    }

    public override TransitionResult RegisterHandover(Animal animal, string author)
        => ChangeStatus(animal, new Adopted(), author);

    public override TransitionResult MarkAsDeceased(Animal animal, string author)
        => ChangeStatus(animal, new Deceased(), author);
}
