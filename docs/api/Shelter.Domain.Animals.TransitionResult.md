#### [Shelter\.Domain](README.md 'README')
### [Shelter\.Domain\.Animals](Shelter.Domain.Animals.md 'Shelter\.Domain\.Animals')

## TransitionResult Class

Result of an attempt to change the status of an animal\.

```csharp
public class TransitionResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → TransitionResult
### Properties

<a name='Shelter.Domain.Animals.TransitionResult.IsSuccessful'></a>

## TransitionResult\.IsSuccessful Property

Whether the status was changed\.

```csharp
public bool IsSuccessful { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='Shelter.Domain.Animals.TransitionResult.Message'></a>

## TransitionResult\.Message Property

Message describing the outcome\.

```csharp
public string Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='Shelter.Domain.Animals.TransitionResult.Failure(string)'></a>

## TransitionResult\.Failure\(string\) Method

Creates a failed result\.

```csharp
public static Shelter.Domain.Animals.TransitionResult Failure(string message);
```
#### Parameters

<a name='Shelter.Domain.Animals.TransitionResult.Failure(string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Reason why the operation was rejected\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Failed result\.

<a name='Shelter.Domain.Animals.TransitionResult.Success(string)'></a>

## TransitionResult\.Success\(string\) Method

Creates a successful result\.

```csharp
public static Shelter.Domain.Animals.TransitionResult Success(string message);
```
#### Parameters

<a name='Shelter.Domain.Animals.TransitionResult.Success(string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Message describing the outcome\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Successful result\.