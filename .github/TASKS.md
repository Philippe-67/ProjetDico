# Backlog Fonctionnel - Projet Dictionnaire

<!--
Ce fichier regroupe les tâches principales du projet, leur avancement et un schéma d'architecture pour faciliter la compréhension.
-->

## Objectif global
Permettre à un utilisateur de gérer et rechercher des mots avec leurs traductions dans plusieurs langues via une interface simple.

## Historique des étapes de développement

### Etape 1 : Backend - Opérations CRUD sur le modèle Word
- [x] Définir le modèle de données Word
    - La classe `Word` est bien définie dans `Models/Word.cs` avec les propriétés et attributs MongoDB nécessaires.
- [x] Créer le repository pour accéder à MongoDB
    - Le repository `WordRepository` dans `Repositories/WordRepository.cs` gére la connexion à MongoDB et expose les méthodes CRUD.
- [x] Développer le service pour la logique métier
    - Le service `WordService` dans `Services/WordService.cs` encapsule la logique métier et utilise le repository pour chaque opération CRUD.
- [x] Implémenter le controller pour exposer les endpoints REST
    - Le controller `WordController` dans `Controllers/WordController.cs` expose au moins l'endpoint GET pour la lecture des mots, la structure est prête pour POST, PUT, DELETE.
- [x] Tester chaque opération (ajout, lecture, modification, suppression)
    - Les projets de tests unitaires et d'intégration sont présents dans la solution, les méthodes CRUD sont testables via le controller et le service.

### étape 2 : Backend - Gestion des utilisateurs
- [ ] Ajouter la gestion des comptes utilisateurs (authentification, autorisation)
    - AuthController avec endpoints register/login : ✅ Fait
    - JWT pour l'authentification : ✅ Fait
    - Middleware d'autorisation configuré : ✅ Fait
- [x] Créer les endpoints pour la gestion des utilisateurs
    - Le contrôleur `UserController` expose les endpoints CRUD complets :
      * GET `/api/user` : liste de tous les utilisateurs
      * GET `/api/user/{id}` : récupération d'un utilisateur par ID
      * PUT `/api/user/{id}` : modification d'un utilisateur (username/password)
      * DELETE `/api/user/{id}` : suppression d'un utilisateur
    - Sécurisation avec `[Authorize]` et validation que l'utilisateur agit sur ses propres données
    - Interfaces complétées : `IUserService`, `IUserRepository` avec toutes les méthodes CRUD
    - Services implémentés : `UserService` avec logique métier (vérification username unique, hashage password)
    - Repository complété : `UserRepository` avec GetAllAsync, UpdateAsync, DeleteAsync
    - Tests unitaires : 11 tests dans `UserControllerTests.cs` couvrant tous les scénarios
    - Tests d'intégration : 8 tests dans `UserControllerIntegrationTests.cs` avec authentification réelle
    - Documentation : Guide complet des endpoints dans `docs/user-endpoints.md`
- [ ] Tester la sécurité et la gestion des droits
    - Tests de base effectués (autorisation, accès restreint aux données propres)
    - À compléter : système de rôles (admin), tests de sécurité avancés, rate limiting

### étape 3 : Frontend - Communication avec le backend (à venir)
- [ ] Développer l'interface utilisateur React
- [ ] Connecter le frontend à l'API backend
- [ ] Tester l'intégration et l'expérience utilisateur

## Tâches principales (User Stories / MMF)

### Task 1 : Lire les mots
En tant qu'utilisateur, je veux voir la liste des mots pour consulter les traductions disponibles.
- Critères d'acceptation :
    - La liste affiche le texte source, la langue source, la traduction et la langue cible.
    - La liste est paginée si elle est trop longue.

### Task 2 : Ajouter un mot
En tant qu'utilisateur, je veux ajouter un nouveau mot avec sa traduction pour enrichir le dictionnaire.
- Critères d'acceptation :
    - Le formulaire vérifie que tous les champs sont remplis.
    - Un message de confirmation s'affiche après ajout.

### Task 3 : Modifier un mot
En tant qu'utilisateur, je veux modifier un mot existant pour corriger une erreur ou améliorer la traduction.
- Critères d'acceptation :
    - Les modifications sont validées et enregistrées.
    - Un message de confirmation s'affiche.

### Task 4 : Supprimer un mot
En tant qu'utilisateur, je veux supprimer un mot pour nettoyer le dictionnaire.
- Critères d'acceptation :
    - Une confirmation est demandée avant suppression.
    - Le mot disparait de la liste après suppression.

### Task 5 : Rechercher un mot
En tant qu'utilisateur, je veux rechercher un mot pour trouver rapidement sa traduction.
- Critères d'acceptation :
    - La recherche fonctionne par texte et langue.
    - Les résultats sont affichés instantanément.

### Task 6 : Gérer les langues
En tant qu'administrateur, je veux ajouter ou supprimer des langues pour adapter le dictionnaire aux besoins des utilisateurs.
- Critères d'acceptation :
    - Les langues disponibles sont listées et modifiables.

## Architecture

### Schéma visuel (Clean Architecture)

```
+-------------------+         +-------------------+         +-------------------+
|                   |  HTTP   |                   |  Mongo  |                   |
|   Frontend React  +-------->+   API .NET 8      +-------->+    MongoDB        |
|   (Vite, TS)      |  REST   |   (Controllers,   |         |   (Word, User)    |
|                   |         |   Services, Repo) |         |                   |
+-------------------+         +-------------------+         +-------------------+
        |                             |                             
        |                             |                             
        |   (Appels API via fetch)    |   (Accès données via        |
        |                             |    Repository Pattern)      |
        v                             v                             
+-------------------+         +-------------------+         
|  UI Components    |         |  Logique métier   |         
|  (WordList, etc.) |         |  (WordService)    |         
+-------------------+         +-------------------+         

```

<!-- Ce schéma illustre la séparation des responsabilités et le flux de données principal -->
