using System.Diagnostics.CodeAnalysis;
using Shelter.Domain.Animals.Statuses;

namespace Shelter.Domain.Animals;

/// <summary>
/// Animal registered in the shelter. Delegates status changes to its current <see cref="AnimalStatus"/>.
/// </summary>
public class Animal
{
    private string registrationNumber;
    private string name;
    private string species;
    private bool hasVeterinaryExam;
    private AnimalStatus status;
    private readonly List<StatusHistoryEntry> statusHistory = [];

    /// <summary>
    /// Registers a new animal with the <see cref="Admitted"/> status.
    /// </summary>
    /// <param name="registrationNumber">Registration number of the animal.</param>
    /// <param name="name">Name of the animal.</param>
    /// <param name="species">Species of the animal.</param>
    /// <param name="author">Person registering the animal.</param>
    public Animal(string registrationNumber, string name, string species, string author)
    {
        this.registrationNumber = registrationNumber;
        this.name = name;
        this.species = species;
        this.hasVeterinaryExam = false;

        SetStatus(new Admitted(), author);
    }

    internal bool HasVeterinaryExam => hasVeterinaryExam;

    /// <summary>
    /// Records that the animal has had a veterinary exam. Does not change its status.
    /// </summary>
    public void RegisterVeterinaryExam()
    {
        hasVeterinaryExam = true;
    }

    /// <summary>
    /// Puts the animal in quarantine.
    /// </summary>
    /// <param name="author">Person performing the operation.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public TransitionResult StartQuarantine(string author) => status.StartQuarantine(this, author);

    /// <summary>
    /// Makes the animal available for adoption. Requires a registered veterinary exam.
    /// </summary>
    /// <param name="author">Person performing the operation.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public TransitionResult MarkAvailableForAdoption(string author) => status.MarkAvailableForAdoption(this, author);

    /// <summary>
    /// Starts the adoption process of the animal.
    /// </summary>
    /// <param name="author">Person performing the operation.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public TransitionResult StartAdoption(string author) => status.StartAdoption(this, author);

    /// <summary>
    /// Withdraws the animal from the adoption process and makes it available for adoption again.
    /// </summary>
    /// <param name="author">Person performing the operation.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public TransitionResult RevertToAvailableForAdoption(string author) => status.RevertToAvailableForAdoption(this, author);

    /// <summary>
    /// Rejects the adoption application and makes the animal available for adoption again.
    /// </summary>
    /// <param name="author">Person performing the operation.</param>
    /// <param name="reason">Justification of the rejection. Cannot be empty or whitespace.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public TransitionResult RejectAdoption(string author, string reason) => status.RejectAdoption(this, author, reason);

    /// <summary>
    /// Registers handing the animal over to the adopter, which completes the adoption.
    /// </summary>
    /// <param name="author">Person performing the operation.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public TransitionResult RegisterHandover(string author) => status.RegisterHandover(this, author);

    /// <summary>
    /// Marks the animal as deceased.
    /// </summary>
    /// <param name="author">Person performing the operation.</param>
    /// <returns>Result telling whether the operation succeeded, with a message.</returns>
    public TransitionResult MarkAsDeceased(string author) => status.MarkAsDeceased(this, author);

    // MemberNotNull attribute so that IDE doesn't consider 'status' as null in the constructor.
    [MemberNotNull(nameof(status))]
    internal void SetStatus(AnimalStatus newStatus, string author, string? reason = null)
    {
        status = newStatus;
        statusHistory.Add(new StatusHistoryEntry(
            newStatus.GetName(),
            DateTimeOffset.Now,
            author,
            reason));
    }

    /// <summary>
    /// Gets the name of the current status.
    /// </summary>
    /// <returns>Name of the current status.</returns>
    public string GetStatusName() => status.GetName();

    /// <summary>
    /// Gets the history of status changes, from the oldest to the newest.
    /// </summary>
    /// <returns>Read-only list of history entries.</returns>
    public IReadOnlyList<StatusHistoryEntry> GetStatusHistory() => statusHistory.AsReadOnly();
}
