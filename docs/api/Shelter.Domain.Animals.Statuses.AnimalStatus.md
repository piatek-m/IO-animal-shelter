#### [Shelter\.Domain](README.md 'README')
### [Shelter\.Domain\.Animals\.Statuses](Shelter.Domain.Animals.Statuses.md 'Shelter\.Domain\.Animals\.Statuses')

## AnimalStatus Class

Base class of animal statuses \(State pattern\)\. Rejects every operation unless a derived status overrides it\.

```csharp
public abstract class AnimalStatus
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → AnimalStatus

Derived  
↳ [Admitted](Shelter.Domain.Animals.Statuses.Admitted.md 'Shelter\.Domain\.Animals\.Statuses\.Admitted')  
↳ [Adopted](Shelter.Domain.Animals.Statuses.Adopted.md 'Shelter\.Domain\.Animals\.Statuses\.Adopted')  
↳ [AdoptionInProgress](Shelter.Domain.Animals.Statuses.AdoptionInProgress.md 'Shelter\.Domain\.Animals\.Statuses\.AdoptionInProgress')  
↳ [AvailableForAdoption](Shelter.Domain.Animals.Statuses.AvailableForAdoption.md 'Shelter\.Domain\.Animals\.Statuses\.AvailableForAdoption')  
↳ [Deceased](Shelter.Domain.Animals.Statuses.Deceased.md 'Shelter\.Domain\.Animals\.Statuses\.Deceased')  
↳ [Quarantined](Shelter.Domain.Animals.Statuses.Quarantined.md 'Shelter\.Domain\.Animals\.Statuses\.Quarantined')
### Methods

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.ChangeStatus(Shelter.Domain.Animals.Animal,Shelter.Domain.Animals.Statuses.AnimalStatus,string,string)'></a>

## AnimalStatus\.ChangeStatus\(Animal, AnimalStatus, string, string\) Method

Sets a new status and records the change in the history\.

```csharp
protected Shelter.Domain.Animals.TransitionResult ChangeStatus(Shelter.Domain.Animals.Animal animal, Shelter.Domain.Animals.Statuses.AnimalStatus newStatus, string author, string? reason=null);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.ChangeStatus(Shelter.Domain.Animals.Animal,Shelter.Domain.Animals.Statuses.AnimalStatus,string,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.ChangeStatus(Shelter.Domain.Animals.Animal,Shelter.Domain.Animals.Statuses.AnimalStatus,string,string).newStatus'></a>

`newStatus` [AnimalStatus](Shelter.Domain.Animals.Statuses.AnimalStatus.md 'Shelter\.Domain\.Animals\.Statuses\.AnimalStatus')

Status to set\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.ChangeStatus(Shelter.Domain.Animals.Animal,Shelter.Domain.Animals.Statuses.AnimalStatus,string,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.ChangeStatus(Shelter.Domain.Animals.Animal,Shelter.Domain.Animals.Statuses.AnimalStatus,string,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Optional justification of the change\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Successful result\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.GetName()'></a>

## AnimalStatus\.GetName\(\) Method

Gets the name of the status\.

```csharp
public abstract string GetName();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
Name of the status\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.MarkAsDeceased(Shelter.Domain.Animals.Animal,string)'></a>

## AnimalStatus\.MarkAsDeceased\(Animal, string\) Method

Marks the animal as deceased\.

```csharp
public virtual Shelter.Domain.Animals.TransitionResult MarkAsDeceased(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.MarkAsDeceased(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.MarkAsDeceased(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.MarkAvailableForAdoption(Shelter.Domain.Animals.Animal,string)'></a>

## AnimalStatus\.MarkAvailableForAdoption\(Animal, string\) Method

Makes the animal available for adoption\. Requires a registered veterinary exam\.

```csharp
public virtual Shelter.Domain.Animals.TransitionResult MarkAvailableForAdoption(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.MarkAvailableForAdoption(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.MarkAvailableForAdoption(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.RegisterHandover(Shelter.Domain.Animals.Animal,string)'></a>

## AnimalStatus\.RegisterHandover\(Animal, string\) Method

Registers handing the animal over to the adopter, which completes the adoption\.

```csharp
public virtual Shelter.Domain.Animals.TransitionResult RegisterHandover(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.RegisterHandover(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.RegisterHandover(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.RejectAdoption(Shelter.Domain.Animals.Animal,string,string)'></a>

## AnimalStatus\.RejectAdoption\(Animal, string, string\) Method

Rejects the adoption application and makes the animal available for adoption again\.

```csharp
public virtual Shelter.Domain.Animals.TransitionResult RejectAdoption(Shelter.Domain.Animals.Animal animal, string author, string reason);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.RejectAdoption(Shelter.Domain.Animals.Animal,string,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.RejectAdoption(Shelter.Domain.Animals.Animal,string,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.RejectAdoption(Shelter.Domain.Animals.Animal,string,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Justification of the rejection\. Cannot be empty or whitespace\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.RejectTransition(Shelter.Domain.Animals.Animal,string)'></a>

## AnimalStatus\.RejectTransition\(Animal, string\) Method

Rejects the transition without changing the status\.

```csharp
protected Shelter.Domain.Animals.TransitionResult RejectTransition(Shelter.Domain.Animals.Animal animal, string targetStatus);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.RejectTransition(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status stays unchanged\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.RejectTransition(Shelter.Domain.Animals.Animal,string).targetStatus'></a>

`targetStatus` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Name of the status that cannot be set\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Failed result\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.RevertToAvailableForAdoption(Shelter.Domain.Animals.Animal,string)'></a>

## AnimalStatus\.RevertToAvailableForAdoption\(Animal, string\) Method

Withdraws the animal from the adoption process and makes it available for adoption again\.

```csharp
public virtual Shelter.Domain.Animals.TransitionResult RevertToAvailableForAdoption(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.RevertToAvailableForAdoption(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.RevertToAvailableForAdoption(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.StartAdoption(Shelter.Domain.Animals.Animal,string)'></a>

## AnimalStatus\.StartAdoption\(Animal, string\) Method

Starts the adoption process of the animal\.

```csharp
public virtual Shelter.Domain.Animals.TransitionResult StartAdoption(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.StartAdoption(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.StartAdoption(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.StartQuarantine(Shelter.Domain.Animals.Animal,string)'></a>

## AnimalStatus\.StartQuarantine\(Animal, string\) Method

Puts the animal in quarantine\.

```csharp
public virtual Shelter.Domain.Animals.TransitionResult StartQuarantine(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.StartQuarantine(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.StartQuarantine(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.TryMarkAvailableForAdoption(Shelter.Domain.Animals.Animal,string)'></a>

## AnimalStatus\.TryMarkAvailableForAdoption\(Animal, string\) Method

Makes the animal available for adoption if it has had a veterinary exam; otherwise rejects the operation\.

```csharp
protected Shelter.Domain.Animals.TransitionResult TryMarkAvailableForAdoption(Shelter.Domain.Animals.Animal animal, string author);
```
#### Parameters

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.TryMarkAvailableForAdoption(Shelter.Domain.Animals.Animal,string).animal'></a>

`animal` [Animal](Shelter.Domain.Animals.Animal.md 'Shelter\.Domain\.Animals\.Animal')

Animal whose status is being changed\.

<a name='Shelter.Domain.Animals.Statuses.AnimalStatus.TryMarkAvailableForAdoption(Shelter.Domain.Animals.Animal,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person performing the operation\.

#### Returns
[TransitionResult](Shelter.Domain.Animals.TransitionResult.md 'Shelter\.Domain\.Animals\.TransitionResult')  
Result telling whether the operation succeeded, with a message\.