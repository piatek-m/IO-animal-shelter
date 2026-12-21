#### [Shelter\.Domain](README.md 'README')
### [Shelter\.Domain\.Animals](Shelter.Domain.Animals.md 'Shelter\.Domain\.Animals')

## Animal Class

Animal registered in the shelter\. Delegates status changes to its current [AnimalStatus](Shelter.Domain.Animals.Statuses.AnimalStatus.md 'Shelter\.Domain\.Animals\.Statuses\.AnimalStatus')\.

```csharp
public class Animal
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Animal
### Constructors

<a name='Shelter.Domain.Animals.Animal.Animal(string,string,string,string)'></a>

## Animal\(string, string, string, string\) Constructor

Registers a new animal with the [Admitted](Shelter.Domain.Animals.Statuses.Admitted.md 'Shelter\.Domain\.Animals\.Statuses\.Admitted') status\.

```csharp
public Animal(string registrationNumber, string name, string species, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Animal.Animal(string,string,string,string).registrationNumber'></a>

`registrationNumber` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Registration number of the animal\.

<a name='Shelter.Domain.Animals.Animal.Animal(string,string,string,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Name of the animal\.

<a name='Shelter.Domain.Animals.Animal.Animal(string,string,string,string).species'></a>

`species` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Species of the animal\.

<a name='Shelter.Domain.Animals.Animal.Animal(string,string,string,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person registering the animal\.
### Methods

<a name='Shelter.Domain.Animals.Animal.GetStatusHistory()'></a>

## Animal\.GetStatusHistory\(\) Method

Gets the history of status changes, from the oldest to the newest\.

```csharp
public System.Collections.Generic.IReadOnlyList<Shelter.Domain.Animals.StatusHistoryEntry> GetStatusHistory();
```

#### Returns
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[StatusHistoryEntry](Shelter.Domain.Animals.StatusHistoryEntry.md 'Shelter\.Domain\.Animals\.StatusHistoryEntry')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')  
Read\-only list of history entries\.

<a name='Shelter.Domain.Animals.Animal.GetStatusName()'></a>

## Animal\.GetStatusName\(\) Method

Gets the name of the current status\.

```csharp
public string GetStatusName();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
Name of the current status\.

<a name='Shelter.Domain.Animals.Animal.MarkAsDeceased(string)'></a>

## Animal\.MarkAsDeceased\(string\) Method

Marks the animal as deceased\.

```csharp
public Shelter.Domain.Animals.TransitionResult MarkAsDeceased(string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Animal.MarkAsDeceased(string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Animal.MarkAvailableForAdoption(string)'></a>

## Animal\.MarkAvailableForAdoption\(string\) Method

Makes the animal available for adoption\. Requires a registered veterinary exam\.

```csharp
public Shelter.Domain.Animals.TransitionResult MarkAvailableForAdoption(string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Animal.MarkAvailableForAdoption(string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Animal.RegisterHandover(string)'></a>

## Animal\.RegisterHandover\(string\) Method

Registers handing the animal over to the adopter, which completes the adoption\.

```csharp
public Shelter.Domain.Animals.TransitionResult RegisterHandover(string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Animal.RegisterHandover(string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Animal.RegisterVeterinaryExam()'></a>

## Animal\.RegisterVeterinaryExam\(\) Method

Records that the animal has had a veterinary exam\. Does not change its status\.

```csharp
public void RegisterVeterinaryExam();
```

<a name='Shelter.Domain.Animals.Animal.RejectAdoption(string,string)'></a>

## Animal\.RejectAdoption\(string, string\) Method

Rejects the adoption application and makes the animal available for adoption again\.

```csharp
public Shelter.Domain.Animals.TransitionResult RejectAdoption(string author, string reason);
```
#### Parameters

<a name='Shelter.Domain.Animals.Animal.RejectAdoption(string,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

<a name='Shelter.Domain.Animals.Animal.RejectAdoption(string,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Justification of the rejection\. Cannot be empty or whitespace\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Animal.RevertToAvailableForAdoption(string)'></a>

## Animal\.RevertToAvailableForAdoption\(string\) Method

Withdraws the animal from the adoption process and makes it available for adoption again\.

```csharp
public Shelter.Domain.Animals.TransitionResult RevertToAvailableForAdoption(string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Animal.RevertToAvailableForAdoption(string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Animal.StartAdoption(string)'></a>

## Animal\.StartAdoption\(string\) Method

Starts the adoption process of the animal\.

```csharp
public Shelter.Domain.Animals.TransitionResult StartAdoption(string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Animal.StartAdoption(string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Animal.StartQuarantine(string)'></a>

## Animal\.StartQuarantine\(string\) Method

Puts the animal in quarantine\.

```csharp
public Shelter.Domain.Animals.TransitionResult StartQuarantine(string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Animal.StartQuarantine(string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.