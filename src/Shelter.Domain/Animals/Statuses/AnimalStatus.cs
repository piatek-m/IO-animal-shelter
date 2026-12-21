namespace Shelter.Domain.Animals.Statuses;

/// <summary>
/// Base class of animal statuses (State pattern). Rejects every operation unless a derived status overrides it.
/// </summary>
public abstract class AnimalStatus
{
    /// <summary>
    /// Gets the name of the status.
    /// </summary>
    /// <returns>Name of the status.</returns>
    public abstract string GetName();

    /// <summary>
    /// Puts the animal in quarantine.
    /// </summary>
    /// <param name="animal">Animal whose status is being changed.</param>
    /// <param name="author">Person performing the operation.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public virtual TransitionResult StartQuarantine(Animal animal, string author)
        => RejectTransition(animal, "Quarantined");

    /// <summary>
    /// Makes the animal available for adoption. Requires a registered veterinary exam.
    /// </summary>
    /// <param name="animal">Animal whose status is being changed.</param>
    /// <param name="author">Person performing the operation.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public virtual TransitionResult MarkAvailableForAdoption(Animal animal, string author)
        => RejectTransition(animal, "AvailableForAdoption");

    /// <summary>
    /// Starts the adoption process of the animal.
    /// </summary>
    /// <param name="animal">Animal whose status is being changed.</param>
    /// <param name="author">Person performing the operation.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public virtual TransitionResult StartAdoption(Animal animal, string author)
        => RejectTransition(animal, "AdoptionInProgress");

    /// <summary>
    /// Withdraws the animal from the adoption process and makes it available for adoption again.
    /// </summary>
    /// <param name="animal">Animal whose status is being changed.</param>
    /// <param name="author">Person performing the operation.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public virtual TransitionResult RevertToAvailableForAdoption(Animal animal, string author)
        => RejectTransition(animal, "AvailableForAdoption");

    /// <summary>
    /// Rejects the adoption application and makes the animal available for adoption again.
    /// </summary>
    /// <param name="animal">Animal whose status is being changed.</param>
    /// <param name="author">Person performing the operation.</param>
    /// <param name="reason">Justification of the rejection. Cannot be empty or whitespace.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public virtual TransitionResult RejectAdoption(Animal animal, string author, string reason)
        => RejectTransition(animal, "AvailableForAdoption");

    /// <summary>
    /// Registers handing the animal over to the adopter, which completes the adoption.
    /// </summary>
    /// <param name="animal">Animal whose status is being changed.</param>
    /// <param name="author">Person performing the operation.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public virtual TransitionResult RegisterHandover(Animal animal, string author)
        => RejectTransition(animal, "Adopted");

    /// <summary>
    /// Marks the animal as deceased.
    /// </summary>
    /// <param name="animal">Animal whose status is being changed.</param>
    /// <param name="author">Person performing the operation.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public virtual TransitionResult MarkAsDeceased(Animal animal, string author)
        => RejectTransition(animal, "Deceased");

    /// <summary>
    /// Makes the animal available for adoption if it has had a veterinary exam; otherwise rejects the operation.
    /// </summary>
    /// <param name="animal">Animal whose status is being changed.</param>
    /// <param name="author">Person performing the operation.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    protected TransitionResult TryMarkAvailableForAdoption(Animal animal, string author)
    {
        if (!animal.HasVeterinaryExam)
        {
            return TransitionResult.Failure(
                "Zwierzę nie może zostać udostępnione do adopcji bez badania weterynaryjnego.");
        }

        return ChangeStatus(animal, new AvailableForAdoption(), author);
    }

    /// <summary>
    /// Sets a new status and records the change in the history.
    /// </summary>
    /// <param name="animal">Animal whose status is being changed.</param>
    /// <param name="newStatus">Status to set.</param>
    /// <param name="author">Person performing the operation.</param>
    /// <param name="reason">Optional justification of the change.</param>
    /// <returns>Successful result.</returns>
    protected TransitionResult ChangeStatus(Animal animal, AnimalStatus newStatus, string author, string? reason = null)
    {
        animal.SetStatus(newStatus, author, reason);
        return TransitionResult.Success($"Zmieniono status na: {newStatus.GetName()}.");
    }

    /// <summary>
    /// Rejects the transition without changing the status.
    /// </summary>
    /// <param name="animal">Animal whose status stays unchanged.</param>
    /// <param name="targetStatus">Name of the status that cannot be set.</param>
    /// <returns>Failed result.</returns>
    protected TransitionResult RejectTransition(Animal animal, string targetStatus)
    {
        return TransitionResult.Failure(
            $"Niedozwolone przejście ze statusu '{GetName()}' do '{targetStatus}'.");
    }
}
