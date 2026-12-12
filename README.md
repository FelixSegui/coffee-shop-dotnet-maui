# Coffee Ordering & Farm Tipping App (.NET MAUI)

A cross-platform desktop app for placing coffee orders and **tipping the farms** that produce the beans. Built with .NET MAUI using the MVVM pattern, with Entity Framework Core on SQL Server for data access.

Group project (program design assignment) in the course SYSA14 at Lund University (spring 2024).

## Features

- **Customer management:** create, update, delete and search customers
- **Product selection:** build an order from the product catalogue and execute it, saving the order and its order lines in one go
- **Tipping:** add a tip to an order, credited to the coffee farm
- **Order history:** a customer's orders, the products in each order and information about the farms behind them
- IDs generated from the database (auto-increment)

## Architecture

```
Informatics.MauiTippingSystem
├── Models/        Customer, Order, OrderProduct, Product, Farm, Reseller
├── Contexts/      TippingSystemContext (EF Core DbContext)
├── Services/      One service per entity, behind interfaces in Services/Contracts
├── ViewModels/    HomeViewModel, ProductSelectionViewModel, OrderHistoryViewModel
└── Pages/         XAML views: Home, Product selection, Order history
```

Views bind to view models. View models depend on service interfaces, and services use the EF Core context. Configuration, including the connection string, is read from `appsettings.json`.

**Tech:** C#, .NET 8, .NET MAUI (Windows and Mac Catalyst), MVVM, Entity Framework Core 8, SQL Server.

## My contribution

I made 34 of the 49 commits. My main areas:

- The **order flow** on the product selection page, including the *execute order* logic that saves orders with their products
- The **tipping** feature and the **order history** page with farm information
- **Customer CRUD** and the start page with search
- Restructuring the **models, view models and database schema** midway through the project

Written by hand in 2024, essentially without AI assistance.

## Running it locally

1. Install the **.NET 8 SDK** and the MAUI workload: `dotnet workload install maui`
2. Create a SQL Server database named `TippingSystem` with tables matching the models in `Models/`.
3. Edit `Informatics.MauiTippingSystem/appsettings.json` and fill in your server, user and password.
4. Run it:
   - macOS: `dotnet build -t:Run -f net8.0-maccatalyst`
   - Windows: open `Informatics.MauiTippingSystem.sln` in Visual Studio and run the Windows target
