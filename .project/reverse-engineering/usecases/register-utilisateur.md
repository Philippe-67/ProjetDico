# Contexte : 
_En tant qu'utilisateur, je veux m'enregistrer afin d'accéder à l'application._
# Diagramme de séquence 
```mermaid
sequenceDiagram
    participant Client
    participant API
    participant UserService
    participant UserRepository
    Client->>API: POST /api/auth/register
    API->>UserService: RegisterAsync(username, password)
    UserService->>UserRepository: CreateUser(username, passwordHash)
    UserRepository-->>UserService: User créé ou null
    UserService-->>API: User ou null
    API-->>Client: 200 OK (id, username) ou 400 (erreur)
```
# Règles métier
```gherkin
Feature: Enregistrement utilisateur
  Scenario: Nom d'utilisateur déjà utilisé
    Given un utilisateur existe déjà avec ce nom
    When je tente de m'enregistrer avec ce nom
    Then la réponse est 400 et un message d'erreur

  Scenario: Enregistrement réussi
    Given le nom d'utilisateur est libre
    When je m'enregistre avec ce nom et un mot de passe valide
    Then la réponse est 200 et l'utilisateur est créé
```
