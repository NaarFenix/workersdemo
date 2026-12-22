# Gestion des Travailleurs

## Présentation

**Gestion des Travailleurs** est une application web créée avec **ASP.NET Core (.NET 11)**.

Elle permet de gérer les travailleurs à travers deux opérations :

| Méthode | Action |
|---|---|
| `GET` | Afficher les travailleurs |
| `POST` | Ajouter un nouveau travailleur |

## Aperçu

[Interface principale de l'application](https://github.com/NaarFenix/WorkersApp/blob/main/images/image1.png) ([image](https://github.com/NaarFenix/WorkersApp/raw/main/images/image1.png))

*Figure 1 : Interface de gestion des travailleurs*

## Technologies utilisées

- .NET 11 / ASP.NET Core
- Entity Framework Core (EF Core)
- PostgreSQL
- HTMX
- HTML
- CSS

## Base de données

L'application utilise **PostgreSQL** pour enregistrer les informations des travailleurs.

### Structure de la table `Workers`

| Champ | Type C# | Type SQL | Description |
|---|---|---|---|
| `Id` | `int` | `INTEGER` (clé primaire) | Identifiant du travailleur |
| `FullName` | `string` | `VARCHAR` / `TEXT` | Nom complet |
| `Role` | `string` | `VARCHAR` / `TEXT` | Poste occupé |
| `Wage` | `decimal` | `NUMERIC` | Salaire du travailleur |

## Fonctionnement

L'application utilise **EF Core** pour communiquer avec PostgreSQL. **HTMX** permet d'envoyer des requêtes au serveur et de mettre à jour les éléments de la page sans recharger toute l'interface.

## Objectif du projet

Ce projet permet de pratiquer le développement web avec ASP.NET Core, EF Core, PostgreSQL et HTMX, notamment la gestion des données et les opérations CRUD.