# PostgreSQL Data Access — .NET (C#)

A learning-focused project exploring PostgreSQL data access with ADO.NET, integration testing with xUnit v3, and cross-language symmetry with Java. Uses a multi-table relational schema as the sample domain to exercise real-world patterns: parameterized queries, explicit type mapping, resource lifecycle management, and assembly-wide test fixtures.

> **Symmetric counterpart**: An identical Java implementation exists with the same architecture, SQL queries (character-identical), and semantics — see [postgres-data-access-java](https://github.com/dasTanmoy0096/postgres-data-access-java).

## What This Project Covers

- **ADO.NET fundamentals** — `DbDataSource`, `DbConnection`, `DbCommand`, `DbDataReader`, parameterized queries with explicit `DbType` binding, async reading with `GetFieldValueAsync<T>`
- **Repository pattern** — 32 repository classes (Insert, FindById, FindAll, Update, Delete) with shared `MapRow` / `BindParameters` helpers
- **Integration testing with xUnit v3** — 225 tests running on Microsoft Testing Platform, assembly-wide `IAsyncLifetime` fixture for shared prerequisite data, parallel execution
- **Three-layer architecture** — Data (library) → Logic (library) → Terminal (executable), enforced via project references and `InternalsVisibleTo`
- **Cross-language symmetry** — every class, method, SQL query, and code flow has a 1:1 equivalent in the Java counterpart, demonstrating how the same design translates across C# and Java

## Technology Stack

| Component | Version | Role |
|-----------|---------|------|
| PostgreSQL | 18.x or above | Database engine |
| .NET SDK | 10.x or above | Runtime and build platform |
| C# | 14 | Application language |
| Npgsql | 10.0.x | PostgreSQL ADO.NET driver |
| xUnit v3 (MTP) | 3.x | Testing framework (Microsoft Testing Platform runner) |

## Project Setup

### Step 1 — Download Required Software

- [PostgreSQL](https://www.enterprisedb.com/download-postgresql-binaries) — 18.x or above
- [.NET SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) — 10.x or above

### Step 2 — Configure PATH Environment Variable

- **PostgreSQL**: Add its `bin` folder to your system's `PATH` environment variable.
- **.NET SDK**: Add its root folder to your system's `PATH` environment variable.

### Step 3 — Initialize a Database Cluster

Open a terminal in an empty folder of your choice and run:

```shell
initdb -D . -A scram-sha-256 -W
```

The username defaults to your operating system's current user name. You will be prompted to enter a password — remember both the username and password for later steps.

### Step 4 — Start the Database Server

From the same folder where you initialized the cluster, run:

```shell
postgres -D .
```

This starts the database server on `localhost` at port `5432`.

### Step 5 — Create a Database

```shell
createdb databaseName
```

Replace `databaseName` with your preferred name.

### Step 6 — Load the Schema

From the `SQL` folder within this repository, run:

```shell
psql -d databaseName -U userName -f ./schema.sql
```

Replace `databaseName` and `userName` with the values from the previous steps. Enter the password when prompted.

### Step 7 — Configure Connection Settings

Open `src/Data/StaticUtilities.cs` and replace the placeholder values in `InitializeDataSource()`:

- `"your_database"` → the database name from Step 5
- `"your_username"` → the username from Step 3
- `"your_password"` → the password from Step 3

### Step 8 — Verify the Setup

From the repository root, run the test suite:

```shell
dotnet test --verbosity normal
```

## Build & Run

From the repository root:

```shell
dotnet run --project src/Terminal --verbosity minimal
```

## Run Tests

From the repository root:

```shell
dotnet test --verbosity minimal
```

## Architecture

Three-layer architecture with strict unidirectional dependency flow:

```
Terminal (Console UI) → Logic (Business Rules) → Data (DB Access)
```

| Layer | Project | Type | Description |
|-------|---------|------|-------------|
| **Data** | `Data.csproj` | Library | Models (32 records), repositories, SQL queries, DataSource |
| **Logic** | `Logic.csproj` | Library | Business services, validations, workflows |
| **Terminal** | `Terminal.csproj` | Executable | Console-based user interface entry point |

Layer constraints:
- **Data** and **Logic** layers contain zero presentation dependencies (no `System.Console`, no HTTP types)
- Only **Terminal** depends on console I/O
- All database access goes through `DbDataSource` — no raw connection instantiation
- Visibility enforced via `InternalsVisibleTo` — only the corresponding test project can access internal members

## Sample Domain Schema

The project uses a 32-table relational schema as its sample domain, chosen to exercise a wide range of data access patterns: multi-level foreign key chains (5 levels deep), nullable columns, various SQL types (`VARCHAR`, `BIGINT`, `NUMERIC`, `BOOLEAN`, `DATE`, `TIMESTAMP`, `DOUBLE PRECISION`), and identity-generated primary keys.

| Group | Tables |
|-------|--------|
| Organization & Fleet | `organizations`, `fleets` |
| Vehicles | `vehicle_makes`, `vehicle_models`, `vehicles` |
| Drivers | `drivers`, `driver_vehicle_assignments` |
| Sensors & Telemetry | `sensor_types`, `vehicle_sensors`, `telemetry_readings`, `gps_telemetry`, `engine_telemetry`, `fuel_telemetry`, `battery_telemetry` |
| Trips & Events | `trips`, `trip_waypoints`, `geofences`, `geofence_events`, `diagnostic_trouble_codes` |
| Maintenance & Fuel | `maintenance_types`, `maintenance_records`, `fuel_transactions`, `charging_sessions` |
| Alerts & Safety | `alert_rules`, `alerts`, `driver_behavior_events`, `driver_safety_scores` |
| Statistics | `vehicle_daily_statistics`, `fleet_daily_statistics` |
| System & Audit | `system_users`, `user_sessions`, `audit_logs` |

All primary keys use `BIGINT GENERATED ALWAYS AS IDENTITY`. All SQL is ISO/IEC 9075:2023 compliant — no ORM, no vendor extensions.

## Project Structure

```
Postgres-Application.slnx                  Solution file (3 source + 3 test projects)
Directory.Build.props                      Shared build properties (TargetFramework, ArtifactsPath, etc.)
Directory.Build.rsp                        Parallel build configuration
Directory.Packages.props                   Central package version management
global.json                                Test runner configuration (Microsoft Testing Platform)
artifacts/                                 Centralized build output (bin/, obj/, package/)
src/
  Data/
    Models/                                32 model records (1:1 mapping with database tables)
    Services/                              DatabaseService, 32 repository classes (CRUD operations)
    StaticUtilities.cs                     DataSource singleton, SQL parameter binding helper
    Data.csproj
  Logic/
    Services/                              Business services (SystemService)
    Logic.csproj
  Terminal/
    Program.cs                             Console entry point (async Task Main)
    Terminal.csproj
test/
  Directory.Build.props                    Shared test properties (MTP runner, xUnit package)
  DataTests/
    Fixtures/                              TestDataFactory, TestDataFixture, TestDataFixtureRegistration
    Services/                              32 repository integration tests
    testconfig.json                        xUnit parallel execution configuration
    DataTests.csproj
  LogicTests/
    Services/                              SystemServiceTests
    testconfig.json
    LogicTests.csproj
  TerminalTests/
    testconfig.json
    TerminalTests.csproj
SQL/
  schema.sql                               Full 32-table database schema
```

## Build Configuration

- **Non-SDK-style `.csproj`**: Explicit `Sdk.props`/`Sdk.targets` imports with per-project `DirectoryBuildPropsPath`
- **Central Package Management**: `Directory.Packages.props` manages all NuGet package versions
- **Centralized Artifacts**: All build output consolidated under `artifacts/` via `ArtifactsPath`
- **Parallel Build**: `Directory.Build.rsp` enables multi-core compilation (`-maxCpuCount`)
- **Parallel Tests**: `testconfig.json` per test project — aggressive parallel algorithm, 1× thread factor

## License

This project is for educational and portfolio purposes.
