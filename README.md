# IMCConsole — Application console C# pour calculer l’IMC

Application très simple en console: l’utilisateur saisit son poids (kg) et sa taille (m), puis l’IMC et une catégorie sont affichés.

## Prérequis
- SDK .NET 8 installé localement (ex: `E:\dotnet\dotnet.exe`)
- PowerShell (Windows)

Optionnel: alias pour simplifier les commandes
```powershell
Set-Alias -Name dotnet -Value "E:\dotnet\dotnet.exe"
```

## Lancer l’application
```powershell
cd E:\c#\TP IMC\IMCConsole
E:\dotnet\dotnet.exe run
# ou, si l’alias est configuré
# dotnet run
```

## Compiler sans exécuter
```powershell
E:\dotnet\dotnet.exe build
```

## Exemple d’utilisation
- Saisir: poids `70`, taille `1.75`
- Sortie: `IMC: 22.86` / `Catégorie: Corpulence normale`

## Remarques
- IMC = poids (kg) / (taille (m))^2
- Les entrées doivent être strictement positives
- La virgule est acceptée (ex: `1,75`)