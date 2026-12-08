
using VesselRegistry.Interfaces;
using VesselRegistry.Repositories;
using VesselRegistry.Models;
using VesselRegistry.Services;
using VesselRegistry.Tests;

Console.WriteLine("================================");
Console.WriteLine("   Vessel & Asset Registry");
Console.WriteLine("================================");

// Data directory
string dataDirectory = Path.Combine(
    Directory.GetCurrentDirectory(), "Data");

Directory.CreateDirectory(dataDirectory);

// Initialize repositories
IRepository<Vessel> vesselRepository =
    new Repository<Vessel>();

IRepository<Equipment> equipmentRepository =
    new Repository<Equipment>();

IRepository<MaintenanceJob> maintenanceJobRepository =
    new Repository<MaintenanceJob>();

// Initialize CSV import service
CsvImportService importService = new CsvImportService(
    vesselRepository,
    equipmentRepository,
    maintenanceJobRepository);

// Import vessels
Console.WriteLine("\nImporting Vessels...");
Console.WriteLine("--------------------");

await importService.ImportVesselsAsync(
    Path.Combine(dataDirectory, "vessels.csv"));

// Import equipment
Console.WriteLine("\nImporting Equipment...");
Console.WriteLine("----------------------");

await importService.ImportEquipmentAsync(
    Path.Combine(dataDirectory, "equipment.csv"));

// Import maintenance jobs
Console.WriteLine("\nImporting Maintenance Jobs...");
Console.WriteLine("-----------------------------");

await importService.ImportMaintenanceJobsAsync(
    Path.Combine(dataDirectory, "maintenance_jobs.csv"));

// Retrieve imported records
var vessels = await vesselRepository.GetAllAsync();

var equipment = await equipmentRepository.GetAllAsync();

var maintenanceJobs =
    await maintenanceJobRepository.GetAllAsync();

// Display import summary
Console.WriteLine("\nFleet Import Summary");
Console.WriteLine("--------------------");

Console.WriteLine($"Total Vessels: {vessels.Count()}");
Console.WriteLine($"Total Equipment: {equipment.Count()}");
Console.WriteLine($"Total Maintenance Jobs: {maintenanceJobs.Count()}");

// Display vessel relationships
Console.WriteLine("\nVessel Details");
Console.WriteLine("--------------");

foreach (var vessel in vessels)
{
    Console.WriteLine(
        $"{vessel.Id} - {vessel.Name} | " +
        $"Type: {vessel.GetType().Name} | " +
        $"Equipment: {vessel.Equipments.Count} | " +
        $"Jobs: {vessel.MaintenanceJobs.Count}");
}


// Initialize report service
ReportService reportService = new ReportService(
    vesselRepository,
    equipmentRepository,
    maintenanceJobRepository);

// Report 1 - Overdue maintenance jobs
var overdueJobs =
    await reportService.GetOverdueJobsAsync();

Console.WriteLine("\nReport 1 - Overdue Maintenance Jobs");
Console.WriteLine("-----------------------------------");

foreach (var group in overdueJobs.GroupBy(
    job => new { job.VesselId, job.VesselName }))
{
    Console.WriteLine(
        $"\nVessel: {group.Key.VesselName}");

    Console.WriteLine(
        $"Overdue Jobs: {group.Count()}");

    foreach (var job in group)
    {
        Console.WriteLine(
            $"  Job ID: {job.JobId} | " +
            $"{job.JobDescription} | " +
            $"Scheduled: {job.ScheduledDate:dd-MM-yyyy} | " +
            $"Status: {job.Status} | " +
            $"Overdue: {job.OverdueDays} days");
    }
}

Console.WriteLine(
    $"\nTotal Overdue Jobs: {overdueJobs.Count}");


// Report 2 - Maintenance cost by vessel and month

var maintenanceCostReports =
    await reportService.GetMaintenanceCostByMonthAsync();

Console.WriteLine(
    "\nReport 2 - Maintenance Cost by Vessel and Month");

Console.WriteLine(
    "-----------------------------------------------");

foreach (var group in maintenanceCostReports.GroupBy(
    report => new
    {
        report.VesselId,
        report.VesselName
    }))
{
    Console.WriteLine(
        $"\nVessel: {group.Key.VesselName}");

    foreach (var report in group)
    {
        DateTime reportMonth = new DateTime(
            report.Year,
            report.Month,
            1);

        Console.WriteLine(
            $"  Month: {reportMonth:MMM yyyy} | " +
            $"Jobs: {report.JobCount} | " +
            $"Total Cost: {report.TotalCost:N2}");
    }

    Console.WriteLine(
        $"Vessel Total Cost: " +
        $"{group.Sum(x => x.TotalCost):N2}");
}

Console.WriteLine(
    $"\nFleet Total Maintenance Cost: " +
    $"{maintenanceCostReports.Sum(x => x.TotalCost):N2}");


// Verify maintenance cost report accuracy

int totalReportedJobs =
    maintenanceCostReports.Sum(x => x.JobCount);

decimal totalReportedCost =
    maintenanceCostReports.Sum(x => x.TotalCost);

decimal actualMaintenanceCost =
    maintenanceJobs.Sum(x => x.Cost);

Console.WriteLine("\nReport 2 Verification");
Console.WriteLine("---------------------");

Console.WriteLine(
    $"Actual Job Count: {maintenanceJobs.Count()}");

Console.WriteLine(
    $"Reported Job Count: {totalReportedJobs}");

Console.WriteLine(
    $"Actual Maintenance Cost: {actualMaintenanceCost:N2}");

Console.WriteLine(
    $"Reported Maintenance Cost: {totalReportedCost:N2}");

bool isJobCountValid =
    totalReportedJobs == maintenanceJobs.Count();

bool isCostValid =
    totalReportedCost == actualMaintenanceCost;

if (isJobCountValid && isCostValid)
{
    Console.WriteLine("Report verification: PASSED");
}
else
{
    Console.WriteLine("Report verification: FAILED");
}

// Report 3 - Top 5 costliest equipment

var costliestEquipmentReports =
    await reportService.GetTopCostliestEquipmentAsync();

Console.WriteLine(
    "\nReport 3 - Top 5 Costliest Equipment");

Console.WriteLine(
    "------------------------------------");

foreach (var report in costliestEquipmentReports)
{
    Console.WriteLine($"\nRank: {report.Rank}");

    Console.WriteLine(
        $"Equipment ID: {report.EquipmentId}");

    Console.WriteLine(
        $"Equipment Name: {report.EquipmentName}");

    Console.WriteLine(
        $"Serial Number: {report.SerialNumber}");

    Console.WriteLine(
        $"Vessel: {report.VesselName}");

    Console.WriteLine(
        $"Installation Date: " +
        $"{report.InstallationDate:dd-MM-yyyy}");

    Console.WriteLine(
        $"Purchase Cost: {report.PurchaseCost:N2}");

    Console.WriteLine("-----------------------------");
}

Console.WriteLine(
    $"Total Equipment Reported: " +
    $"{costliestEquipmentReports.Count}");

Console.WriteLine(
    $"Combined Purchase Cost: " +
    $"{costliestEquipmentReports.Sum(x => x.PurchaseCost):N2}");


// Verify Report 3 accuracy

Console.WriteLine("\nReport 3 Verification");
Console.WriteLine("---------------------");

// Test 1 - Report count
int expectedCount = Math.Min(5, equipment.Count());

bool isCountValid =
    costliestEquipmentReports.Count == expectedCount;

// Test 2 - Descending purchase cost
bool isSortingValid = costliestEquipmentReports
    .SequenceEqual(
        costliestEquipmentReports
            .OrderByDescending(x => x.PurchaseCost)
            .ThenBy(x => x.EquipmentId));

// Test 3 - Sequential ranking
bool isRankingValid = costliestEquipmentReports
    .Select(x => x.Rank)
    .SequenceEqual(
        Enumerable.Range(
            1, costliestEquipmentReports.Count));

// Test 4 - Correct equipment selection
var expectedEquipmentIds = equipment
    .OrderByDescending(x => x.PurchaseCost)
    .ThenBy(x => x.Id)
    .Take(5)
    .Select(x => x.Id);

var reportedEquipmentIds = costliestEquipmentReports
    .Select(x => x.EquipmentId);

bool isSelectionValid =
    expectedEquipmentIds.SequenceEqual(
        reportedEquipmentIds);

// Test 5 - Correct vessel relationships
bool isRelationshipValid =
    costliestEquipmentReports.All(report =>
        equipment.Any(e =>
            e.Id == report.EquipmentId &&
            e.VesselId == report.VesselId) &&
        vessels.Any(v =>
            v.Id == report.VesselId &&
            v.Name == report.VesselName));

// Test 6 - Highest equipment purchase cost
decimal highestPurchaseCost = equipment
    .Select(x => x.PurchaseCost)
    .DefaultIfEmpty(0m)
    .Max();

decimal reportedHighestCost =
    costliestEquipmentReports
        .FirstOrDefault()?.PurchaseCost ?? 0m;

bool isHighestCostValid =
    highestPurchaseCost == reportedHighestCost;

// Display verification results
Console.WriteLine(
    $"Count Validation: " +
    $"{(isCountValid ? "PASSED" : "FAILED")}");

Console.WriteLine(
    $"Sorting Validation: " +
    $"{(isSortingValid ? "PASSED" : "FAILED")}");

Console.WriteLine(
    $"Ranking Validation: " +
    $"{(isRankingValid ? "PASSED" : "FAILED")}");

Console.WriteLine(
    $"Equipment Selection: " +
    $"{(isSelectionValid ? "PASSED" : "FAILED")}");

Console.WriteLine(
    $"Vessel Relationship: " +
    $"{(isRelationshipValid ? "PASSED" : "FAILED")}");

Console.WriteLine(
    $"Highest Cost Validation: " +
    $"{(isHighestCostValid ? "PASSED" : "FAILED")}");

bool isReportValid =
    isCountValid &&
    isSortingValid &&
    isRankingValid &&
    isSelectionValid &&
    isRelationshipValid &&
    isHighestCostValid;

Console.WriteLine(
    $"Report verification: " +
    $"{(isReportValid ? "PASSED" : "FAILED")}");


// Report 4 - Vessels due for dry-dock

DateTime dryDockReferenceDate = DateTime.Today;

var dryDockReports =
    await reportService.GetDryDockDueVesselsAsync(
        dryDockReferenceDate);

Console.WriteLine(
    "\nReport 4 - Vessels Due for Dry-Dock");

Console.WriteLine(
    "-----------------------------------");

Console.WriteLine(
    $"Reference Date: {dryDockReferenceDate:dd-MM-yyyy}");

Console.WriteLine(
    "Dry-Dock Threshold: 30 months");

if (dryDockReports.Count == 0)
{
    Console.WriteLine(
        "No overdue vessels with known dry-dock dates.");
}

foreach (var report in dryDockReports)
{
    Console.WriteLine(
        $"\nVessel ID: {report.VesselId}");

    Console.WriteLine(
        $"Vessel Name: {report.VesselName}");

    Console.WriteLine(
        $"IMO Number: {report.ImoNumber}");

    Console.WriteLine(
        $"Vessel Type: {report.VesselType}");

    Console.WriteLine(
        $"Last Dry-Dock: " +
        $"{report.LastDryDockDate:dd-MM-yyyy}");

    Console.WriteLine(
        $"Dry-Dock Due Date: " +
        $"{report.DryDockDueDate:dd-MM-yyyy}");

    Console.WriteLine(
        $"Overdue Days: {report.OverdueDays}");

    Console.WriteLine("-----------------------------");
}

Console.WriteLine(
    $"\nTotal Overdue Vessels: {dryDockReports.Count}");

Console.WriteLine(
    $"Total Fleet Vessels: {vessels.Count()}");

// Identify vessels requiring dry-dock data review

var vesselsWithUnknownDryDock = vessels
    .Where(vessel =>
        vessel.LastDryDockDate is null)
    .OrderBy(vessel => vessel.Name)
    .ToList();

Console.WriteLine(
    "\nVessels With Unknown Dry-Dock Dates");

Console.WriteLine(
    "-----------------------------------");

foreach (var vessel in vesselsWithUnknownDryDock)
{
    Console.WriteLine(
        $"Vessel ID: {vessel.Id} | " +
        $"Name: {vessel.Name} | " +
        $"IMO: {vessel.ImoNumber}");
}

Console.WriteLine(
    $"Total Vessels Requiring Review: " +
    $"{vesselsWithUnknownDryDock.Count}");

//report 4 verification

// Report 4 verification

Console.WriteLine("\nReport 4 Verification");
Console.WriteLine("---------------------");

// Test 1 - Due date calculation
bool isDryDockDateValid = dryDockReports.All(
    report =>
        report.DryDockDueDate ==
        report.LastDryDockDate.AddMonths(30));

// Test 2 - Overdue condition
bool isDryDockOverdueValid = dryDockReports.All(
    report =>
        report.DryDockDueDate < dryDockReferenceDate);

// Test 3 - Overdue day calculation
bool isOverdueDaysValid = dryDockReports.All(
    report =>
        report.OverdueDays > 0 &&
        report.OverdueDays ==
        (dryDockReferenceDate -
            report.DryDockDueDate).Days);

// Test 4 - Sorting
bool isDryDockSortingValid = dryDockReports
    .SequenceEqual(
        dryDockReports
            .OrderByDescending(x => x.OverdueDays)
            .ThenBy(x => x.VesselId));

// Test 5 - Correct vessel selection
var expectedDryDockVesselIds = vessels
    .Where(vessel =>
        vessel.LastDryDockDate is DateTime lastDate &&
        lastDate.Date <= dryDockReferenceDate &&
        lastDate.Date.AddMonths(30) <
            dryDockReferenceDate)
    .Select(vessel => vessel.Id)
    .OrderBy(id => id);

var reportedDryDockVesselIds = dryDockReports
    .Select(report => report.VesselId)
    .OrderBy(id => id);

bool isDryDockSelectionValid =
    expectedDryDockVesselIds.SequenceEqual(
        reportedDryDockVesselIds);

// Test 6 - Vessel details
bool isDryDockVesselValid = dryDockReports.All(
    report => vessels.Any(vessel =>
        vessel.Id == report.VesselId &&
        vessel.Name == report.VesselName &&
        vessel.ImoNumber == report.ImoNumber &&
        vessel.LastDryDockDate?.Date ==
            report.LastDryDockDate));

// Test 7 - Null date handling
bool isNullDateHandlingValid =
    !dryDockReports.Any(report =>
        vesselsWithUnknownDryDock.Any(vessel =>
            vessel.Id == report.VesselId));

// Display verification results
Console.WriteLine(
    $"Due Date Calculation: " +
    $"{(isDryDockDateValid ? "PASSED" : "FAILED")}");

Console.WriteLine(
    $"Overdue Condition: " +
    $"{(isDryDockOverdueValid ? "PASSED" : "FAILED")}");

Console.WriteLine(
    $"Overdue Days Calculation: " +
    $"{(isOverdueDaysValid ? "PASSED" : "FAILED")}");

Console.WriteLine(
    $"Sorting Validation: " +
    $"{(isDryDockSortingValid ? "PASSED" : "FAILED")}");

Console.WriteLine(
    $"Vessel Selection: " +
    $"{(isDryDockSelectionValid ? "PASSED" : "FAILED")}");

Console.WriteLine(
    $"Vessel Details: " +
    $"{(isDryDockVesselValid ? "PASSED" : "FAILED")}");

Console.WriteLine(
    $"Null Date Handling: " +
    $"{(isNullDateHandlingValid ? "PASSED" : "FAILED")}");

bool isDryDockReportValid =
    isDryDockDateValid &&
    isDryDockOverdueValid &&
    isOverdueDaysValid &&
    isDryDockSortingValid &&
    isDryDockSelectionValid &&
    isDryDockVesselValid &&
    isNullDateHandlingValid;

Console.WriteLine(
    $"Report verification: " +
    $"{(isDryDockReportValid ? "PASSED" : "FAILED")}");

// Step 10 - Export all reports

Console.WriteLine("\nExporting Reports");
Console.WriteLine("-----------------");

string exportDirectory = Path.Combine(
    Directory.GetCurrentDirectory(),
    "Exports");

Directory.CreateDirectory(exportDirectory);

ReportExportService exportService =
    new ReportExportService();

// Report 1 - Overdue maintenance jobs

await exportService.ExportJsonAsync(
    overdueJobs,
    Path.Combine(
        exportDirectory,
        "overdue_jobs.json"));

await exportService.ExportCsvAsync(
    overdueJobs,
    Path.Combine(
        exportDirectory,
        "overdue_jobs.csv"));

// Report 2 - Maintenance cost

await exportService.ExportJsonAsync(
    maintenanceCostReports,
    Path.Combine(
        exportDirectory,
        "maintenance_cost.json"));

await exportService.ExportCsvAsync(
    maintenanceCostReports,
    Path.Combine(
        exportDirectory,
        "maintenance_cost.csv"));

// Report 3 - Costliest equipment

await exportService.ExportJsonAsync(
    costliestEquipmentReports,
    Path.Combine(
        exportDirectory,
        "costliest_equipment.json"));

await exportService.ExportCsvAsync(
    costliestEquipmentReports,
    Path.Combine(
        exportDirectory,
        "costliest_equipment.csv"));

// Report 4 - Dry-dock report

await exportService.ExportJsonAsync(
    dryDockReports,
    Path.Combine(
        exportDirectory,
        "dry_dock_report.json"));

await exportService.ExportCsvAsync(
    dryDockReports,
    Path.Combine(
        exportDirectory,
        "dry_dock_report.csv"));

Console.WriteLine(
    "\nAll reports exported successfully.");

Console.WriteLine(
    $"Export directory: {exportDirectory}");



await DryDockReportTests.RunAsync();
await CustomExceptionTests.RunAsync();
await ReportExportTests.RunAsync();






