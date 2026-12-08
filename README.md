# Vessel & Asset Registry — Lab 01

C# console application for the .NET training programme. Author: Reeshma P Prakasan.

## Prerequisites and execution

- .NET 10 SDK (development SDK: 10.0.404)
- Git
- No database or external services required.

```powershell
dotnet --version
dotnet build .\src\VesselRegistry\VesselRegistry.csproj
dotnet run --project .\src\VesselRegistry\VesselRegistry.csproj
```

Run from the repository root: the application reads `Data/` and writes `Exports/` relative to the working directory. Synthetic input contains 15 vessels, 30 equipment records and 60 maintenance jobs. The application imports vessels, equipment and jobs in that order, prints reports and executes lightweight verification checks. Generated exports are ignored by Git.

## Features

- Vessel inheritance (Tanker and BulkVessel), equipment and maintenance jobs.
- Generic in-memory repository, constructor injection, encapsulation and separation of responsibilities.
- Asynchronous CSV import with positive IDs, IMO checksum, required fields, dates, costs, duplicate and relationship validation. Invalid records are rejected individually.
- Custom validation, duplicate and missing-entity exceptions.
- LINQ reports and generic asynchronous JSON/CSV export.
- Records, pattern matching and asynchronous streams.

## Reports

| Report | Rule | Output basename |
|---|---|---|
| Overdue jobs | Scheduled before today and not completed | overdue_jobs |
| Monthly maintenance cost | All jobs grouped by vessel and scheduled year/month; not actual expenditure | maintenance_cost |
| Costliest equipment | Top five by purchase cost, ties by ID | costliest_equipment |
| Dry-dock | Last dry-dock + 30 calendar months strictly before reference date | dry_dock_report |

Each basename has `.json` and `.csv` files. Missing dry-dock dates are flagged for review, not assumed overdue. The 30-month rule is a lab assumption. Costs have no specified currency.

## Architecture

See [class diagram](docs/architecture.md) and [PoC pack](docs/poc-pack/solution-brief.md).

## Testing

```powershell
.\scripts\verify.ps1
```

The console includes report verification, dry-dock boundary checks, custom exception checks and export checks. These are lightweight console tests, not xUnit tests. Inspect output for FAILED and confirm all eight exports exist. The import parser supports simple comma-separated input, not general quoted CSV fields; exported CSV escapes commas, quotes and line breaks.

## Why this matters to a ship manager

- Identifies overdue maintenance and dry-dock priorities to support safe fleet operations.
- Summarizes scheduled maintenance costs and high-value equipment for planning.
- Provides portable reports for review and decision-making without requiring a database.

## Data and limitations

All input data is synthetic. Storage is in memory and resets on each run. No production credentials or real vessel records are required.
