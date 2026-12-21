namespace Shelter.Domain.Animals.Statuses;

public abstract class AnimalStatus
{
    public abstract string GetName();

    public virtual TransitionResult StartQuarantine(Animal animal, string author)
        => RejectTransition(animal, "Quarantined");

    public virtual TransitionResult MarkAvailableForAdoption(Animal animal, string author)
        => RejectTransition(animal, "AvailableForAdoption");

    public virtual TransitionResult StartAdoption(Animal animal, string author)
        => RejectTransition(animal, "AdoptionInProgress");

    public virtual TransitionResult RevertToAvailableForAdoption(Animal animal, string author)
        => RejectTransition(animal, "AvailableForAdoption");

    public virtual TransitionResult RejectAdoption(Animal animal, string author, string reason)
        => RejectTransition(animal, "AvailableForAdoption");

    public virtual TransitionResult RegisterHandover(Animal animal, string author)
        => RejectTransition(animal, "Adopted");

    public virtual TransitionResult MarkAsDeceased(Animal animal, string author)
        => RejectTransition(animal, "Deceased");

    protected TransitionResult TryMarkAvailableForAdoption(Animal animal, string author)
    {
        if (!animal.HasVeterinaryExam)
        {
            return TransitionResult.Failure(
                "Zwierzę nie może zostać udostępnione do adopcji bez badania weterynaryjnego.");
        }

        return ChangeStatus(animal, new AvailableForAdoption(), author);
    }

    protected TransitionResult ChangeStatus(Animal animal, AnimalStatus newStatus, string author, string? reason = null)
    {
        animal.SetStatus(newStatus, author, reason);
        return TransitionResult.Success($"Zmieniono status na: {newStatus.GetName()}.");
    }

    protected TransitionResult RejectTransition(Animal animal, string targetStatus)
    {
        return TransitionResult.Failure(
            $"Niedozwolone przejście ze statusu '{GetName()}' do '{targetStatus}'.");
    }
}
