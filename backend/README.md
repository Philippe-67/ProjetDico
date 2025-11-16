# Backend – MyApp.Api

API REST .NET 8 pour la gestion des mots et traductions (MongoDB).

## ⚙️ Installation

```bash
cd backend/MyApp.Api
dotnet restore
dotnet build
```

## 🚀 Lancement

```bash
dotnet run
```

- Swagger disponible en développement
- Configuration : `appsettings.json`

## 📂 Structure

- `Controllers/` : Endpoints API
- `Models/` : Modèles MongoDB
- `Repositories/` : Accès aux données
- `Services/` : Logique métier

## 🧪 Tests

```bash
cd ../MyApp.UnitTests
dotnet test
```

## 🔗 Documentation

- [Instructions Copilot](../../.github/copilot-instructions.md)
- [Docs techniques backend](../../docs/backend.md)
