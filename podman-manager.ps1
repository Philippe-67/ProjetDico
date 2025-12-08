# Script PowerShell pour gérer Podman Desktop - ProjetDico

param(
    [Parameter(Mandatory=$false)]
    [ValidateSet("start", "stop", "restart", "logs", "status", "shell")]
    [string]$Action = "status"
)

function Show-Menu {
    Write-Host "`n=== ProjetDico Podman Manager ===" -ForegroundColor Cyan
    Write-Host "Usage: .\podman-manager.ps1 [action]" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Actions disponibles:" -ForegroundColor Green
    Write-Host "  start    - Démarrer tous les services"
    Write-Host "  stop     - Arrêter tous les services"
    Write-Host "  restart  - Redémarrer tous les services"
    Write-Host "  logs     - Voir les logs en temps réel"
    Write-Host "  status   - Vérifier l'état des services"
    Write-Host "  shell    - Ouvrir un shell dans le conteneur backend"
    Write-Host ""
    Write-Host "Ports:"
    Write-Host "  Frontend  : http://localhost:8080"
    Write-Host "  Backend   : http://localhost:7239"
    Write-Host "  MongoDB   : localhost:27018"
}

function Start-Services {
    Write-Host "`n▶ Démarrage des services..." -ForegroundColor Green
    podman compose up -d
    if ($?) {
        Write-Host "✅ Services démarrés avec succès" -ForegroundColor Green
        Get-ServiceStatus
    } else {
        Write-Host "❌ Erreur lors du démarrage" -ForegroundColor Red
    }
}

function Stop-Services {
    Write-Host "`n⏹ Arrêt des services..." -ForegroundColor Yellow
    podman compose down
    if ($?) {
        Write-Host "✅ Services arrêtés" -ForegroundColor Green
    } else {
        Write-Host "❌ Erreur lors de l'arrêt" -ForegroundColor Red
    }
}

function Restart-Services {
    Write-Host "`n🔄 Redémarrage des services..." -ForegroundColor Cyan
    Stop-Services
    Start-Sleep -Seconds 2
    Start-Services
}

function Get-ServiceStatus {
    Write-Host "`n📊 État des services:" -ForegroundColor Cyan
    podman compose ps
}

function Show-Logs {
    Write-Host "`n📝 Logs en temps réel (Ctrl+C pour quitter)..." -ForegroundColor Cyan
    podman compose logs -f
}

function Open-Shell {
    Write-Host "`n🔧 Ouverture d'un shell dans le backend..." -ForegroundColor Cyan
    podman exec -it projetdico-backend /bin/sh
}

# Vérifier si on est dans le bon répertoire
if (-not (Test-Path "docker-compose.yml")) {
    Write-Host "❌ Erreur : docker-compose.yml non trouvé" -ForegroundColor Red
    Write-Host "Exécutez ce script depuis la racine du projet ProjetDico" -ForegroundColor Yellow
    exit 1
}

# Exécuter l'action
switch ($Action) {
    "start" { Start-Services }
    "stop" { Stop-Services }
    "restart" { Restart-Services }
    "logs" { Show-Logs }
    "status" { Get-ServiceStatus }
    "shell" { Open-Shell }
    default { Show-Menu }
}
