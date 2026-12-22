using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Shelter.Domain.Animals;

/// <summary>
/// Identification number of an animal's microchipp (US-12).
/// </summary>
public class ChipNumber
{
    /// <summary>
    /// Exact required number of digits in the chip number.
    /// </summary>
    public const int RequiredLength = 15;
    /// <summary>
    /// Gets the chip number as a string of digits.
    /// </summary>
    public string Value { get; }

    private ChipNumber(string value)
        => Value = value;

    /// <summary>
    /// Tries to create a chip number from the given text
    /// </summary>
    /// <param name="input">Text to validate; a valid chip number consists of 15 digits.</param>
    /// <param name="chipNumber"> The created chip number, or <see langword="null"/> if the input is invalid. </param>
    /// <returns> <see langword="true"/> if the chip number was created; otherwise, <see langword="false"/>. </returns>
    public static bool TryCreate(string? input, [NotNullWhen(true)] out ChipNumber? chipNumber)
    {
        if (input is { Length: RequiredLength } && input.All(char.IsAsciiDigit))
        {
            chipNumber = new ChipNumber(input);
            return true;
        }
        chipNumber = null;
        return false;
    }
}
