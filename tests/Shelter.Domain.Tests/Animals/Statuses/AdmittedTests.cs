using System.Diagnostics.Contracts;
using Shelter.Domain.Animals;
using Xunit;

namespace Shelter.Domain.Tests.Animals.Statuses;

public class AdmittedTests
{
    /* 
    Test names follow the template: 
        [TestedMethod]_[Condition]_[ExpectedOutcome] 

    Tests follow the structure
    */

    [Fact]
    public void StartQuarantine_FromAdmitted_ChangesStatusToQuarantined()
    {
        // Arrange
        var animal = AnimalBuilder.Admitted();

        // Act
        var result = animal.StartQuarantine(AnimalBuilder.Author);

        // Assert
        Assert.True(result.IsSuccessful);
        Assert.Equal("Quarantined", animal.GetStatusName());
    }

    [Fact]
    public void StartAdoption_FromAdmitted_IsRejected()
    {
        // Checking with an exam so that a rejection results from Status, not a lack of the exam
        var animal = AnimalBuilder.Admitted(withVeterinaryExam: true);
        var historyCountBefore = animal.GetStatusHistory().Count;

        var result = animal.StartAdoption(AnimalBuilder.Author);

        Assert.False(result.IsSuccessful);
        Assert.Equal("Admitted", animal.GetStatusName());
        Assert.Equal(historyCountBefore, animal.GetStatusHistory().Count);
    }

    [Fact]
    public void MarkAvailableForAdoption_FromAdmittedWithExam_ChangesStatus()
    {
        var animal = AnimalBuilder.Admitted(withVeterinaryExam: true);

        var result = animal.MarkAvailableForAdoption(AnimalBuilder.Author);

        Assert.True(result.IsSuccessful);
        Assert.Equal("AvailableForAdoption", animal.GetStatusName());
    }

    [Fact]
    public void MarkAvailableForAdoption_FromAdmittedWithoutExam_IsRejected()
    {
        var animal = AnimalBuilder.Admitted(withVeterinaryExam: false);
        var historyCountBefore = animal.GetStatusHistory().Count;

        var result = animal.MarkAvailableForAdoption(AnimalBuilder.Author);

        Assert.False(result.IsSuccessful);
        Assert.Equal("Admitted", animal.GetStatusName());
        Assert.Equal(historyCountBefore, animal.GetStatusHistory().Count);
    }

    [Fact]
    public void MarkAsDeceased_FromAdmitted_ChangesStatusToDeceased()
    {
        var animal = AnimalBuilder.Admitted();

        var result = animal.MarkAsDeceased(AnimalBuilder.Author);

        Assert.True(result.IsSuccessful);
        Assert.Equal("Deceased", animal.GetStatusName());
    }

    public static TheoryData<string, Func<Animal, TransitionResult>> UnsuppportedOperations => new()
    {
        {nameof(Animal.RevertToAvailableForAdoption),   a => a.RevertToAvailableForAdoption(AnimalBuilder.Author)},
        {nameof(Animal.RegisterHandover),               a => a.RegisterHandover(AnimalBuilder.Author)},
    };

    [Theory]
    [MemberData(nameof(UnsuppportedOperations))]
    public void UnsuppportedOperations_FromAdmitted_IsRejected(string operationName, Func<Animal, TransitionResult> operation)
    {
        var animal = AnimalBuilder.Admitted(withVeterinaryExam: true);
        var historyCountBefore = animal.GetStatusHistory().Count;

        var result = operation(animal);

        Assert.False(result.IsSuccessful, $"{operationName} should be rejected");
        Assert.Equal("Admitted", animal.GetStatusName());
        Assert.Equal(historyCountBefore, animal.GetStatusHistory().Count);
    }
}
