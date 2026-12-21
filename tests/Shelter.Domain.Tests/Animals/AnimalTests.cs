using System.IO.Pipelines;
using Shelter.Domain.Animals;
using Xunit;

namespace Shelter.Domain.Tests.Animals;

public class AnimalTests
{
    private const string DefaultAuthor = "Marcin";
    private static Animal CreateAnimal()
        => new("REG-002", "Nela", "Cat", DefaultAuthor);


    [Fact]
    public void Constructor_NewAnimal_HasAdmittedStatus()
    {
        // Arrange, Act (testing the constructor)
        var animal = CreateAnimal();

        // Assert
        var status = animal.GetStatusName();
        Assert.Equal("Admitted", status);
    }

    [Fact]
    public void Constructor_NewAnimal_RecordsInitialHistoryEntry()
    {
        // Arrange, Act (testing the constructor)
        var animal = CreateAnimal();

        // Assert
        var history = animal.GetStatusHistory();
        Assert.Single(history);
    }

    [Fact]
    public void GetStatusHistory_AfterTwoTransitions_ReturnsEntriesInOrder()
    {
        // Arrange
        var animal = CreateAnimal();
        animal.RegisterVeterinaryExam();
        animal.MarkAvailableForAdoption("marcinek");
        animal.StartAdoption("Pan-Marcin");

        // Act
        var history = animal.GetStatusHistory();

        // Assert
        Assert.Equal(["Admitted", "AvailableForAdoption", "AdoptionInProgress"], history.Select(e => e.StatusName));
        Assert.Equal([DefaultAuthor, "marcinek", "Pan-Marcin"], history.Select(e => e.Author));
    }

    [Fact]
    public void RegisterVeterinaryExam_Called_DoesNotChangeStatusOrHistory()
    {
        // Arrange
        var animal = CreateAnimal();
        animal.StartQuarantine(DefaultAuthor);
        var historyCountBefore = animal.GetStatusHistory().Count;

        // Act
        animal.RegisterVeterinaryExam();

        // Assert
        Assert.Equal(historyCountBefore, animal.GetStatusHistory().Count);
        Assert.Equal("Quarantined", animal.GetStatusName());
    }
}
