namespace Shelter.Domain.Animals.Statuses;

public class AdoptionInProgress : AnimalStatus
{
    public override string GetName() => "AdoptionInProgress";

    public override TransitionResult RevertToAvailableForAdoption(Animal animal, string author)
        => ChangeStatus(animal, new AvailableForAdoption(), author);

    public override TransitionResult RegisterHandover(Animal animal, string author)
        => ChangeStatus(animal, new Adopted(), author);

    public override TransitionResult MarkAsDeceased(Animal animal, string author)
        => ChangeStatus(animal, new Deceased(), author);
}
