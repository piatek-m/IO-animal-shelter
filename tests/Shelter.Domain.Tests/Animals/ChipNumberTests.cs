using Shelter.Domain.Animals;

namespace Shelter.Domain.Tests.Animals;

public class ChipNumberTests
{
    [Fact]
    public void TryCreate_FifteenDigits_IsAccepted()
    {
        // Arrange
        const string input = "123456789012345";

        // Act
        var success = ChipNumber.TryCreate(input, out var chipNumber);

        // Assert
        Assert.True(success);
        Assert.Equal(input, chipNumber?.Value);
    }


    [Theory]
    [InlineData("12345678901234")]      // 14 digits
    [InlineData("1234567890123456")]    // 16 digits
    public void TryCreate_WrongLength_IsRejected(string input)
    {
        // Arrange: input data in InlineData

        // Act
        var success = ChipNumber.TryCreate(input, out _);

        // Assert
        Assert.False(success);
    }
}
