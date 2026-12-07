using ShelterDemo;

var report = AnimalStatusDemo.Run();
Console.WriteLine("Scenariusz");
foreach (var step in report.Steps)
{
    var outcome = step.Result is null
        ? "-"
        : step.Result.IsSuccessful ? "OK" : "ODRZUCONO";
    var message = step.Result?.Message ?? "";
    Console.WriteLine($"[{outcome}] {step.Action} ({step.Author}) -> {step.StatusAfter} {message}");
}

Console.WriteLine();
Console.WriteLine("Historia statusów");
foreach (var entry in report.History)
{
    Console.WriteLine($"{entry.ChangedAt:yyyy-MM-dd HH:mm:ss} | {entry.StatusName} | {entry.Author}");
}
