namespace ShelterDemo
{
    public class TransitionResult
    {
        public bool IsSuccessful { get; }
        public string Message { get; }

        private TransitionResult(bool isSuccessful, string message)
        {
            IsSuccessful = isSuccessful;
            Message = message;
        }

        public static TransitionResult Success(string message) => new(true, message);

        public static TransitionResult Failure(string message) => new(false, message);
    }

    public class StatusHistoryEntry(string statusName, DateTimeOffset changedAt, string author)
    {
        public string StatusName { get; } = statusName;
        public DateTimeOffset ChangedAt { get; } = changedAt;
        public string Author { get; } = author;
    }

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

        public TransitionResult RegisterHandover(string author) => status.RegisterHandover(this, author);

        public TransitionResult MarkAsDeceased(string author) => status.MarkAsDeceased(this, author);

        internal void SetStatus(AnimalStatus newStatus, string author)
        {
            status = newStatus;
            statusHistory.Add(new StatusHistoryEntry(
                newStatus.GetName(),
                DateTimeOffset.Now,
                author));
        }

        public string GetStatusName() => status.GetName();

        public IReadOnlyList<StatusHistoryEntry> GetStatusHistory() => statusHistory.AsReadOnly();
    }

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

        protected TransitionResult ChangeStatus(Animal animal, AnimalStatus newStatus, string author)
        {
            animal.SetStatus(newStatus, author);
            return TransitionResult.Success($"Zmieniono status na: {newStatus.GetName()}.");
        }

        protected TransitionResult RejectTransition(Animal animal, string targetStatus)
        {
            return TransitionResult.Failure(
                $"Niedozwolone przejście ze statusu '{GetName()}' do '{targetStatus}'.");
        }
    }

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

    public class Quarantined : AnimalStatus
    {
        public override string GetName() => "Quarantined";

        public override TransitionResult MarkAvailableForAdoption(Animal animal, string author)
            => TryMarkAvailableForAdoption(animal, author);

        public override TransitionResult MarkAsDeceased(Animal animal, string author)
            => ChangeStatus(animal, new Deceased(), author);
    }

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

    public class Adopted : AnimalStatus
    {
        public override string GetName() => "Adopted";
    }

    public class Deceased : AnimalStatus
    {
        public override string GetName() => "Deceased";
    }
}

