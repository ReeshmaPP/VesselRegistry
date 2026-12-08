$ErrorActionPreference = 'Stop'
Push-Location (Join-Path $PSScriptRoot '..')
try {
    dotnet build .\src\VesselRegistry\VesselRegistry.csproj
    if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
    $output = dotnet run --project .\src\VesselRegistry\VesselRegistry.csproj
    $exit = $LASTEXITCODE
    $output | Write-Host
    if ($exit -ne 0 -or ($output -match '\bFAILED\b')) { throw 'Execution or verification failed' }
    foreach ($name in @('overdue_jobs','maintenance_cost','costliest_equipment','dry_dock_report')) {
        foreach ($ext in @('json','csv')) {
            if (-not (Test-Path "Exports/$name.$ext" -PathType Leaf)) { throw "Missing export: $name.$ext" }
        }
    }
    Write-Host 'Verification completed.'
} finally { Pop-Location }
