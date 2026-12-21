using System.ComponentModel.DataAnnotations;

namespace Shelter.Domain.Animals;

/// <summary>
/// Identification number of an animal's microchipp (US-12).
/// </summary>
public class ChipNumber
{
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
    /// <returns> <see langword="true"/> if the chip number was created; otherwise, <see langoword="false"/>. </returns>
    public static bool TryCreate(string? input, out ChipNumber? chipNumber)
    {
        if (input is null)
        {
            chipNumber = null;
            return false;
        }
        if (input.Length != 15 || !input.All(char.IsAsciiDigit))
        {
            chipNumber = null;
            return false;
        }

        chipNumber = new ChipNumber(input);
        return true;
    }
}
