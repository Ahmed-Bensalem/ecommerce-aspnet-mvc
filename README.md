# MaBoutique – site e-commerce ASP.NET Core MVC

Projet .NET – 2 FIGL.

## Stack
- ASP.NET Core MVC (.NET 9)
- Entity Framework Core 9 + MySQL (Pomelo)
- ASP.NET Core Identity pour les comptes
- Bootstrap 5

## Lancer le projet
1. Démarrer WAMP (MySQL sur `localhost:3306`).
2. Vérifier la chaîne de connexion dans `ECommerce.Web/appsettings.json`.
3. Lancer :
   ```
   cd ECommerce.Web
   dotnet run
   ```
4. Ouvrir http://localhost:5053

Au premier lancement, la base `ecommerce_db` est créée (migrations EF Core) et remplie avec 6 catégories, 30 produits et deux comptes :

| Rôle   | Email                   | Mot de passe |
|--------|-------------------------|--------------|
| Admin  | admin@maboutique.test   | Admin123     |
| Client | client@maboutique.test  | Client123    |

Le domaine `.test` est réservé : ces adresses ne peuvent jamais recevoir de vrai email.

Les coordonnées de la boutique (affichées sur les factures) sont dans `appsettings.json`, section `Shop`.

## Fonctionnalités
- **Catalogue** : pagination, filtres (catégorie, prix, recherche), tri (popularité, nouveautés, prix), page détail avec galerie.
- **Panier** : ajout, modification des quantités, suppression, total. Stocké en base, lié au compte.
- **Commande** : adresse de livraison, choix du paiement (simulé), numéro de commande généré (`CMD-AAAAMMJJ-XXXXXX`).
- **Compte** : inscription, connexion, profil modifiable, historique des commandes, changement de mot de passe.
- **Facture PDF** : générée avec QuestPDF, téléchargeable depuis la confirmation, le profil et l'admin.
- **Email de facture** : envoyé automatiquement après chaque commande, avec la facture en pièce jointe. Le client et l'admin peuvent la renvoyer.
- **Admin** (`/Admin`) : tableau de bord, CRUD produits (avec upload d'images) et catégories, suivi des commandes.

## Emails
Les emails partent en arrière-plan (file d'attente + `BackgroundService`), la commande n'attend donc pas le serveur mail.

Par défaut (`"Mode": "Folder"`), aucun serveur n'est nécessaire : chaque email est enregistré en `.eml` dans `ECommerce.Web/emails/`. Double-cliquer dessus pour l'ouvrir dans Outlook ou Courrier.

Pour un vrai envoi (ex. Gmail avec un mot de passe d'application) :
```
cd ECommerce.Web
dotnet user-secrets set "Email:Mode" "Smtp"
dotnet user-secrets set "Email:Host" "smtp.gmail.com"
dotnet user-secrets set "Email:User" "votre.adresse@gmail.com"
dotnet user-secrets set "Email:Password" "mot-de-passe-application"
dotnet user-secrets set "Email:FromAddress" "votre.adresse@gmail.com"
```
Le mot de passe reste dans les user-secrets, jamais dans le code.

## Structure
```
ECommerce.Web/
├─ Models/          entités (Product, Category, Order…)
├─ Data/            AppDbContext, seed, intercepteur InnoDB
├─ Services/        logique métier (catalogue, panier, commandes, images, factures, emails)
├─ ViewModels/      modèles des vues
├─ Controllers/     partie boutique
├─ Areas/Admin/     partie administration
├─ Views/
└─ Migrations/
docs/
├─ diagramme-de-classes.png / .svg
├─ diagramme-cas-utilisation.png / .svg
├─ diagramme-sequence-commande.png / .svg
├─ diagramme-activite-achat.png / .svg
├─ diagramme-architecture.png / .svg
├─ schema-base-de-donnees.png / .svg
└─ schema-base-de-donnees.sql
```

## Remarque WAMP
WAMP utilise MyISAM par défaut (pas de clés étrangères). L'application force InnoDB à chaque connexion (`Data/InnoDbInterceptor.cs`), donc rien à changer dans `my.ini`.
