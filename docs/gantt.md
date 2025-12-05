# Diagramme de Gantt – Projet Dictionnaire

Ce fichier Mermaid permet de visualiser le planning du projet, incluant CI/CD et Dockerisation.

````mermaid
gantt
    title Projet Dictionnaire - Gantt
    dateFormat  YYYY-MM-DD
    section Analyse
    Analyse des besoins         :a1, 2025-11-19,3d
    section Conception
    Conception technique        :a2, after a1,4d
    section Développement Backend
    Modèle, repo, service       :b1, after a2,7d
    Auth, sécurité              :b2, after b1,4d
    section Développement Frontend
    UI, navigation              :c1, after a2,7d
    section Intégration
    Intégration front/back      :d1, after b2,4d
    section Dockerisation
    Dockerfiles backend/front   :e1, after d1,5d
    section CI/CD
    Configuration CI/CD         :f1, after e1,4d
    section Tests
    Tests unitaires/intégration :g1, after f1,4d
    section Production
    Préparation prod            :h1, after g1,3d
    Déploiement                 :i1, after h1,2d
    section Communication
    Formation/documentation     :j1, after i1,2d
    Support initial             :k1, after j1,3d
````

## Utilisation
- Copiez ce bloc dans un fichier `.md` compatible Mermaid (ex : `docs/gantt.md`).
- Visualisez-le dans VS Code (extension "Markdown Preview Mermaid Support") ou sur un site comme [Mermaid Live Editor](https://mermaid.live/).

## Conseils
- Mettez à jour les dates selon l’avancement réel.
- Ajoutez/supprimez des tâches selon vos besoins.
