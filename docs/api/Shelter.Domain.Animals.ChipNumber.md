#### [Shelter\.Domain](README.md 'README')
### [Shelter\.Domain\.Animals](Shelter.Domain.Animals.md 'Shelter\.Domain\.Animals')

## ChipNumber Class

Identification number of an animal's microchip \(US\-12\)\.

```csharp
public class ChipNumber
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ChipNumber
### Fields

<a name='Shelter.Domain.Animals.ChipNumber.RequiredLength'></a>

## ChipNumber\.RequiredLength Field

Exact required number of digits in the chip number\.

```csharp
public const int RequiredLength = 15;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Properties

<a name='Shelter.Domain.Animals.ChipNumber.Value'></a>

## ChipNumber\.Value Property

Gets the chip number as a string of digits\.

```csharp
public string Value { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='Shelter.Domain.Animals.ChipNumber.TryCreate(string,Shelter.Domain.Animals.ChipNumber)'></a>

## ChipNumber\.TryCreate\(string, ChipNumber\) Method

Tries to create a chip number from the given text

```csharp
public static bool TryCreate(string? input, out Shelter.Domain.Animals.ChipNumber? chipNumber);
```
#### Parameters

<a name='Shelter.Domain.Animals.ChipNumber.TryCreate(string,Shelter.Domain.Animals.ChipNumber).input'></a>

`input` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Text to validate; a valid chip number consists of 15 digits\.

<a name='Shelter.Domain.Animals.ChipNumber.TryCreate(string,Shelter.Domain.Animals.ChipNumber).chipNumber'></a>

`chipNumber` [ChipNumber](Shelter.Domain.Animals.ChipNumber.md 'Shelter\.Domain\.Animals\.ChipNumber')

The created chip number, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') if the input is invalid\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if the chip number was created; otherwise, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.