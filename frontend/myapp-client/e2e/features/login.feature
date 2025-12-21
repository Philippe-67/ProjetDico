Feature: Authentification utilisateur
  Scenario: Connexion avec un compte valide
    Given l'utilisateur est sur la page de connexion
    When il saisit un nom d'utilisateur valide et un mot de passe valide
    And il clique sur le bouton de connexion
    Then il doit être redirigé vers la page d'accueil
    And il voit un message de bienvenue
