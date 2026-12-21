using System.Diagnostics.CodeAnalysis;
using Shelter.Domain.Animals.Statuses;

namespace Shelter.Domain.Animals;

public class Animal
{
    private string registrationNumber;
    private string name;
    private string species;
    private bool hasVeterinaryExam;
    private AnimalStatus status;
    private readonly List<StatusHistoryEntry> statusHistory = [];

    public Animal(string registrationNumber, string name, string species, string author)
    {
        this.registrationNumber = registrationNumber;
        this.name = name;
        this.species = species;
        this.hasVeterinaryExam = false;

        SetStatus(new Admitted(), author);
    }

    internal bool HasVeterinaryExam => hasVeterinaryExam;

    public void RegisterVeterinaryExam()
    {
        hasVeterinaryExam = true;
    }

    public TransitionResult StartQuarantine(string author) => status.StartQuarantine(this, author);

    public TransitionResult MarkAvailableForAdoption(string author) => status.MarkAvailableForAdoption(this, author);

    public TransitionResult StartAdoption(string author) => status.StartAdoption(this, author);

    public TransitionResult RevertToAvailableForAdoption(string author) => status.RevertToAvailableForAdoption(this, author);

    public TransitionResult RejectAdoption(string author, string reason) => status.RejectAdoption(this, author, reason);

    public TransitionResult RegisterHandover(string author) => status.RegisterHandover(this, author);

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

    public string GetStatusName() => status.GetName();

    public IReadOnlyList<StatusHistoryEntry> GetStatusHistory() => statusHistory.AsReadOnly();
}
