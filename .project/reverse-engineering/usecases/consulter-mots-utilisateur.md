# Contexte : 
_En tant qu'utilisateur authentifié, je veux consulter la liste de mes mots afin de gérer mon dictionnaire personnel._
# Diagramme de séquence 
```mermaid
sequenceDiagram
    participant Client
    participant API
    participant WordService
    participant WordRepository
    Client->>API: GET /api/word
    API->>WordService: GetAllAsync()
    WordService->>WordRepository: GetAllWords()
    WordRepository-->>WordService: Liste des mots
    WordService-->>API: Liste filtrée (par userId)
    API-->>Client: 200 OK (liste des mots)
```
# Règles métier
```gherkin
Feature: Consultation des mots utilisateur
  Scenario: Utilisateur authentifié
    Given je suis connecté
    When je consulte la liste de mes mots
    Then la réponse est 200 et je reçois uniquement mes mots

  Scenario: Erreur serveur
    Given une erreur technique survient
    When je consulte la liste de mes mots
    Then la réponse est 500 et un message d'erreur
```
