using Shelter.Domain.Animals;
using Xunit;

namespace Shelter.Domain.Tests.Animals;

// US-22: rejecting an adoption application requires a justification.
// Animal, authors and sequence of steps come from samples/Shelter.Demo/AnimalStatusDemo.cs
public class RejectAdoptionTests
{
    [Fact]
    public void RejectAdoption_FromAdoptionInProgress_RequiresReason()
    {
        // Arrange
        const string vet = "dr.brzeczyszczykiewicz";
        const string adoptionClerk = "jan.nowak";
        const string reason = "Brak odpowiednich warunków mieszkaniowych";

        var animal = new Animal("PL-001", "Reksio", "pies", "anna.kowalska");
        animal.StartQuarantine(vet);
        animal.RegisterVeterinaryExam();
        animal.MarkAvailableForAdoption(vet);
        animal.StartAdoption(adoptionClerk);

        // Act
        var withoutReason = animal.RejectAdoption(adoptionClerk, "");
        var statusAfterFailure = animal.GetStatusName();
        var withReason = animal.RejectAdoption(adoptionClerk, reason);

        // Assert
        Assert.False(withoutReason.IsSuccessful);
        Assert.Equal("AdoptionInProgress", statusAfterFailure);

        Assert.True(withReason.IsSuccessful);
        Assert.Equal("AvailableForAdoption", animal.GetStatusName());
        Assert.Equal(reason, animal.GetStatusHistory()[^1].Reason);
    }
}
