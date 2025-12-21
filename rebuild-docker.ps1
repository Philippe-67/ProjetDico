# ============================================================================
# Script de Rebuild et Redémarrage Docker - ProjetDico
# ============================================================================
# 
# Ce script automatise le rebuild complet de l'application après modification
# des fichiers .env ou du code source
#
# Usage: .\rebuild-docker.ps1
# ============================================================================

param(
    [switch]$SkipBuild,
    [switch]$Logs
)

Write-Host "============================================================================" -ForegroundColor Cyan
Write-Host "  REBUILD ET REDÉMARRAGE DOCKER - ProjetDico" -ForegroundColor Cyan
Write-Host "============================================================================" -ForegroundColor Cyan
Write-Host ""

# Définir le répertoire du projet
$ProjectRoot = "c:\Users\A114SR\Repositories\ProjetDico"
$FrontendPath = Join-Path $ProjectRoot "frontend\myapp-client"

# Vérifier que nous sommes dans le bon répertoire
if (-not (Test-Path (Join-Path $ProjectRoot "docker-compose.yml"))) {
    Write-Host "❌ Erreur: docker-compose.yml non trouvé!" -ForegroundColor Red
    Write-Host "   Assurez-vous d'être dans le répertoire du projet" -ForegroundColor Yellow
    exit 1
}

# Étape 1: Vérifier les fichiers .env
Write-Host "📋 Étape 1: Vérification des fichiers .env" -ForegroundColor Yellow
Write-Host ""

$EnvFile = Join-Path $FrontendPath ".env"
$EnvDevFile = Join-Path $FrontendPath ".env.development"

if (Test-Path $EnvFile) {
    Write-Host "✅ Fichier .env trouvé" -ForegroundColor Green
    $EnvContent = Get-Content $EnvFile | Select-String "VITE_API_URL"
    Write-Host "   → $EnvContent" -ForegroundColor Gray
} else {
    Write-Host "❌ Fichier .env manquant!" -ForegroundColor Red
    exit 1
}

if (Test-Path $EnvDevFile) {
    Write-Host "✅ Fichier .env.development trouvé" -ForegroundColor Green
    $EnvDevContent = Get-Content $EnvDevFile | Select-String "VITE_API_URL"
    Write-Host "   → $EnvDevContent" -ForegroundColor Gray
} else {
    Write-Host "⚠️  Fichier .env.development manquant (optionnel)" -ForegroundColor Yellow
}

Write-Host ""

# Étape 2: Build du frontend (optionnel)
if (-not $SkipBuild) {
    Write-Host "🔨 Étape 2: Build du frontend React" -ForegroundColor Yellow
    Write-Host ""
    
    Push-Location $FrontendPath
    
    Write-Host "   → Installation des dépendances..." -ForegroundColor Gray
    npm install --silent
    
    Write-Host "   → Build de production..." -ForegroundColor Gray
    npm run build
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Build du frontend réussi" -ForegroundColor Green
    } else {
        Write-Host "❌ Erreur lors du build du frontend!" -ForegroundColor Red
        Pop-Location
        exit 1
    }
    
    Pop-Location
    Write-Host ""
} else {
    Write-Host "⏭️  Étape 2: Build du frontend ignoré (option -SkipBuild)" -ForegroundColor Yellow
    Write-Host ""
}

# Étape 3: Arrêt des containers existants
Write-Host "🛑 Étape 3: Arrêt des containers Docker" -ForegroundColor Yellow
Write-Host ""

Push-Location $ProjectRoot

docker-compose down

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Containers arrêtés" -ForegroundColor Green
} else {
    Write-Host "⚠️  Aucun container en cours d'exécution" -ForegroundColor Yellow
}

Write-Host ""

# Étape 4: Rebuild et démarrage des containers
Write-Host "🚀 Étape 4: Rebuild et démarrage des containers" -ForegroundColor Yellow
Write-Host ""

Write-Host "   → Build des images Docker..." -ForegroundColor Gray
docker-compose build --no-cache

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Erreur lors du build des images Docker!" -ForegroundColor Red
    Pop-Location
    exit 1
}

Write-Host "   → Démarrage des containers..." -ForegroundColor Gray
docker-compose up -d

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Erreur lors du démarrage des containers!" -ForegroundColor Red
    Pop-Location
    exit 1
}

Write-Host "✅ Containers démarrés" -ForegroundColor Green
Write-Host ""

# Étape 5: Attendre que les services soient prêts
Write-Host "⏳ Étape 5: Attente du démarrage des services (30 secondes)..." -ForegroundColor Yellow
Write-Host ""

for ($i = 30; $i -gt 0; $i--) {
    Write-Host "`r   → $i secondes restantes..." -NoNewline -ForegroundColor Gray
    Start-Sleep -Seconds 1
}
Write-Host "`r   → Terminé!                  " -ForegroundColor Gray
Write-Host ""

# Étape 6: Vérification du statut des containers
Write-Host "✅ Étape 6: Vérification du statut des containers" -ForegroundColor Yellow
Write-Host ""

$Containers = docker ps --filter "name=myapp" --format "table {{.Names}}\t{{.Status}}\t{{.Ports}}"
Write-Host $Containers
Write-Host ""

# Étape 7: Tests de connectivité
Write-Host "🧪 Étape 7: Tests de connectivité" -ForegroundColor Yellow
Write-Host ""

# Test Backend
Write-Host "   → Test du backend (http://localhost:5000/api/word)..." -ForegroundColor Gray
try {
    $BackendResponse = Invoke-WebRequest -Uri "http://localhost:5000/api/word" -UseBasicParsing -TimeoutSec 5 -ErrorAction Stop
    if ($BackendResponse.StatusCode -eq 200) {
        Write-Host "✅ Backend accessible (Status: 200)" -ForegroundColor Green
    }
} catch {
    Write-Host "❌ Backend non accessible: $($_.Exception.Message)" -ForegroundColor Red
}

# Test Frontend
Write-Host "   → Test du frontend (http://localhost:8080)..." -ForegroundColor Gray
try {
    $FrontendResponse = Invoke-WebRequest -Uri "http://localhost:8080" -UseBasicParsing -TimeoutSec 5 -ErrorAction Stop
    if ($FrontendResponse.StatusCode -eq 200) {
        Write-Host "✅ Frontend accessible (Status: 200)" -ForegroundColor Green
    }
} catch {
    Write-Host "❌ Frontend non accessible: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""

# Résumé final
Write-Host "============================================================================" -ForegroundColor Cyan
Write-Host "  RÉSUMÉ" -ForegroundColor Cyan
Write-Host "============================================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "🌐 URLs d'accès:" -ForegroundColor White
Write-Host "   → Frontend: http://localhost:8080" -ForegroundColor Gray
Write-Host "   → Backend:  http://localhost:5000/api" -ForegroundColor Gray
Write-Host "   → MongoDB:  localhost:27017" -ForegroundColor Gray
Write-Host ""
Write-Host "📊 Commandes utiles:" -ForegroundColor White
Write-Host "   → Voir les logs:     docker-compose logs -f" -ForegroundColor Gray
Write-Host "   → Arrêter:           docker-compose down" -ForegroundColor Gray
Write-Host "   → Redémarrer:        docker-compose restart" -ForegroundColor Gray
Write-Host "   → Statut:            docker ps" -ForegroundColor Gray
Write-Host ""

# Option: Afficher les logs
if ($Logs) {
    Write-Host "📜 Affichage des logs (Ctrl+C pour quitter):" -ForegroundColor Yellow
    Write-Host ""
    docker-compose logs -f
}

Pop-Location

Write-Host "✅ Script terminé avec succès!" -ForegroundColor Green
Write-Host ""
