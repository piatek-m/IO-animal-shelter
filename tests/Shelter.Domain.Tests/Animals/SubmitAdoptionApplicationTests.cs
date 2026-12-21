using Shelter.Domain.Animals;
using Xunit;
namespace Shelter.Domain.Tests.Animals;

public class SubmitAdoptionApplicationTests
{
    [Fact]
    public void SubmittingApplication_ForAvailableAnimal_ChangesStatusToAdoptionInProgress()
    {
        // Arrange - warunek wstępny: zwierzę ma status "Do adopcji"
        const string employee = "pracownik";
        const string adopter = "adoptujacy";

        var animal = new Animal("SCH-2026-001", "Bonifacy", "Kot", employee);
        animal.RegisterVeterinaryExam();
        var preparation = animal.MarkAvailableForAdoption(employee);

        Assert.True(preparation.IsSuccessful, preparation.Message);
        Assert.Equal("AvailableForAdoption", animal.GetStatusName());

        // Act - kroki 4-6: wysłanie wniosku rozpoczyna adopcję
        var result = animal.StartAdoption(adopter);

        // Assert - krok 6: status "W trakcie adopcji"
        Assert.True(result.IsSuccessful, result.Message);
        Assert.Equal("AdoptionInProgress", animal.GetStatusName());

        // Historia zawiera cały przebieg i autora ostatniej zmiany
        var history = animal.GetStatusHistory();
        Assert.Equal(
            ["Admitted", "AvailableForAdoption", "AdoptionInProgress"],
            history.Select(entry => entry.StatusName));
        Assert.Equal(adopter, history[^1].Author);
    }
}
