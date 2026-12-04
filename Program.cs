
using VesselRegistry.Interfaces;
using VesselRegistry.Repositories;
using VesselRegistry.Models;
using VesselRegistry.Services;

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
