# IO-animal-shelter
Projekt zespołowy na przedmiot Inżynieria oprogramowania. System obsługi schroniska dla zwierząt. 

## Dokumentacja API

Dokumentacja w `docs/api/` jest generowana przez [DefaultDocumentation](https://github.com/Doraku/DefaultDocumentation).

Aby ją wygenerować, uruchom w głównym folderze repozytorium:

```bash
dotnet build --no-incremental -p:GenerateApiDocs=true
```

Jeśli build kończy się błędem z kodem 150, prawdopodobnie brakuje runtime'u .NET 8. Można go doinstalować albo pozwolić na użycie nowszej wersji:

- w Bash'u:
  
```bash
DOTNET_ROLL_FORWARD=Major dotnet build --no-incremental -p:GenerateApiDocs=true
```

- W PowerShell'u:

```powershell
$env:DOTNET_ROLL_FORWARD="Major"
dotnet build --no-incremental -p:GenerateApiDocs=true
```
