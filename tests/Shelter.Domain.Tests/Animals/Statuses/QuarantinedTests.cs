using Shelter.Domain.Animals;
using Xunit;

namespace Shelter.Domain.Tests.Animals.Statuses;

public class QuarantinedTests
{
    [Fact]
    public void MarkAvailableForAdoption_FromQuarantinedWithExam_ChangesStatus()
    {
        var animal = AnimalBuilder.Quarantined(withVeterinaryExam: true);

        var result = animal.MarkAvailableForAdoption(AnimalBuilder.Author);

        Assert.True(result.IsSuccessful);
        Assert.Equal("AvailableForAdoption", animal.GetStatusName());
    }

    [Fact]
    public void MarkAvailableForAdoption_FromQuarantinedWithoutExam_IsRejected()
    {
        var animal = AnimalBuilder.Quarantined(withVeterinaryExam: false);
        var historyCountBefore = animal.GetStatusHistory().Count;

        var result = animal.MarkAvailableForAdoption(AnimalBuilder.Author);

        Assert.False(result.IsSuccessful);
        Assert.Equal("Quarantined", animal.GetStatusName());
        Assert.Equal(historyCountBefore, animal.GetStatusHistory().Count);
    }

    [Fact]
    public void MarkAsDeceased_FromQuarantined_ChangesStatusToDeceased()
    {
        var animal = AnimalBuilder.Quarantined();

        var result = animal.MarkAsDeceased(AnimalBuilder.Author);

        Assert.True(result.IsSuccessful);
        Assert.Equal("Deceased", animal.GetStatusName());
    }

    [Fact]
    public void StartAdoption_FromQuarantined_IsRejected()
    {
        var animal = AnimalBuilder.Quarantined(withVeterinaryExam: true);
        var historyCountBefore = animal.GetStatusHistory().Count;

        var result = animal.StartAdoption(AnimalBuilder.Author);

        Assert.False(result.IsSuccessful);
        Assert.Equal("Quarantined", animal.GetStatusName());
        Assert.Equal(historyCountBefore, animal.GetStatusHistory().Count);
    }

    public static TheoryData<string, Func<Animal, TransitionResult>> UnsupportedOperations => new()
    {
        {nameof(Animal.StartQuarantine),                a => a.StartQuarantine(AnimalBuilder.Author)},
        {nameof(Animal.RevertToAvailableForAdoption),   a => a.RevertToAvailableForAdoption(AnimalBuilder.Author)},
        {nameof(Animal.RegisterHandover),               a => a.RegisterHandover(AnimalBuilder.Author)},
    };

    [Theory]
    [MemberData(nameof(UnsupportedOperations))]
    public void UnsupportedOperations_FromQuarantined_IsRejected(string operationName, Func<Animal, TransitionResult> operation)
    {
        var animal = AnimalBuilder.Quarantined(withVeterinaryExam: true);
        var historyCountBefore = animal.GetStatusHistory().Count;

        var result = operation(animal);

        Assert.False(result.IsSuccessful, $"{operationName} should be rejected");
        Assert.Equal("Quarantined", animal.GetStatusName());
        Assert.Equal(historyCountBefore, animal.GetStatusHistory().Count);
    }
}
