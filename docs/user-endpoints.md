# API Endpoints - Gestion des utilisateurs

## Vue d'ensemble
Cette documentation décrit les endpoints de gestion des utilisateurs (CRUD) disponibles dans l'API.

## Authentification requise
Tous les endpoints de ce contrôleur nécessitent une authentification JWT. Ajoutez le header suivant à vos requêtes :
```
Authorization: Bearer <votre_token_jwt>
```

## Endpoints disponibles

### 1. Lister tous les utilisateurs
**GET** `/api/user`

Récupère la liste de tous les utilisateurs (sans les mots de passe).

**Headers requis :**
- `Authorization: Bearer <token>`

**Réponse (200 OK) :**
```json
[
  {
    "id": "507f1f77bcf86cd799439011",
    "username": "user1"
  },
  {
    "id": "507f1f77bcf86cd799439012",
    "username": "user2"
  }
]
```

**Erreurs possibles :**
- `401 Unauthorized` : Token manquant ou invalide
- `500 Internal Server Error` : Erreur serveur

---

### 2. Récupérer un utilisateur par ID
**GET** `/api/user/{id}`

Récupère les informations d'un utilisateur spécifique. Un utilisateur peut uniquement consulter ses propres informations (sauf administrateur - à implémenter).

**Headers requis :**
- `Authorization: Bearer <token>`

**Paramètres URL :**
- `id` (string) : L'identifiant de l'utilisateur

**Réponse (200 OK) :**
```json
{
  "id": "507f1f77bcf86cd799439011",
  "username": "user1"
}
```

**Erreurs possibles :**
- `401 Unauthorized` : Token manquant ou invalide
- `403 Forbidden` : Tentative d'accès aux informations d'un autre utilisateur
- `404 Not Found` : Utilisateur non trouvé
- `500 Internal Server Error` : Erreur serveur

---

### 3. Modifier un utilisateur
**PUT** `/api/user/{id}`

Modifie les informations d'un utilisateur. Un utilisateur peut uniquement modifier son propre compte.

**Headers requis :**
- `Authorization: Bearer <token>`
- `Content-Type: application/json`

**Paramètres URL :**
- `id` (string) : L'identifiant de l'utilisateur à modifier

**Body (JSON) :**
```json
{
  "username": "nouveaunom",  // Optionnel
  "password": "nouveaumotdepasse"  // Optionnel
}
```

**Note :** Au moins un des deux champs doit être fourni.

**Réponse (200 OK) :**
```json
{
  "message": "Utilisateur modifié avec succès."
}
```

**Erreurs possibles :**
- `400 Bad Request` : Aucun champ fourni ou nom d'utilisateur déjà pris
- `401 Unauthorized` : Token manquant ou invalide
- `403 Forbidden` : Tentative de modification d'un autre utilisateur
- `500 Internal Server Error` : Erreur serveur

---

### 4. Supprimer un utilisateur
**DELETE** `/api/user/{id}`

Supprime un utilisateur. Un utilisateur peut uniquement supprimer son propre compte.

**Headers requis :**
- `Authorization: Bearer <token>`

**Paramètres URL :**
- `id` (string) : L'identifiant de l'utilisateur à supprimer

**Réponse (200 OK) :**
```json
{
  "message": "Utilisateur supprimé avec succès."
}
```

**Erreurs possibles :**
- `401 Unauthorized` : Token manquant ou invalide
- `403 Forbidden` : Tentative de suppression d'un autre utilisateur
- `404 Not Found` : Utilisateur non trouvé
- `500 Internal Server Error` : Erreur serveur

---

## Exemples d'utilisation avec curl

### Récupérer la liste des utilisateurs
```bash
curl -X GET http://localhost:5000/api/user \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

### Modifier son nom d'utilisateur
```bash
curl -X PUT http://localhost:5000/api/user/507f1f77bcf86cd799439011 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -H "Content-Type: application/json" \
  -d '{"username":"nouveaunom"}'
```

### Supprimer son compte
```bash
curl -X DELETE http://localhost:5000/api/user/507f1f77bcf86cd799439011 \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

---

## Sécurité

### Authentification
Tous les endpoints nécessitent un token JWT valide obtenu via `/api/auth/login`.

### Autorisation
- Un utilisateur peut uniquement accéder, modifier et supprimer ses propres données.
- La consultation de la liste complète des utilisateurs est possible pour tous les utilisateurs authentifiés (à restreindre aux admins si nécessaire).

### Améliorations futures
- Système de rôles (admin, user)
- Permission pour les admins de gérer tous les utilisateurs
- Limitation du taux de requêtes (rate limiting)
- Validation avancée des données (complexité du mot de passe, unicité du nom d'utilisateur)

---

## Tests

### Tests unitaires
Les tests unitaires sont disponibles dans `MyApp.UnitTests/Controllers/UserControllerTests.cs`.

Pour les exécuter :
```bash
cd backend/MyApp.UnitTests
dotnet test
```

### Tests d'intégration
Les tests d'intégration sont disponibles dans `MyApp.IntegrationTests/UserControllerIntegrationTests.cs`.

Pour les exécuter :
```bash
cd backend/MyApp.IntegrationTests
dotnet test
```

---

## Diagramme de séquence - Modification d'un utilisateur

```
Client                  API (UserController)         UserService              UserRepository          MongoDB
  |                            |                           |                         |                    |
  |--PUT /api/user/{id}------->|                           |                         |                    |
  |  + JWT Token               |                           |                         |                    |
  |                            |--Vérifier userId--------->|                         |                    |
  |                            |  (Claims du token)        |                         |                    |
  |                            |                           |                         |                    |
  |                            |--UpdateAsync()----------->|                         |                    |
  |                            |                           |--GetByIdAsync()-------->|                    |
  |                            |                           |                         |--Find()----------->|
  |                            |                           |                         |<--User-------------|
  |                            |                           |<--User------------------|                    |
  |                            |                           |                         |                    |
  |                            |                           |--Vérifier username----->|                    |
  |                            |                           |  disponible             |                    |
  |                            |                           |                         |                    |
  |                            |                           |--UpdateAsync()--------->|                    |
  |                            |                           |                         |--ReplaceOne()----->|
  |                            |                           |                         |<--Result-----------|
  |                            |                           |<--true/false-----------|                    |
  |                            |<--true/false--------------|                         |                    |
  |<--200 OK-------------------|                           |                         |                    |
  |  {"message": "success"}    |                           |                         |                    |
```
