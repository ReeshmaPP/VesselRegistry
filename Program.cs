
using VesselRegistry.Interfaces;
using VesselRegistry.Repositories;
using VesselRegistry.Models;
using VesselRegistry.Services;

Tanker tanker = new Tanker
{
    Id = 1,
    Name = "Ocean Star",
    ImoNumber = "9876543",
    BuildDate = new DateTime(2015, 5, 10),
    CargoType = "Crude Oil",
    CargoCapacity = 150000
};

Vessel vesselOne = new Vessel
{
    Id = 2,
    Name = "Sea Explorer",
    ImoNumber = "1234567",
    BuildDate = new DateTime(2010, 3, 15)
};

Vessel vesselTwo = new Vessel
{
    Id = 3,
    Name = "Wave Rider",
    ImoNumber = "7654321",
    BuildDate = new DateTime(2018, 8, 20)
};

Equipment equipment = new Equipment
{
    Id = 1,
    Name = "Main Engine",
    SerialNumber = "ME-001",
    InstallationDate = new DateTime(2020, 1, 5),
    PurchaseCost = 50000,
    VesselId = tanker.Id
};

MaintenanceJob maintenanceJob = new MaintenanceJob
{
    Id = 1,
    Description = "Engine Overhaul",
    Cost = 10000,
    ScheduledDate = new DateTime(2023, 6, 15),
    CompletedDate = null,
    Status = "Pending",
    VesselId = tanker.Id
};

Console.WriteLine("Vessel Details");
Console.WriteLine("----------------");
Console.WriteLine($"Name: {tanker.Name}");
Console.WriteLine($"IMO: {tanker.ImoNumber}");
Console.WriteLine($"Cargo Type: {tanker.CargoType}");
Console.WriteLine($"Cargo Capacity: {tanker.CargoCapacity}");

Console.WriteLine();
Console.WriteLine("Vessel One Details");
Console.WriteLine("-------------------");
Console.WriteLine($"Name: {vesselOne.Name}");
Console.WriteLine($"IMO: {vesselOne.ImoNumber}");
Console.WriteLine($"Build Date: {vesselOne.BuildDate.ToShortDateString()}");

Console.WriteLine();
Console.WriteLine("Vessel Two Details");
Console.WriteLine("-------------------");
Console.WriteLine($"Name: {vesselTwo.Name}");
Console.WriteLine($"IMO: {vesselTwo.ImoNumber}");
Console.WriteLine($"Build Date: {vesselTwo.BuildDate.ToShortDateString()}");

Console.WriteLine("\nEquipment Details");
Console.WriteLine("-----------------");
Console.WriteLine($"Name: {equipment.Name}");
Console.WriteLine($"Serial Number: {equipment.SerialNumber}");
Console.WriteLine($"Installation Date: {equipment.InstallationDate.ToShortDateString()}");
Console.WriteLine($"Purchase Cost: {equipment.PurchaseCost:C}");
Console.WriteLine($"Vessel ID: {equipment.VesselId}");

try
{
    equipment.PurchaseCost = -5000;
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation Error: {ex.Message}");
}

Console.WriteLine($"Current Cost: {equipment.PurchaseCost}");

Console.WriteLine("\nMaintenance Job Details");
Console.WriteLine("-----------------------");

Console.WriteLine($"Description: {maintenanceJob.Description}");
Console.WriteLine($"Scheduled Date: {maintenanceJob.ScheduledDate.ToShortDateString()}");
Console.WriteLine($"Completed Date: {maintenanceJob.CompletedDate?.ToShortDateString() ?? "Not Completed"}");
Console.WriteLine($"Status: {maintenanceJob.Status}");
Console.WriteLine($"Vessel ID: {maintenanceJob.VesselId}");
Console.WriteLine($"Equipment ID: {maintenanceJob.EquipmentId}");

try
{
    maintenanceJob.Cost = -2000;
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation Error: {ex.Message}");
}
Console.WriteLine($"Current Cost: {maintenanceJob.Cost}");

Console.WriteLine("\nAsync Repository");
Console.WriteLine("----------------");


IRepository<Vessel> vesselRepository =
    new Repository<Vessel>();

// Add vessels
await vesselRepository.AddAsync(new Tanker
{
    Id = 101,
    Name = "Ocean Star",
    ImoNumber = "9876543",
    CargoType = "Crude Oil",
    CargoCapacity = 150000
});

await vesselRepository.AddAsync(new BulkVessel
{
    Id = 102,
    Name = "Sea Explorer",
    ImoNumber = "1234567",
    CargoType = "Coal",
    DeadweightTonnage = 80000
});

// Get all vessels
IEnumerable<Vessel> vessels =
    await vesselRepository.GetAllAsync();

foreach (var item in vessels)
{
    Console.WriteLine($"{item.Id} - {item.Name}");
}

// Get vessel by ID
Vessel? selectedVessel =
    await vesselRepository.GetByIdAsync(101);

Console.WriteLine(
    $"Selected Vessel: {selectedVessel?.Name}");

// Update vessel
if (selectedVessel != null)
{
    selectedVessel.Name = "Ocean Star Updated";

    await vesselRepository.UpdateAsync(selectedVessel);

    Console.WriteLine($"Updated: {selectedVessel.Name}");
}

// Delete vessel
await vesselRepository.DeleteAsync(102);

Console.WriteLine("Vessel 102 deleted successfully.");

// Get total count
var remainingVessels =
    await vesselRepository.GetAllAsync();

Console.WriteLine(
    $"Total Vessels: {remainingVessels.Count()}");

Console.WriteLine("\nCSV Data Generation");
Console.WriteLine("-------------------");

CsvDataGenerator generator = new CsvDataGenerator();

string dataDirectory = Path.Combine(
    Directory.GetCurrentDirectory(),
    "Data");

await generator.GenerateAsync(dataDirectory);

Console.WriteLine("CSV files generated successfully.");
Console.WriteLine($"Location: {dataDirectory}");
