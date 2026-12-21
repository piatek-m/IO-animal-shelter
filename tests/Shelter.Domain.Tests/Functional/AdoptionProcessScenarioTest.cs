using Shelter.Domain.Animals;
using Xunit;

namespace Shelter.Domain.Tests.Functional;

public class AdoptionProcessScenarioTests
{
    private const string Employee = "pracownik";
    private const string Adopter = "adoptujacy";

    [Fact]
    public void AdoptionProcess_FromAdmissionToHandover_CompletesAndClosesAnimal()
    {
        // Arrange
        var animal = new Animal("SCH-2026-001", "Bonifacy", "Kot", Employee);
        animal.RegisterVeterinaryExam();

        // Act - przebieg przypadku użycia "Obsługa procesu adopcyjnego"
        var available = animal.MarkAvailableForAdoption(Employee);
        var started = animal.StartAdoption(Adopter);
        var handover = animal.RegisterHandover(Employee);
        var secondAttempt = animal.StartAdoption(Adopter);

        // Assert
        Assert.True(available.IsSuccessful);
        Assert.True(started.IsSuccessful);
        Assert.True(handover.IsSuccessful);
        Assert.False(secondAttempt.IsSuccessful);
        Assert.Equal("Adopted", animal.GetStatusName());
        Assert.Equal(
            ["Admitted", "AvailableForAdoption", "AdoptionInProgress", "Adopted"],
            animal.GetStatusHistory().Select(e => e.StatusName));
    }
}