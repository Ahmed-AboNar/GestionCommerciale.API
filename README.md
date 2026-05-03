Gestion Commerciale - Business Management System
A robust commercial management system (Sales, Purchases, Inventory, Accounting) developed using ASP.NET Core Web API 9 following Clean Architecture principles.
Features
Inventory Management
Automatic stock updates during sales and purchases
Sales & Purchases Management
Full support for taxes and discounts
Complete transaction tracking
Accounting
Profitability calculation
Financial reports generation
Security
Authentication and Authorization using JWT Bearer
ASP.NET Identity integration
Localization
API responses and error messages in French
Exporting
Export data to CSV / Excel formats
Architecture
The project is structured into four main layers:
Domain
Core entities and business logic
Application
Services, DTOs, mapping, and interfaces
Infrastructure
Data access (Entity Framework Core), security, and external services
API
RESTful endpoints, middlewares, and Swagger documentation
Installation & Setup
Prerequisites
.NET 9 SDK
SQL Server (LocalDB)
Configuration
Update the connection string in appsettings.json:
"ConnectionStrings": {  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GestionCommercialeDb;Trusted_Connection=True;MultipleActiveResultSets=true"}
Run the Project
Clone the repository
Run the GestionCommerciale.API project
The database will be created and seeded automatically on first run
Default Seed User
Email: admin@system.com
Password: Admin123!
API Documentation
Swagger UI available in development mode:
https://localhost:7030/swagger

