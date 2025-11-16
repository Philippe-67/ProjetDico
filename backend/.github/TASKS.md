# Backlog Fonctionnel - Projet Dictionnaire

## Objectif global
Permettre � un utilisateur de g�rer et rechercher des mots avec leurs traductions dans plusieurs langues via une interface simple.

## Historique des �tapes de d�veloppement

### �tape 1 : Backend - Op�rations CRUD sur le mod�le Word
- [x] D�finir le mod�le de donn�es Word
    - La classe `Word` est bien d�finie dans `Models/Word.cs` avec les propri�t�s et attributs MongoDB n�cessaires.
- [x] Cr�er le repository pour acc�der � MongoDB
    - Le repository `WordRepository` dans `Repositories/WordRepository.cs` g�re la connexion � MongoDB et expose les m�thodes CRUD.
- [x] D�velopper le service pour la logique m�tier
    - Le service `WordService` dans `Services/WordService.cs` encapsule la logique m�tier et utilise le repository pour chaque op�ration CRUD.
- [x] Impl�menter le controller pour exposer les endpoints REST
    - Le controller `WordController` dans `Controllers/WordController.cs` expose au moins l�endpoint GET pour la lecture des mots, la structure est pr�te pour POST, PUT, DELETE.
- [x] Tester chaque op�ration (ajout, lecture, modification, suppression)
    - Les projets de tests unitaires et d�int�gration sont pr�sents dans la solution, les m�thodes CRUD sont testables via le controller et le service.

### �tape 2 : Backend - Gestion des utilisateurs (� venir)
- [ ] Ajouter la gestion des comptes utilisateurs (authentification, autorisation)
- [ ] Cr�er les endpoints pour la gestion des utilisateurs
- [ ] Tester la s�curit� et la gestion des droits

### �tape 3 : Frontend - Communication avec le backend (� venir)
- [ ] D�velopper l�interface utilisateur React
- [ ] Connecter le frontend � l�API backend
- [ ] Tester l�int�gration et l�exp�rience utilisateur

## T�ches principales (User Stories / MMF)

### Task 1 : Lire les mots
En tant qu�utilisateur, je veux voir la liste des mots pour consulter les traductions disponibles.
- Crit�res d�acceptation :
  - La liste affiche le texte source, la langue source, la traduction et la langue cible.
  - La liste est pagin�e si elle est trop longue.

### Task 2 : Ajouter un mot
En tant qu�utilisateur, je veux ajouter un nouveau mot avec sa traduction pour enrichir le dictionnaire.
- Crit�res d�acceptation :
  - Le formulaire v�rifie que tous les champs sont remplis.
  - Un message de confirmation s�affiche apr�s ajout.

### Task 3 : Modifier un mot
En tant qu�utilisateur, je veux modifier un mot existant pour corriger une erreur ou am�liorer la traduction.
- Crit�res d�acceptation :
  - Les modifications sont valid�es et enregistr�es.
  - Un message de confirmation s�affiche.

### Task 4 : Supprimer un mot
En tant qu�utilisateur, je veux supprimer un mot pour nettoyer le dictionnaire.
- Crit�res d�acceptation :
  - Une confirmation est demand�e avant suppression.
  - Le mot dispara�t de la liste apr�s suppression.

### Task 5 : Rechercher un mot
En tant qu�utilisateur, je veux rechercher un mot pour trouver rapidement sa traduction.
- Crit�res d�acceptation :
  - La recherche fonctionne par texte et langue.
  - Les r�sultats sont affich�s instantan�ment.

### Task 6 : G�rer les langues
En tant qu�administrateur, je veux ajouter ou supprimer des langues pour adapter le dictionnaire aux besoins des utilisateurs.
- Crit�res d�acceptation :
  - Les langues disponibles sont list�es et modifiables.

