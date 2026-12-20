using Shelter.Domain.Animals;
using Xunit;

namespace Shelter.Domain.Tests;

internal static class AnimalBuilder
{
    public const string Author = "test-author";

    public static Animal Admitted(bool withVeterinaryExam = false)
    {
        var animal = new Animal("REG-001", "Cookie", "Dog", Author);
        if (withVeterinaryExam)
            animal.RegisterVeterinaryExam();
        return animal;
    }

    public static Animal Quarantined(bool withVeterinaryExam = false)
    {
        var animal = Admitted(withVeterinaryExam);
        EnsureSucceeded(animal.StartQuarantine(Author));
        return animal;
    }

    public static Animal AvailableForAdoption()
    {
        var animal = Admitted(withVeterinaryExam: true);
        EnsureSucceeded(animal.MarkAvailableForAdoption(Author));
        return animal;
    }

    public static Animal AdoptionInProgress()
    {
        var animal = AvailableForAdoption();
        EnsureSucceeded(animal.StartAdoption(Author));
        return animal;
    }

    public static Animal Adopted()
    {
        var animal = AdoptionInProgress();
        EnsureSucceeded(animal.RegisterHandover(Author));
        return animal;
    }

    public static Animal Deceased()
    {
        // Exam before Deceased - rejection in tests should be the effet of Status, not the lack of an exam
        var animal = Admitted(withVeterinaryExam: true);
        EnsureSucceeded(animal.MarkAsDeceased(Author));
        return animal;
    }

    // If Arrange fails, test should fail before actual Assert
    private static void EnsureSucceeded(TransitionResult result)
        => Assert.True(result.IsSuccessful, $"Arrange failed: {result.Message}");
}
