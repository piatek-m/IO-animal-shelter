namespace Shelter.Domain.Animals.Statuses;

public class Quarantined : AnimalStatus
{
    public override string GetName() => "Quarantined";

    public override TransitionResult MarkAvailableForAdoption(Animal animal, string author)
        => TryMarkAvailableForAdoption(animal, author);

    public override TransitionResult MarkAsDeceased(Animal animal, string author)
        => ChangeStatus(animal, new Deceased(), author);
}
