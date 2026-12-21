#### [Shelter\.Domain](README.md 'README')
### [Shelter\.Domain\.Animals\.Statuses](Shelter.Domain.Animals.Statuses.md 'Shelter\.Domain\.Animals\.Statuses')

## AdoptionInProgress Class

Status of an animal with an adoption process in progress\.

```csharp
public class AdoptionInProgress : Shelter.Domain.Animals.Statuses.AnimalStatus
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [AnimalStatus](Shelter.Domain.Animals.Statuses.AnimalStatus.md 'Shelter\.Domain\.Animals\.Statuses\.AnimalStatus') → AdoptionInProgress
### Methods

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.GetName()'></a>

## AdoptionInProgress\.GetName\(\) Method

Gets the name of the status\.

```csharp
public override string GetName();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
Name of the status\.

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.MarkAsDeceased(Shelter.Domain.Animals.Animal,string)'></a>

## AdoptionInProgress\.MarkAsDeceased\(Animal, string\) Method

Marks the animal as deceased\.

```csharp
public override Shelter.Domain.Animals.TransitionResult MarkAsDeceased(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.MarkAsDeceased(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.MarkAsDeceased(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.RegisterHandover(Shelter.Domain.Animals.Animal,string)'></a>

## AdoptionInProgress\.RegisterHandover\(Animal, string\) Method

Registers handing the animal over to the adopter, which completes the adoption\.

```csharp
public override Shelter.Domain.Animals.TransitionResult RegisterHandover(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.RegisterHandover(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.RegisterHandover(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.RejectAdoption(Shelter.Domain.Animals.Animal,string,string)'></a>

## AdoptionInProgress\.RejectAdoption\(Animal, string, string\) Method

Rejects the adoption application and makes the animal available for adoption again\.

```csharp
public override Shelter.Domain.Animals.TransitionResult RejectAdoption(Shelter.Domain.Animals.Animal animal, string author, string reason);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.RejectAdoption(Shelter.Domain.Animals.Animal,string,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.RejectAdoption(Shelter.Domain.Animals.Animal,string,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.RejectAdoption(Shelter.Domain.Animals.Animal,string,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Justification of the rejection\. Cannot be empty or whitespace\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.RevertToAvailableForAdoption(Shelter.Domain.Animals.Animal,string)'></a>

## AdoptionInProgress\.RevertToAvailableForAdoption\(Animal, string\) Method

Withdraws the animal from the adoption process and makes it available for adoption again\.

```csharp
public override Shelter.Domain.Animals.TransitionResult RevertToAvailableForAdoption(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.RevertToAvailableForAdoption(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AdoptionInProgress.RevertToAvailableForAdoption(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.