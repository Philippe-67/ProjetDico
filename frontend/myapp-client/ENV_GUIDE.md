# 📝 Guide de Configuration - Variables d'Environnement

## 🎯 Fichiers .env créés

### `.env` (Pour Docker)
- **Usage** : Build de production dans Docker
- **URL API** : `http://backend:5000/api`
- **Quand** : Utilisé lors du `docker-compose up --build`

### `.env.development` (Pour développement local)
- **Usage** : Développement local sans Docker
- **URL API** : `http://localhost:5000/api`
- **Quand** : Utilisé lors du `npm run dev`

## 🚀 Utilisation

### Développement Local (sans Docker)
```powershell
cd frontend/myapp-client
npm run dev
```
→ Vite utilise automatiquement `.env.development`
→ L'API backend doit tourner sur `localhost:5000`

### Production avec Docker
```powershell
cd c:\Users\A114SR\Repositories\ProjetDico
docker-compose up --build -d
```
→ Le Dockerfile utilise `.env` lors du build
→ Le frontend communique avec le backend via le nom du service Docker

## 🔧 Rebuild après modification

**Important** : Après modification d'un fichier `.env`, vous DEVEZ rebuild :

### En développement local
```powershell
# Redémarrer le serveur de dev (Ctrl+C puis)
npm run dev
```

### En Docker
```powershell
# Rebuild complet
docker-compose down
docker-compose up --build -d
```

## 📊 Variables disponibles

### VITE_API_URL
- **Description** : URL complète de l'API backend (avec `/api`)
- **Format** : `http://host:port/api`
- **Exemples** :
  - Docker : `http://backend:5000/api`
  - Local : `http://localhost:5000/api`
  - Production : `https://api.mondomaine.com/api`

## ⚠️ Points d'attention

1. **Préfixe VITE_** : Toutes les variables d'environnement accessibles dans React **doivent** commencer par `VITE_`
2. **Rebuild obligatoire** : Les variables sont injectées au moment du build, pas au runtime
3. **Pas de secret** : Ne jamais mettre de secrets (API keys, passwords) dans ces fichiers
4. **Gitignore** : Les fichiers `.env` sont ignorés par Git (sécurité)

## 🧪 Test de configuration

### Vérifier l'URL utilisée
Ouvrez la console du navigateur (F12) et tapez :
```javascript
console.log(import.meta.env.VITE_API_URL)
```

### Tester la connectivité
```powershell
# Backend Docker
curl http://localhost:5000/api/word

# Frontend Docker
curl http://localhost:8080
```

## 🐛 Dépannage

### "failed to fetch" ou erreur réseau
1. Vérifiez que le backend est démarré et accessible
2. Vérifiez l'URL dans le bon fichier `.env`
3. Rebuild le frontend après modification
4. Vérifiez la console navigateur pour l'URL utilisée

### "CORS error"
→ Vérifiez la configuration CORS du backend (`Program.cs`)

### Variable non définie
→ Vérifiez que la variable commence bien par `VITE_`
→ Rebuild après ajout d'une nouvelle variable

## 📚 Ressources

- [Documentation Vite - Variables d'environnement](https://vitejs.dev/guide/env-and-mode.html)
- [Documentation Docker Compose](https://docs.docker.com/compose/)
