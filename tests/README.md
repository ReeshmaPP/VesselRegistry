# Testing

Lab 01 currently uses lightweight console-based verification tests located in `src/VesselRegistry/Tests`.

## Test coverage

- CSV import validation and entity relationships
- LINQ report verification
- Dry-dock boundary value tests
- Custom exception handling
- JSON serialization and deserialization
- CSV formatting and escaping
- Empty report handling

## Running tests

From the repository root, execute:

```powershell
dotnet run --project .\src\VesselRegistry\VesselRegistry.csproj
```

Review the console output for PASSED or FAILED results.

A dedicated automated test project using xUnit is planned as a future improvement.