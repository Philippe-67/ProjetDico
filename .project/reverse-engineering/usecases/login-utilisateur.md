# Contexte : 
_En tant qu'utilisateur, je veux m'authentifier afin d'accéder à mes données personnelles._
# Diagramme de séquence 
```mermaid
sequenceDiagram
    participant Client
    participant API
    participant UserService
    participant UserRepository
    Client->>API: POST /api/auth/login
    API->>UserService: AuthenticateAsync(username, password)
    UserService->>UserRepository: GetUserByUsername(username)
    UserRepository-->>UserService: User ou null
    UserService-->>API: User ou null
    API-->>Client: 200 OK (id, username, token) ou 401 (erreur)
```
# Règles métier
```gherkin
Feature: Authentification utilisateur
  Scenario: Identifiants invalides
    Given le nom d'utilisateur ou le mot de passe est incorrect
    When je tente de me connecter
    Then la réponse est 401 et un message d'erreur

  Scenario: Authentification réussie
    Given le nom d'utilisateur et le mot de passe sont corrects
    When je me connecte
    Then la réponse est 200 et un token JWT est retourné
```
