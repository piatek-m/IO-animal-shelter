namespace Shelter.Domain.Animals.Statuses;

#pragma warning restore format
public class AvailableForAdoption : AnimalStatus
{
    public override string GetName() => "AvailableForAdoption";

    public override TransitionResult StartQuarantine(Animal animal, string author)
        => ChangeStatus(animal, new Quarantined(), author);

    public override TransitionResult StartAdoption(Animal animal, string author)
        => ChangeStatus(animal, new AdoptionInProgress(), author);

    public override TransitionResult MarkAsDeceased(Animal animal, string author)
        => ChangeStatus(animal, new Deceased(), author);
}
