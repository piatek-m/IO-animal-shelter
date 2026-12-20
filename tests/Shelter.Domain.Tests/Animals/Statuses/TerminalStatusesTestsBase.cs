using Shelter.Domain.Animals;
using Xunit;

namespace Shelter.Domain.Tests.Animals.Statuses;

public abstract class TerminalStatusesTestsBase
{
    protected abstract Animal CreateAnimal();

    public static TheoryData<string, Func<Animal, TransitionResult>> AllOperations => new()
    {
        { nameof(Animal.StartQuarantine),                a => a.StartQuarantine(AnimalBuilder.Author) },
        { nameof(Animal.MarkAvailableForAdoption),       a => a.MarkAvailableForAdoption(AnimalBuilder.Author) },
        { nameof(Animal.StartAdoption),                  a => a.StartAdoption(AnimalBuilder.Author) },
        { nameof(Animal.RevertToAvailableForAdoption),   a => a.RevertToAvailableForAdoption(AnimalBuilder.Author) },
        { nameof(Animal.RegisterHandover),               a => a.RegisterHandover(AnimalBuilder.Author) },
        { nameof(Animal.MarkAsDeceased),                 a => a.MarkAsDeceased(AnimalBuilder.Author) },
    };

    protected void AssertOperationIsRejected(string operationName, Func<Animal, TransitionResult> operation)
    {
        var animal = CreateAnimal();
        var expectedStatus = animal.GetStatusName();
        var historyCountBefore = animal.GetStatusHistory().Count;

        var result = operation(animal);

        Assert.False(result.IsSuccessful, $"{operationName} from {expectedStatus} should be rejected");
        Assert.Equal(expectedStatus, animal.GetStatusName());
        Assert.Equal(historyCountBefore, animal.GetStatusHistory().Count);
    }

}
