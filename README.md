# MES Simulator

A simulated Manufacturing Execution System (MES) environment demonstrating:

- **Background service** – asynchronous TCP data ingestion from a machine simulator
- **Concurrency** – safe SQL Server writes with semaphore-controlled access
- **SignalR** – real-time telemetry pushed to a Blazor dashboard
- **Error-state recovery** – data buffering when the database connection drops, with automatic flush when reconnected

## Tech Stack

- **C# / .NET 10**
- **SQL Server** (Express, LocalDB, or full instance)
- **SignalR**
- **Clean Architecture** – Domain, Application, Infrastructure, Api, Blazor (Data separate from UI)

## Project Structure

```
MES-Simulator/
├── src/
│   ├── MES.Simulator.Domain/        # Entities, interfaces
│   ├── MES.Simulator.Application/   # DTOs, ViewModels, service interfaces
│   ├── MES.Simulator.Infrastructure/ # EF Core, repositories, TCP listener, buffering
│   ├── MES.Simulator.Api/          # SignalR hub, controllers, background service
│   └── MES.Simulator.Blazor/       # Real-time telemetry dashboard
├── simulators/
│   └── MES.Simulator.MachineSimulator/  # TCP client that sends sample telemetry
└── tests/
    └── MES.Simulator.Tests/        # Unit tests
```

## Prerequisites

- .NET 10 SDK
- SQL Server (LocalDB, Express, or full instance)

## Connection String (User Secrets)

Store your connection string in user secrets to avoid committing it:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=MES_Simulator;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true" --project src/MES.Simulator.Api
```

Replace `YOUR_SERVER` with your SQL Server instance (e.g. `localhost`, `(localdb)\mssqllocaldb`, or your machine name).

## Quick Start

1. **Create the database** (from solution root; run migrations first if needed):

   ```bash
   dotnet ef migrations add InitialCreate --project src/MES.Simulator.Infrastructure --startup-project src/MES.Simulator.Api
   dotnet ef database update --project src/MES.Simulator.Infrastructure --startup-project src/MES.Simulator.Api
   ```

2. **Run the API** (listens on TCP 5555 and HTTP):

   ```bash
   dotnet run --project src/MES.Simulator.Api
   ```

3. **Run the Blazor dashboard**:

   ```bash
   dotnet run --project src/MES.Simulator.Blazor
   ```

4. **Run the Machine Simulator**:

   ```bash
   dotnet run --project simulators/MES.Simulator.MachineSimulator
   ```

5. Open the Blazor app (e.g. https://localhost:7207), go to **Telemetry Dashboard**, and watch real-time data.

## Running Tests

```bash
dotnet test tests/MES.Simulator.Tests
```

## Docker

Run all services (API, Blazor, Machine Simulator, SQL Server) with Docker Compose:

```bash
docker compose up --build
```

Then open:
- **Blazor Dashboard**: http://localhost:5002
- **API**: http://localhost:5001

## Configuration

- **API** `appsettings.json`: `Tcp:Port`. Use **User Secrets** for `ConnectionStrings:DefaultConnection` (see above).
- **Blazor** `appsettings.json`: `ApiBaseUrl` (default `https://localhost:7001`)

## Data Flow

User Request → Controller → Interface/Repository → Database → DTO → ViewModel → View

- **DTOs** – data "as it is"
- **ViewModels** – data "as the user needs to see it"
