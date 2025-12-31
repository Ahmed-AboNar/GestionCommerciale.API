# Gestion Commerciale - Système de Gestion

Système robuste de gestion commerciale (Ventes, Achats, Stock, Comptabilité) développé avec **ASP.NET Core Web API 9** en suivant l'architecture **Clean Architecture**.

## Fonctionnalités

- **Gestion des Stocks** : Mise à jour automatique des stocks lors des ventes et des achats.
- **Gestion des Ventes & Achats** : Support complet des taxes et des remises.
- **Comptabilité** : Calcul de la rentabilité et rapports financiers.
- **Sécurité** : Authentification et autorisation via JWT Bearer et ASP.NET Identity.
- **Localisation** : Réponses et messages d'erreur en Français 🇫🇷.
- **Exports** : Exportation des données au format CSV/Excel.

## Architecture

Le projet est divisé en quatre couches :
1. **Domain** : Entités et logique métier de base.
2. **Application** : Services, DTOs, Mapping et Interfaces.
3. **Infrastructure** : Accès aux données (EF Core), Sécurité et Services externes.
4. **API** : Points d'entrée RESTful, Middlewares et Documentation Swagger.

## Installation & Configuration

### Prérequis
- .NET 9 SDK
- SQL Server (LocalDB)

### Configuration
Modifiez la chaîne de connexion dans `appsettings.json` :
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GestionCommercialeDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### Lancement
1. Clonez le repository.
2. Exécutez le projet `GestionCommerciale.API`.
3. La base de données sera créée et initialisée automatiquement au premier lancement.

## Identifiants par défaut (Seed Data)
- **Email** : `admin@system.com`
- **Mot de passe** : `Admin123!`

## Documentation API
Accédez au Swagger UI à l'adresse suivante (en mode développement) :
`https://localhost:7030/swagger`
