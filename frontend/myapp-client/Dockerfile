# ============================================================================
# Dockerfile Frontend - React + Vite avec Nginx
# ============================================================================

# Stage 1: Build avec Node.js 22
FROM node:22-alpine AS build

# Installation des dépendances système nécessaires pour les builds native
RUN apk add --no-cache python3 make g++ bash

WORKDIR /app

# Configuration npm pour éviter les problèmes de certificats
RUN npm config set registry https://registry.npmjs.org/
RUN npm config set strict-ssl false

# Installation des dépendances avec suppression du cache
COPY package*.json ./
RUN npm ci --verbose && npm cache clean --force

# Copie du code source et build avec shell bash
COPY . .
RUN chmod +x node_modules/.bin/tsc node_modules/.bin/vite
RUN bash -c "npm run build"

# Stage 2: Serveur Nginx pour servir l'application
FROM nginx:alpine

# Copie de la configuration Nginx personnalisée
COPY nginx.conf /etc/nginx/nginx.conf

# Copie des fichiers buildés depuis l'étape précédente
COPY --from=build /app/dist /usr/share/nginx/html

# Exposition du port 8080
EXPOSE 8080

# Commande de démarrage de Nginx (unicité et clarté)
CMD ["nginx", "-g", "daemon off;"]