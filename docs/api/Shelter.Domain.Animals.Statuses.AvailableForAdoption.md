#### [Shelter\.Domain](README.md 'README')
### [Shelter\.Domain\.Animals\.Statuses](Shelter.Domain.Animals.Statuses.md 'Shelter\.Domain\.Animals\.Statuses')

## AvailableForAdoption Class

Status of an animal that can be adopted\.

```csharp
public class AvailableForAdoption : Shelter.Domain.Animals.Statuses.AnimalStatus
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [AnimalStatus](Shelter.Domain.Animals.Statuses.AnimalStatus.md 'Shelter\.Domain\.Animals\.Statuses\.AnimalStatus') → AvailableForAdoption
### Methods

<a name='Shelter.Domain.Animals.Statuses.AvailableForAdoption.GetName()'></a>

## AvailableForAdoption\.GetName\(\) Method

Gets the name of the status\.

```csharp
public override string GetName();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
Name of the status\.

<a name='Shelter.Domain.Animals.Statuses.AvailableForAdoption.MarkAsDeceased(Shelter.Domain.Animals.Animal,string)'></a>

## AvailableForAdoption\.MarkAsDeceased\(Animal, string\) Method

Marks the animal as deceased\.

```csharp
public override Shelter.Domain.Animals.TransitionResult MarkAsDeceased(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AvailableForAdoption.MarkAsDeceased(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AvailableForAdoption.MarkAsDeceased(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Statuses.AvailableForAdoption.StartAdoption(Shelter.Domain.Animals.Animal,string)'></a>

## AvailableForAdoption\.StartAdoption\(Animal, string\) Method

Starts the adoption process of the animal\.

```csharp
public override Shelter.Domain.Animals.TransitionResult StartAdoption(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AvailableForAdoption.StartAdoption(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AvailableForAdoption.StartAdoption(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Statuses.AvailableForAdoption.StartQuarantine(Shelter.Domain.Animals.Animal,string)'></a>

## AvailableForAdoption\.StartQuarantine\(Animal, string\) Method

Puts the animal in quarantine\.

```csharp
public override Shelter.Domain.Animals.TransitionResult StartQuarantine(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AvailableForAdoption.StartQuarantine(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AvailableForAdoption.StartQuarantine(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.