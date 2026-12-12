# Patoune : boutique de produits pour animaux

Application ASP.NET Core MVC (.NET 10) réalisée dans le cadre des TP 2, 3 et 4
(Entity Framework Core, ASP.NET Identity, vente en ligne).

## Fonctionnalités
- Catalogue de produits par catégorie (alimentation, jouets, paniers, accessoires),
  menu latéral des catégories et pagination
- Authentification et rôles : Admin, Manager, User
- Panier, passage de commande, historique des commandes
- Gestion du stock (diminué à chaque commande)
- Gestion des produits et catégories (Admin et Manager)

## Prérequis
- Visual Studio 2022 avec la charge de travail ASP.NET
- SQL Server LocalDB (installé avec Visual Studio)

## Lancer le projet
1. Ouvrir `WebApplication2.sln`.
2. Dans la console du Gestionnaire de package : `Update-Database`
   (crée la base `MyBaseDB` avec les migrations).
3. Exécuter le script `WebApplication2/Scripts/patoune-donnees.sql`
   (catégories et produits d'exemple).
4. Lancer avec F5.

## Comptes et rôles
1. Créer des comptes avec **Créer un compte**.
2. Créer les rôles `Admin`, `Manager` et `User` via `/Admin/CreateRole`
   (accessible seulement à un Admin : voir ci-dessous).
3. Affecter les rôles dans `/Admin/ListRoles`.

## Auteur
Aya Ali, 3 éme GL, 2026
