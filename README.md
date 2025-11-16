# 📚 Dictionnaire Multilingue

Une application web complète pour gérer un dictionnaire avec traductions entre différentes langues.

## 🧪 Tests

Le projet inclut trois types de tests pour assurer la qualité du code :

### Tests Unitaires
- Situés dans le projet `MyApp.UnitTests`
- Testent les composants individuellement (Controllers, Services, etc.)
- Utilisent Moq pour le mocking et FluentAssertions pour les assertions
- Exécution : `cd backend/MyApp.UnitTests && dotnet test`

### Tests d'Intégration
- Situés dans le projet `MyApp.IntegrationTests`
- Testent l'interaction entre les composants
- Exécution : `cd backend/MyApp.IntegrationTests && dotnet test`


Pour exécuter tous les tests en une seule commande :
```bash
cd backend && dotnet test
```

Options de test utiles :
- Tests détaillés : `dotnet test --logger "console;verbosity=detailed"`
- Tests spécifiques : `dotnet test --filter "FullyQualifiedName=MyApp.UnitTests.Controllers.WordControllerTests.GetAllWords_ReturnsOkResult_WithListOfWords"`
- Tests avec couverture : `dotnet test /p:CollectCoverage=true`

## 🎯 Fonctionnalités

- ✅ Ajout de mots avec traductions
- ✅ Recherche et consultation des mots
- ✅ Modification et suppression
- ✅ Support multilingue
- ✅ Interface utilisateur intuitive
- ✅ API REST complète

## 🏗️ Architecture

### Backend
- **Framework** : ASP.NET Core 8
- **Base de données** : MongoDB
- **Architecture** : Clean Architecture (Controller/Service/Repository)
- **Documentation** : Swagger/OpenAPI

### Frontend  
- **Framework** : React 19
- **Build Tool** : Vite
- **Styling** : CSS moderne

## 🚀 Installation et démarrage

### Prérequis
- .NET 8 SDK

# ProjetDico

Application de dictionnaire multilingue avec traduction, composée d’un backend .NET 8 (API REST) et d’un frontend React + Vite.

## 📦 Structure du projet

```
ProjetDico/
├── backend/      # API .NET 8 + MongoDB
├── frontend/     # Application React 19 + Vite
├── .github/      # Workflows, templates, instructions Copilot
├── docs/         # Documentation technique
```

## 🚀 Démarrage rapide

### Backend
```bash
cd backend/MyApp.Api
dotnet restore
dotnet run
```

### Frontend
```bash
cd frontend/myapp-client
npm install
npm run dev
```

## 📚 Documentation

- [Instructions Copilot](./.github/copilot-instructions.md)
- [Docs techniques](./docs/)

## 🤝 Contribution

Voir [CONTRIBUTING.md](./CONTRIBUTING.md)

## 📝 Licence

Ce projet est sous licence MIT.

## 📡 API Endpoints

| Méthode | Endpoint | Description |
|---------|----------|-------------|
| GET | `/api/word` | Récupérer tous les mots |
| GET | `/api/word/{id}` | Récupérer un mot spécifique |
| POST | `/api/word` | Créer un nouveau mot |
| PUT | `/api/word/{id}` | Modifier un mot existant |
| DELETE | `/api/word/{id}` | Supprimer un mot |

## 🧪 Tests

```bash
# Tests backend
cd backend/MyApp.Api
dotnet test

# Tests frontend
cd frontend/myapp-client  
npm test
```

## 🔧 Technologies utilisées

### Backend
- ASP.NET Core 8
- MongoDB.Driver
- Swagger/OpenAPI
- Microsoft.Extensions.Logging

### Frontend
- React 19
- Vite
- ESLint

## 📁 Structure du projet

```
ProjetDico/
├── backend/
│   └── MyApp.Api/
│       ├── Controllers/     # API Controllers
│       ├── Models/         # Data Models
│       ├── Repositories/   # Data Access Layer
│       ├── Services/       # Business Logic
│       └── Program.cs      # Application Entry Point
├── frontend/
│   └── myapp-client/
│       ├── src/
│       ├── public/
│       └── package.json
└── README.md
```

## 🤝 Contribution

1. Fork le projet
2. Créez votre branche (`git checkout -b feature/AmazingFeature`)
3. Committez vos changements (`git commit -m 'Add some AmazingFeature'`)
4. Push vers la branche (`git push origin feature/AmazingFeature`)
5. Ouvrez une Pull Request

## 📝 License

Ce projet est sous license MIT. Voir le fichier `LICENSE` pour plus de détails.

## 📧 Contact

Votre Nom - [@votre_twitter](https://twitter.com/votre_twitter) - email@example.com

Lien du projet : [https://github.com/votre_username/ProjetDico](https://github.com/votre_username/ProjetDico)

## 🎉 Remerciements

- [ASP.NET Core](https://docs.microsoft.com/aspnet/core)
- [React](https://reactjs.org)
- [MongoDB](https://www.mongodb.com)
- [Vite](https://vitejs.dev)