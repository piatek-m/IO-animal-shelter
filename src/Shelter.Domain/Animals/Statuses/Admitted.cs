namespace Shelter.Domain.Animals.Statuses;

public class Admitted : AnimalStatus
{
    public override string GetName() => "Admitted";

    public override TransitionResult StartQuarantine(Animal animal, string author)
        => ChangeStatus(animal, new Quarantined(), author);

    public override TransitionResult MarkAvailableForAdoption(Animal animal, string author)
        => TryMarkAvailableForAdoption(animal, author);

    public override TransitionResult MarkAsDeceased(Animal animal, string author)
        => ChangeStatus(animal, new Deceased(), author);
}
