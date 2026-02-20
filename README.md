# 📐 N-Tier Architecture Guide for .NET Core REST API

This document explains the architecture used in this .NET Core REST API project. It is designed for modular, scalable code generation and maintenance using a clean N-Tier structure.

---

## 🔷 Architecture Overview

### 1. API Layer (`Q3.API`)
- Contains controllers.
- Inherits from `ApiBaseController`.
- Uses attribute-based routing.
- Handles request validation via filters.
- Injects business services via constructor.
- Returns structured responses using a standard wrapper.

### 2. Business Layer (`Q3.Business`)
- Contains all business logic and use case orchestration.
- Each service implements an interface (e.g., `ISrpOneService`).
- Interacts with:
  - **Repositories** (from `Data` layer) for database operations.
  - **Integration Services** (from `Integration` layer) for third-party REST API calls.
- No direct use of EF Core or HTTP logic.

### 3. Data Layer (`Q3.Data`)
- Manages database access using **EF Core** with a shared `EfDBContext`.
- Entities reside in `Entities/`.
- Uses Repository Pattern:
  - Generic `IRepository<T>`
  - Specific repositories (e.g., `IProductInventoryRepository`)
- Repositories are injected into business layer.

### 4. Integration Layer (`Q3.Integration`)
- Manages **external REST API** calls using **Refit**.
- Structured by domain (e.g., `ProductService`, `SystemService`).
- Uses `ITokenProvider` for secure access.
- No direct business logic here.

### 5. Shared Layer (`Q3.Shared`)
- Common types used across layers:
  - DTOs (e.g., `ProductInventoryDto`, `CreateProductInventoryDto`)
  - Enums, Helpers, Pagination, Constants
  - Validators using FluentValidation
  - `ServiceOperationResult<T>` as the standard response wrapper

---

## 📦 Folder Structure & Naming Conventions

| Layer | Folder | Naming Examples |
|-------|--------|------------------|
| API Controller | `Q3.API.Controllers` | `ProductInventoryController.cs` |
| Business Interface | `Q3.Business.IBusinessServices` | `IProductInventoryService.cs` |
| Business Implementation | `Q3.Business.BusinessServices` | `ProductInventoryService.cs` |
| Repository Interface | `Q3.Data.IRepository` | `IProductInventoryRepository.cs` |
| Repository Implementation | `Q3.Data.Repository` | `ProductInventoryRepository.cs` |
| DTOs | `Q3.Shared.DTO.MainData` | `ProductInventoryDto`, `CreateProductInventoryDto` |
| Validators | `Q3.Shared.Validators.MainData` | `CreateProductInventoryDtoValidator.cs` |
| DI Config | `Q3.API.DI` | `DependancyInjector.cs` |

---

## 🧠 Expectations from ChatGPT

When a functional requirement is provided, ChatGPT should generate code for:

1. **Entity** in `Q3.Data.Entities`
2. **Repository Interface & Implementation**
3. **Business Interface & Implementation**
4. **DTOs** in `Q3.Shared.DTO.MainData`
5. **Validators** in `Q3.Shared.Validators.MainData`
6. **AutoMapper profile mappings**
7. **Controller** with CRUD and custom endpoints
8. **Dependency Injection** entries

> 🔁 Business Layer interacts with:
> - **Repositories** for database operations
> - **Integrations** for third-party API calls

All code should follow the naming, layering, and structure described above.

---

## ✅ Example Usage Prompt

Prompt:

I am working on a .NET Core REST API project that uses a custom N-Tier architecture. The architecture has the following structure and conventions:

🔷 Architecture Overview
Layers:

API Layer (Q3.API)

Contains controllers.

Inherits from ApiBaseController.

Uses attribute-based routing.

Handles request validation via filters.

Injects business services via constructor.

Returns structured responses using a standard wrapper.

Business Layer (Q3.Business)

Contains all business logic and use case orchestration.

Each service implements an interface (e.g., ISrpOneService).

Interacts with:

Repositories (from the Data layer) for database operations.

Integration Services (from the Integration layer) for third-party REST API calls.

Contains no EF Core or HTTP logic directly — everything is delegated to lower layers.

Data Layer (Q3.Data)

Manages database access using EF Core and a shared EfDBContext.

Entities are in Entities/.

Repositories are split into:

Generic IRepository<T> base

Specific repositories like IProductInventoryRepository

Repository pattern is used for data access abstraction.

Injected into business services.

Integration Layer (Q3.Integration)

Manages external REST API calls using Refit.

Structured by domain: e.g., ProductService, SystemService.

Uses ITokenProvider for authorization.

Integration DTOs and Refit interfaces are kept in clearly defined folders.

Shared Layer (Q3.Shared)

Common types used across layers:

DTOs (e.g., ProductInventoryDto, CreateProductInventoryDto)

Enums, Helpers, Pagination, Constants

Validators using FluentValidation

Response wrapper (ServiceOperationResult<T>)

Folder organization by domain (e.g., DTO/MainData/)

AutoMapper Layer (Q3.AutoMapper)

Contains AutoMapper MappingProfile.cs files for:

Mapping between Entities ↔ Business DTOs

Mapping between Integration DTOs ↔ Business DTOs

📦 Naming & Conventions
Controller: XController.cs in Q3.API.Controllers, inherits from ApiBaseController

Business Service Interface: IXService.cs in Q3.Business.IBusinessServices/

Business Service Implementation: XService.cs in Q3.Business.BusinessServices/

Repository Interface: IXRepository.cs in Q3.Data.IRepository/

Repository Implementation: XRepository.cs in Q3.Data.Repository/

DTOs: In Q3.Shared.DTO.MainData/ — follow naming like XDto, CreateXDto, UpdateXDto

Validators: One per DTO, in Q3.Shared.Validators.MainData/

DI: All dependencies are registered via DependancyInjector.cs in Q3.API.DI/

🧠 Expectation from You (ChatGPT)
When I give you a business requirement, please generate the following code artifacts using the above architecture:

Entity (Q3.Data.Entities)

Repository Interface & Implementation

Business Interface & Implementation

DTOs (Q3.Shared.DTO.MainData)

Validators (Q3.Shared.Validators.MainData)

AutoMapper profile entries

Controller with CRUD and other endpoints

DI entries for all services and repositories

The output should follow naming and folder conventions exactly. Business services should call repositories for database operations and integration services for third-party calls.