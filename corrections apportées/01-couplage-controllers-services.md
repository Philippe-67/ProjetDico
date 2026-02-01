# Résumé des corrections : Couplage fort entre contrôleurs et services

## Fichiers concernés
- backend/MyApp.Api/Controllers/AuthController.cs
- backend/MyApp.Api/Controllers/UserController.cs
- backend/MyApp.Api/Controllers/WordController.cs

## Changements effectués
- Utilisation systématique de l’injection de dépendance via le constructeur pour tous les services utilisés dans les contrôleurs.
- Suppression de toute instanciation directe de service dans les contrôleurs.
- Les contrôleurs dépendent désormais uniquement des interfaces (IUserService, IWordService), ce qui permet de remplacer facilement l’implémentation (ex : pour les tests).

## Raisons de ces changements
- **Testabilité** : Permet d’injecter des mocks ou des doubles lors des tests unitaires.
- **Évolutivité** : Facilite le remplacement ou l’évolution des services sans modifier les contrôleurs.
- **Responsabilité unique** : Les contrôleurs ne gèrent plus la logique métier, ils se concentrent sur la gestion des requêtes HTTP.
- **Respect des bonnes pratiques ASP.NET Core** : Utilisation du conteneur d’injection natif.

## Exemple de correction appliquée
```csharp
// Mauvais exemple (avant)
private readonly WordService _wordService;
public WordController() {
    _wordService = new WordService();
}

// Bon exemple (après)
private readonly IWordService _wordService;
public WordController(IWordService wordService) {
    _wordService = wordService;
}
```

### Schéma visuel : Couplage fort (avant)
```mermaid
flowchart LR
    Controller[WordController]
    Service[WordService]
    Controller -- instancie directement --> Service
```

### Schéma visuel : Faible couplage (après)
```mermaid
flowchart LR
    Controller[WordController]
    Interface[IWordService]
    Impl[WordService]
    Controller -- dépend de --> Interface
    Interface -- implémenté par --> Impl
    subgraph ASP.NET Core DI
        Interface
        Impl
    end
```

## Impact attendu
- Code plus propre, plus modulaire et plus facile à maintenir.
- Possibilité d’écrire des tests unitaires efficaces pour les contrôleurs.
- Réduction du risque d’erreur lors de l’évolution du code.

> Ces corrections sont une étape clé pour améliorer la qualité et la robustesse de l’architecture du projet.
