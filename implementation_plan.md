# Product CRUD using Clean Architecture and EF Core

This implementation plan outlines the steps to build a Product CRUD API using Clean Architecture principles and Entity Framework Core in the `MarketCore` solution.

## User Review Required
> [!IMPORTANT]
> Please review this plan, particularly the database choice. I'm proposing **SQLite** for ease of cross-platform setup without needing SQL Server installed, but if you prefer **SQL Server** (e.g., LocalDB), please let me know and I will adjust!
>
> I am proposing standard n-tier clean architecture services. If you prefer the CQRS pattern (using MediatR), let me know.

## Proposed Changes

We will restructure the solution to follow the standard Clean Architecture pattern with 4 main layers:

### 1. MarketCore.Core (Domain Layer)
This project contains enterprise logic and types. It will have no dependencies on other projects.
#### [NEW] `MarketCore.Core/MarketCore.Core.csproj`
#### [NEW] `MarketCore.Core/Entities/Product.cs`
- Properties: `Id`, `Name`, `Description`, `Price`
#### [NEW] `MarketCore.Core/Interfaces/IProductRepository.cs`

---

### 2. MarketCore.Application (Use Cases / Services Layer)
This project dictates business rules and use cases. It depends on `MarketCore.Core`.
#### [NEW] `MarketCore.Application/MarketCore.Application.csproj`
#### [NEW] `MarketCore.Application/DTOs/ProductDto.cs`
#### [NEW] `MarketCore.Application/DTOs/CreateProductDto.cs`
#### [NEW] `MarketCore.Application/DTOs/UpdateProductDto.cs`
#### [NEW] `MarketCore.Application/Interfaces/IProductService.cs`
#### [NEW] `MarketCore.Application/Services/ProductService.cs`

---

### 3. MarketCore.Infrastructure (Data Access Layer)
This project implements data access using EF Core. It depends on `MarketCore.Core` and `MarketCore.Application`.
#### [NEW] `MarketCore.Infrastructure/MarketCore.Infrastructure.csproj`
#### [NEW] `MarketCore.Infrastructure/Data/MarketCoreDbContext.cs`
#### [NEW] `MarketCore.Infrastructure/Repositories/ProductRepository.cs`
*NuGet Packages to add:*
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore`

---

### 4. MarketCore.API (Presentation Layer)
This is the existing Web API project. We will update it to wire everything together. It depends on `MarketCore.Application` and `MarketCore.Infrastructure`.
#### [MODIFY] `MarketCore.API/MarketCore.API.csproj`
- Add references to Application and Infrastructure projects.
- Add `Microsoft.EntityFrameworkCore.Design` & `Microsoft.EntityFrameworkCore.Tools` packages.
#### [MODIFY] `MarketCore.API/appsettings.json`
- Add connection string for the database.
#### [NEW] `MarketCore.API/Controllers/ProductsController.cs`
- Include `GET`, `GET {id}`, `POST`, `PUT`, `DELETE` endpoints.
#### [MODIFY] `MarketCore.API/Program.cs`
- Configure DI (Dependency Injection) for Services, Repositories, and DbContext.

---

### 5. Solution File
We will update the `.slnx` file to include all new projects.
#### [MODIFY] `MarketCore.slnx`

## Open Questions

1. **Database Provider:** We will use SQL Server.
2. **Entity Design:** Should the `Product` entity include any additional fields (e.g., `CreatedAt`, `StockQuantity`)? I will use standard Id, Name, Description, Price for now.

## Verification Plan

### Automated Steps
1. The C# solution will build successfully without errors.
2. EF Core migrations will be created and applied successfully using the dotnet CLI tool.

### Manual Verification
1. Run the `MarketCore.API` application.
2. Navigate to the Swagger UI in the browser.
3. Test all five endpoints (`GET` all, `GET` by ID, `POST`, `PUT`, `DELETE`) from Swagger to verify they interact with the database correctly.
