# 🐳 ProjetDico - Guide Podman Desktop

## ✅ Status Actualisé

L'application **ProjetDico** fonctionne complètement avec Podman Desktop !

### Services Actifs
- ✅ **MongoDB** : `http://localhost:27018` (conteneur)
- ✅ **Backend API (.NET 8)** : `http://localhost:7239` (conteneur)
- ✅ **Frontend React** : `http://localhost:8080` (conteneur)

---

## 🚀 Démarrage Rapide avec Podman Desktop

### Prérequis
- **Podman Desktop** installé et en cours d'exécution
- Fichiers sources du projet

### Lancer l'application

```bash
# Aller à la racine du projet
cd c:\Users\A114SR\Repositories\ProjetDico

# Démarrer tous les services
podman compose up -d

# Vérifier l'état
podman compose ps
```

### Accès à l'application
- **Frontend** : http://localhost:8080
- **API Backend** : http://localhost:7239
- **MongoDB** : localhost:27018

---

## 🔧 Configuration

### Variables d'Environnement par Service

#### MongoDB (conteneur)
```
MONGO_INITDB_ROOT_USERNAME=admin
MONGO_INITDB_ROOT_PASSWORD=password123
MONGO_INITDB_DATABASE=MyAppDbWord
```

#### Backend API (conteneur)
```
ASPNETCORE_ENVIRONMENT=Docker
ASPNETCORE_URLS=http://+:7239
MongoDb__ConnectionString=mongodb://admin:password123@mongodb:27017
MongoDb__Database=MyAppDbWord
```

#### Frontend (conteneur)
- Utilise `http://{hostname}:7239/api` automatiquement
- Support des variables d'environnement Vite avec `VITE_API_URL`

---

## 📂 Architecture Docker

### Fichiers Créés

| Fichier | Rôle |
|---------|------|
| `backend/Dockerfile` | Compile & exécute l'API .NET 8 |
| `frontend/myapp-client/Dockerfile` | Sert les fichiers React compilés via nginx |
| `docker-compose.yml` | Orchestre les 3 services (MongoDB + Backend + Frontend) |
| `backend/appsettings.Docker.json` | Configuration MongoDB pour conteneur |

### Ports Utilisés

| Service | Port Hôte | Port Conteneur | Protocole |
|---------|-----------|---|----------|
| Frontend | 8080 | 80 | HTTP |
| Backend | 7239 | 7239 | HTTP |
| MongoDB | 27018 | 27017 | TCP |

---

## 🛑 Arrêter l'application

```bash
# Arrêter tous les services
podman compose down

# Arrêter ET supprimer les volumes (données MongoDB)
podman compose down -v
```

---

## 🔄 Workflow de Développement

### Quand le code change

#### Backend (.NET 8)
```bash
# Recompiler et relancer
podman compose down
podman compose up -d
# Cela rebuild les images et redémarre les conteneurs
```

#### Frontend (React)
```bash
# Recompiler localement
cd frontend/myapp-client
npm run build

# Relancer le conteneur
cd ../..
podman compose down
podman compose up -d
```

#### MongoDB
```bash
# Les données persistent grâce aux volumes
# Pour réinitialiser les données
podman compose down -v
podman compose up -d
```

---

## 🧪 Tests

### Tester l'API Backend

```bash
# Sans authentification (retourne 401 Unauthorized)
curl http://localhost:7239/api/word

# Avec login (obtenir JWT)
curl -X POST http://localhost:7239/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"test","password":"test"}'

# Puis utiliser le token reçu
curl http://localhost:7239/api/word \
  -H "Authorization: Bearer <JWT_TOKEN>"
```

### Tester le Frontend

1. Ouvrir http://localhost:8080 dans le navigateur
2. Page de login s'affiche ✅
3. Se connecter avec identifiants
4. Vérifier que la liste des mots charge ✅

### Vérifier MongoDB

```bash
# Se connecter au conteneur MongoDB
podman exec -it projetdico-mongodb mongosh -u admin -p password123

# Dans mongosh
use MyAppDbWord
db.words.find().pretty()
```

---

## 🐛 Dépannage

### Erreur : "Port already in use"

```bash
# Trouver le processus utilisant le port
netstat -ano | findstr :8080
# Tuer le processus
taskkill /PID <PID> /F
# Relancer
podman compose up -d
```

### Erreur : "Cannot connect to backend from frontend"

1. Vérifier que le backend est running : `podman compose ps`
2. Vérifier la configuration CORS dans `backend/MyApp.Api/Program.cs`
3. Vérifier l'URL API dans `frontend/myapp-client/src/services/wordService.ts`

### Les conteneurs ne démarrent pas

```bash
# Voir les logs
podman compose logs -f

# Rebuild les images
podman compose down
podman compose build --no-cache
podman compose up -d
```

---

## 📋 Checklist Déploiement

- [x] Dockerfiles créés (Backend + Frontend)
- [x] docker-compose.yml configuré avec 3 services
- [x] Ports exposés correctement
- [x] CORS configuré pour le frontend
- [x] Configuration MongoDB externalisée
- [x] Fichiers dist du frontend compilés
- [x] Health checks configurés
- [ ] Secrets sécurisés (JWT, passwords) en variables d'environnement
- [ ] Reverse proxy (optionnel pour production)

---

## 🚀 Prochaines Étapes (Optionnel)

1. **Sécurité** : Externaliser les secrets (JWT Secret, passwords) dans un fichier `.env`
2. **Reverse Proxy** : Ajouter Traefik pour unifier les ports
3. **Monitoring** : Ajouter Portainer pour UI visuelle des conteneurs
4. **Tests** : Automatiser les tests via CI/CD
5. **Production** : Déployer sur VPS avec docker-compose

---

## 📞 Support

Pour toute question ou problème :
1. Vérifier les logs : `podman compose logs <service>`
2. Consulter la documentation Podman : https://podman.io/
3. Vérifier les fichiers de configuration locaux

