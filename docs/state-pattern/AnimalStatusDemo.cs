namespace ShelterDemo
{
    public record DemoStep(string Action, string Author, TransitionResult? Result, string StatusAfter);
    public record DemoReport(
        IReadOnlyList<DemoStep> Steps,
        IReadOnlyList<StatusHistoryEntry> History);

    public static class AnimalStatusDemo
    {
        public static DemoReport Run()
        {
            const string registrar = "anna.kowalska";
            const string vet = "dr.brzeczyszczykiewicz";
            const string adoptionClerk = "jan.nowak";

            var animal = new Animal("PL-001", "Reksio", "pies", registrar);
            var steps = new List<DemoStep>();

            void Do(string action, string author, Func<string, TransitionResult> operation)
            {
                var result = operation(author);
                steps.Add(new DemoStep(action, author, result, animal.GetStatusName()));
            }

            Do("MarkAvailableForAdoption (bez badania)", registrar, animal.MarkAvailableForAdoption);
            Do("StartQuarantine", vet, animal.StartQuarantine);
            animal.RegisterVeterinaryExam();
            steps.Add(new DemoStep("RegisterVeterinaryExam", vet, null, animal.GetStatusName()));
            Do("MarkAvailableForAdoption (po badaniu)", vet, animal.MarkAvailableForAdoption);
            Do("StartAdoption", adoptionClerk, animal.StartAdoption);
            Do("RevertToAvailableForAdoption", adoptionClerk, animal.RevertToAvailableForAdoption);
            Do("StartAdoption", adoptionClerk, animal.StartAdoption);
            Do("RegisterHandover", adoptionClerk, animal.RegisterHandover);
            Do("MarkAsDeceased (z Adopted)", registrar, animal.MarkAsDeceased);

            return new DemoReport(steps, animal.GetStatusHistory());
        }
    }
}

