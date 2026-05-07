# 🛒 Retail Operations & Inventory Intelligence Platform - Build Plan

This 3-week build plan breaks down the project into manageable phases, ensuring you hit all the key enterprise requirements (C#, .NET Core, SQL Server, Distributed Systems, and DevOps).

## 📅 Week 1: Data, API, and Core Logic
**Goal**: Build the robust backend foundation using EF Core and ASP.NET Core Web API.

*   **Day 1: Database & EF Core Setup**
    *   Configure SQL Server connection string in `appsettings.json`.
    *   Set up Dependency Injection for `RetailContext` in the API project.
    *   Create initial Entity Framework Core migrations (`dotnet ef migrations add InitialCreate`).
    *   Apply the migration to create the database (`dotnet ef database update`).
    *   Seed the database with sample data (Stores, Products, Initial Inventory).

*   **Day 2: Core API Endpoints (CRUD)**
    *   Build `ProductsController`: `GET`, `POST`, `PUT`, `DELETE`.
    *   Build `StoresController`: `GET`, `POST`.
    *   Build `InventoryController`: `GET` inventory by Store ID.

*   **Day 3: Business Logic Layer**
    *   Implement an `InventoryService` in the `Application` project.
    *   Add logic to check for low-stock items based on the `RestockThreshold`.
    *   Create a method to generate a `RestockRequest` when inventory falls below the threshold.

*   **Day 4-5: Advanced SQL & Stored Procedures**
    *   Write a SQL Migration to add a stored procedure: `sp_GetLowStockItems`.
    *   Write a SQL Migration to add a stored procedure: `sp_CalculateSalesVelocity` (using window functions/aggregations).
    *   Integrate these stored procedures into EF Core using `.FromSqlRaw()`.

---

## 📅 Week 2: UI & Distributed Worker Service
**Goal**: Build the MVC interface for users and the background worker for distributed system elements.

*   **Day 1-2: Internal Web Portal (ASP.NET Core MVC)**
    *   Set up views for `Dashboard` (overall inventory health).
    *   Add a page to list Products and Stores.
    *   Add a specific "Store Details" page that lists current inventory levels.
    *   *Note: Ensure the Web project connects to the API project via `HttpClient` (or shares the Application layer if monolithic).*

*   **Day 3: Manual Restock Requests**
    *   Add a form in the Web portal for Store Managers to submit a `RestockRequest`.
    *   Create an endpoint in the API to receive and store these requests.
    *   Display pending requests on the Dashboard.

*   **Day 4-5: Background Worker Service**
    *   Develop the `RetailWorker` in the `Worker` project.
    *   Configure it to periodically poll the database for low inventory (simulating an automated system check).
    *   Automate the creation of `RestockRequests` when thresholds are met.
    *   *Stretch*: Instead of direct DB polling, implement a basic message queue (Azure Service Bus or RabbitMQ) where the API publishes "InventoryUpdated" events, and the Worker consumes them.

---

## 📅 Week 3: Testing, DevOps, and Polish
**Goal**: Elevate the app to "Enterprise-Grade" to impress interviewers.

*   **Day 1: Unit & Integration Testing**
    *   Write xUnit tests in the `Tests` project.
    *   Test the `InventoryService` logic (mocking the `RetailContext`).
    *   Write basic API integration tests using `WebApplicationFactory`.

*   **Day 2: Authentication & Authorization (Stretch)**
    *   Add JWT Authentication to the API.
    *   Protect specific endpoints (e.g., only "Managers" can approve restock requests).

*   **Day 3: Azure DevOps Setup (Repos & Boards)**
    *   Create a project in Azure DevOps.
    *   Push this code to an Azure Repo.
    *   Create User Stories in Azure Boards mapping to the features you built.

*   **Day 4: CI/CD Pipelines**
    *   Create an `azure-pipelines.yml` file.
    *   Configure the pipeline to run `dotnet build` and `dotnet test`.
    *   *Stretch*: Add deployment steps to publish the API and Web app to Azure App Services.

*   **Day 5: Portfolio Prep & Clean Up**
    *   Write a comprehensive `README.md` (include screenshots, arch diagrams, and setup instructions).
    *   Clean up unused namespaces and ensure consistent code style.
    *   Prepare your talking points tying this project to the job description requirements.

## 🛠️ Next Steps To Take Systematically:
1. Configure `appsettings.json` with a SQL Server connection string.
2. Run your first EF Core migration.
3. Build the first API Controller.
