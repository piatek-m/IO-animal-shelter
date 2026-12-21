#### [Shelter\.Domain](README.md 'README')
### [Shelter\.Domain\.Animals](Shelter.Domain.Animals.md 'Shelter\.Domain\.Animals')

## StatusHistoryEntry Class

Single entry in the status history of an animal\.

```csharp
public class StatusHistoryEntry
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → StatusHistoryEntry
### Constructors

<a name='Shelter.Domain.Animals.StatusHistoryEntry.StatusHistoryEntry(string,System.DateTimeOffset,string,string)'></a>

## StatusHistoryEntry\(string, DateTimeOffset, string, string\) Constructor

Single entry in the status history of an animal\.

```csharp
public StatusHistoryEntry(string statusName, System.DateTimeOffset changedAt, string author, string? reason=null);
```
#### Parameters

<a name='Shelter.Domain.Animals.StatusHistoryEntry.StatusHistoryEntry(string,System.DateTimeOffset,string,string).statusName'></a>

`statusName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Name of the status that was set\.

<a name='Shelter.Domain.Animals.StatusHistoryEntry.StatusHistoryEntry(string,System.DateTimeOffset,string,string).changedAt'></a>

`changedAt` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

Date and time of the change\.

<a name='Shelter.Domain.Animals.StatusHistoryEntry.StatusHistoryEntry(string,System.DateTimeOffset,string,string).author'></a>

`author` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Person who made the change\.

<a name='Shelter.Domain.Animals.StatusHistoryEntry.StatusHistoryEntry(string,System.DateTimeOffset,string,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Optional justification of the change\.
### Properties

<a name='Shelter.Domain.Animals.StatusHistoryEntry.Author'></a>

## StatusHistoryEntry\.Author Property

Person who made the change\.

```csharp
public string Author { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='Shelter.Domain.Animals.StatusHistoryEntry.ChangedAt'></a>

## StatusHistoryEntry\.ChangedAt Property

Date and time of the change\.

```csharp
public System.DateTimeOffset ChangedAt { get; }
```

#### Property Value
[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

<a name='Shelter.Domain.Animals.StatusHistoryEntry.Reason'></a>

## StatusHistoryEntry\.Reason Property

Justification of the change, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') if none was given\.

```csharp
public string? Reason { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='Shelter.Domain.Animals.StatusHistoryEntry.StatusName'></a>

## StatusHistoryEntry\.StatusName Property

Name of the status that was set\.

```csharp
public string StatusName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')