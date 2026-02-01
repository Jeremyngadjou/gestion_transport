# NGADJOU — Gestion Transport

Application console pour la gestion de clients, salariés (organigramme) et commandes, avec calcul d'itinéraires (Dijkstra).

État du projet
- Code organisé en dossiers : `Models/`, `Services/`, `Structures/` et `Program.cs`.
- Namespace principal : `Ngadjou`.
- Fichier projet : `NGADJOU.csproj`.

Prérequis
- .NET 8 SDK (ou version compatible) installé

Compilation et exécution
```bash
dotnet build NGADJOU.csproj -c Debug
dotnet run --project NGADJOU.csproj
```

Remarques
- La console est configurée pour UTF-8 afin d'afficher correctement le symbole €.
- Si vous ouvrez le projet dans Visual Studio, ouvrez la solution `gestion_transport.sln`.

Fichiers importants
- `Program.cs` : interface console et menus
- `Models/` : `Salarie`, `Client`, `Commande`
- `Services/` : `GestionDistance` (Dijkstra)
- `Structures/` : `Noeud<T>` (organigramme)

Mettre le projet sur GitHub
```bash
git init
git add .
git commit -m "Initial commit"
git branch -M main
git remote add origin <your-repo-url>
git push -u origin main
```

Besoin d'aide pour initialiser le dépôt local ou le pousser sur GitHub ? Dites-moi et je m'en charge.
