#### [Shelter\.Domain](README.md 'README')
### [Shelter\.Domain\.Animals\.Statuses](Shelter.Domain.Animals.Statuses.md 'Shelter\.Domain\.Animals\.Statuses')

## Deceased Class

Final status of a deceased animal\. No further changes are allowed\.

```csharp
public class Deceased : Shelter.Domain.Animals.Statuses.AnimalStatus
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [AnimalStatus](Shelter.Domain.Animals.Statuses.AnimalStatus.md 'Shelter\.Domain\.Animals\.Statuses\.AnimalStatus') → Deceased
### Methods

<a name='Shelter.Domain.Animals.Statuses.Deceased.GetName()'></a>

## Deceased\.GetName\(\) Method

Gets the name of the status\.

```csharp
public override string GetName();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
Name of the status\.