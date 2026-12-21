#### [Shelter\.Domain](README.md 'README')
### [Shelter\.Domain\.Animals\.Statuses](Shelter.Domain.Animals.Statuses.md 'Shelter\.Domain\.Animals\.Statuses')

## Quarantined Class

Status of an animal in quarantine\.

```csharp
public class Quarantined : Shelter.Domain.Animals.Statuses.AnimalStatus
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [AnimalStatus](Shelter.Domain.Animals.Statuses.AnimalStatus.md 'Shelter\.Domain\.Animals\.Statuses\.AnimalStatus') → Quarantined
### Methods

<a name='Shelter.Domain.Animals.Statuses.Quarantined.GetName()'></a>

## Quarantined\.GetName\(\) Method

Gets the name of the status\.

```csharp
public override string GetName();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
Name of the status\.

<a name='Shelter.Domain.Animals.Statuses.Quarantined.MarkAsDeceased(Shelter.Domain.Animals.Animal,string)'></a>

## Quarantined\.MarkAsDeceased\(Animal, string\) Method

Marks the animal as deceased\.

```csharp
public override Shelter.Domain.Animals.TransitionResult MarkAsDeceased(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.Quarantined.MarkAsDeceased(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.Quarantined.MarkAsDeceased(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Statuses.Quarantined.MarkAvailableForAdoption(Shelter.Domain.Animals.Animal,string)'></a>

## Quarantined\.MarkAvailableForAdoption\(Animal, string\) Method

Makes the animal available for adoption\. Requires a registered veterinary exam\.

```csharp
public override Shelter.Domain.Animals.TransitionResult MarkAvailableForAdoption(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.Quarantined.MarkAvailableForAdoption(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.Quarantined.MarkAvailableForAdoption(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.