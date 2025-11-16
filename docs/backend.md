# Documentation technique – Backend

Dernière mise à jour : 16/11/2025

## 🎯 Objectif
Ce document détaille l’architecture, les choix techniques et les points clés du backend .NET 8 de ProjetDico.

## 🏗️ Architecture
- **Framework** : ASP.NET Core 8 Web API
- **Base de données** : MongoDB
- **Structure** : Clean Architecture (Controllers, Models, Repositories, Services)

## 📦 Structure des dossiers
```
backend/
├── MyApp.Api/
│   ├── Controllers/     # Endpoints REST
│   ├── Models/         # Modèles MongoDB
│   ├── Repositories/   # Accès aux données
│   └── Services/       # Logique métier
```

## 🔑 Points techniques
- **Injection de dépendances** : via le conteneur natif ASP.NET Core
- **Repository Pattern** : interface `IWordRepository` + implémentation concrète
- **Service Layer** : logique métier dans `WordService`
- **Modèles MongoDB** : attributs `[BsonElement]`, `[BsonId]`
- **Async/Await** : pour toutes les opérations I/O
- **Validation** : côté API (DataAnnotations, vérifications manuelles)
- **Sécurité** : Authentification JWT, validation côté serveur

## 🧩 Exemple de modèle
```csharp
public class Word
{
    [BsonId] public string Id { get; set; }
    [BsonElement("sourceText")] public string SourceText { get; set; }
    [BsonElement("sourceLanguage")] public string SourceLanguage { get; set; }
    [BsonElement("targetText")] public string TargetText { get; set; }
    [BsonElement("targetLanguage")] public string TargetLanguage { get; set; }
}
```

## 🚦 Bonnes pratiques
- Toujours valider les entrées utilisateur
- Utiliser des logs (`ILogger<T>`) pour le suivi
- Documenter l’API avec Swagger (en dev)
- Séparer la logique métier de l’accès aux données

## 📚 Ressources
- [Clean Architecture .NET](https://docs.microsoft.com/fr-fr/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
- [MongoDB C# Driver](https://mongodb.github.io/mongo-csharp-driver/2.19/reference/)
- [ASP.NET Core Docs](https://learn.microsoft.com/fr-fr/aspnet/core/)

---

Pour toute question, voir le README.md du backend ou contacter le mainteneur.
