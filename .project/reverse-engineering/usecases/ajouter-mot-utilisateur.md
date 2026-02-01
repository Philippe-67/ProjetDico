# Contexte : 
_En tant qu'utilisateur authentifié, je veux ajouter un mot à mon dictionnaire afin d'enrichir mes traductions._
# Diagramme de séquence 
```mermaid
sequenceDiagram
    participant Client
    participant API
    participant WordService
    participant WordRepository
    Client->>API: POST /api/word
    API->>WordService: CreateAsync(wordDto)
    WordService->>WordRepository: AddWord(word)
    WordRepository-->>WordService: Mot ajouté
    WordService-->>API: Mot créé
    API-->>Client: 201 Created (mot)
```
# Règles métier
```gherkin
Feature: Ajout d'un mot utilisateur
  Scenario: Ajout réussi
    Given je suis connecté
    When j'ajoute un mot valide
    Then la réponse est 201 et le mot est créé

  Scenario: Données invalides
    Given je suis connecté
    When j'ajoute un mot avec des champs manquants ou invalides
    Then la réponse est 400 et un message d'erreur
```
