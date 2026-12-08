using System.Globalization;
using VesselRegistry.Interfaces;
using VesselRegistry.Models;
using VesselRegistry.Exceptions;

namespace VesselRegistry.Services;

public class CsvImportService
{
    private readonly IRepository<Vessel> _vesselRepository;

    private readonly IRepository<Equipment> _equipmentRepository;

    private readonly IRepository<MaintenanceJob> _maintenanceJobRepository;

    public CsvImportService(
        IRepository<Vessel> vesselRepository,
        IRepository<Equipment> equipmentRepository,
        IRepository<MaintenanceJob> maintenanceJobRepository)
    {
        _vesselRepository = vesselRepository;
        _equipmentRepository = equipmentRepository;
        _maintenanceJobRepository = maintenanceJobRepository;
    }

    // Validate positive integer IDs
    private static int ParseId(
        string value, string fieldName)
    {
        if (!int.TryParse(value, out int result) || result <= 0)
        {
            throw new CsvValidationException(
                $"Invalid {fieldName}: {value}");
        }

        return result;
    }

    private static int? ParseNullableId(
        string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return ParseId(value, fieldName);
    }

    // Validate required text fields
    private static string ParseRequired(
        string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new CsvValidationException(
                $"{fieldName} is required.");
        }

        return value.Trim();
    }

    // Validate date values
    private static DateTime ParseDate(
        string value, string fieldName)
    {
        if (!DateTime.TryParseExact(
            value,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime result))
        {
            throw new CsvValidationException(
                $"Invalid {fieldName}: {value}");
        }

        return result;
    }

    // Validate optional date values
    private static DateTime? ParseNullableDate(
        string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return ParseDate(value, fieldName);
    }

    // Validate non-negative decimal values
    private static decimal ParseDecimal(
        string value, string fieldName)
    {
        if (!decimal.TryParse(
            value,
            NumberStyles.AllowLeadingSign |
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out decimal result) || result < 0)
        {
            throw new CsvValidationException(
                $"Invalid {fieldName}: {value}");
        }

        return result;
    }

    // Validate IMO number checksum
    private static bool IsValidImoNumber(string imoNumber)
    {
        if (imoNumber.Length != 7 ||
            !imoNumber.All(c => c >= '0' && c <= '9'))
        {
            return false;
        }

        int sum = 0;

        for (int i = 0; i < 6; i++)
        {
            sum += (imoNumber[i] - '0') * (7 - i);
        }

        return sum % 10 == imoNumber[6] - '0';
    }


    private static async IAsyncEnumerable<string[]> ReadCsvAsync(
        string filePath)
    {
        using StreamReader reader = new StreamReader(filePath);

        // Skip the CSV header
        await reader.ReadLineAsync();

        string? line;

        while ((line = await reader.ReadLineAsync()) != null)
        {
            // Ignore empty lines
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            // Split the CSV record into columns
            yield return line.Split(',');
        }
    }


    public async Task<int> ImportVesselsAsync(string filePath)
    {
        int importedCount = 0;
        int rejectedCount = 0;

        await foreach (var columns in ReadCsvAsync(filePath))
        {
            try
            {
                // 1. Validate column count
                if (columns.Length != 8)
                {
                    throw new CsvValidationException(
                        "Invalid vessel column count.");
                }

                // 2. Validate and convert CSV values
                int id = ParseId(columns[0], "Vessel ID");

                string name = ParseRequired(
                    columns[1], "Vessel Name");

                string imoNumber = columns[2].Trim();

                if (!IsValidImoNumber(imoNumber))
                {
                    throw new CsvValidationException(
                        $"Invalid IMO number: {imoNumber}");
                }

                string vesselType = ParseRequired(
                    columns[3], "Vessel Type");

                DateTime buildDate = ParseDate(
                    columns[4], "Build Date");

                DateTime? lastDryDockDate = ParseNullableDate(
                    columns[5], "Last Dry Dock Date");

                string cargoType = ParseRequired(
                    columns[6], "Cargo Type");

                double capacity = (double)ParseDecimal(
                    columns[7], "Capacity");

                // 3. Validate business rules
                if (buildDate > DateTime.Today)
                {
                    throw new CsvValidationException(
                        "Build date cannot be in the future.");
                }

                if (lastDryDockDate.HasValue &&
                    (lastDryDockDate.Value < buildDate ||
                     lastDryDockDate.Value > DateTime.Today))
                {
                    throw new CsvValidationException(
                        "Invalid last dry dock date.");
                }

                if (capacity <= 0)
                {
                    throw new CsvValidationException(
                        "Vessel capacity must be greater than zero.");
                }

                // 4. Create the appropriate vessel type
                Vessel vessel = vesselType switch
                {
                    "Tanker" => new Tanker
                    {
                        CargoType = cargoType,
                        CargoCapacity = capacity
                    },

                    "Bulk" => new BulkVessel
                    {
                        CargoType = cargoType,
                        DeadweightTonnage = capacity
                    },

                    _ => throw new CsvValidationException(
                        $"Invalid vessel type: {vesselType}")
                };

                // 5. Assign common vessel properties
                vessel.Id = id;
                vessel.Name = name;
                vessel.ImoNumber = imoNumber;
                vessel.BuildDate = buildDate;
                vessel.LastDryDockDate = lastDryDockDate;

                // 6. Check duplicate IMO number
                var existingVessels =
                    await _vesselRepository.GetAllAsync();

                if (existingVessels.Any(
                    x => x.ImoNumber == imoNumber))
                {
                    throw new DuplicateEntityException(
                        $"Duplicate IMO number: {imoNumber}");
                }

                // 7. Add vessel to repository
                await _vesselRepository.AddAsync(vessel);

                importedCount++;
            }
            catch (Exception ex) when (
                ex is ArgumentException or EntityNotFoundException)
            {
                rejectedCount++;

                Console.WriteLine(
                    $"Vessel import error: {ex.Message}");
            }
        }

        Console.WriteLine($"Vessels imported: {importedCount}");
        Console.WriteLine($"Vessels rejected: {rejectedCount}");

        return importedCount;
    }


    public async Task<int> ImportEquipmentAsync(string filePath)
    {
        int importedCount = 0;
        int rejectedCount = 0;

        await foreach (var columns in ReadCsvAsync(filePath))
        {
            try
            {
                // Validate column count
                if (columns.Length != 6)
                {
                    throw new CsvValidationException(
                        "Invalid equipment column count.");
                }

                // Validate CSV values
                int id = ParseId(columns[0], "Equipment ID");

                string name = ParseRequired(
                    columns[1], "Equipment Name");

                string serialNumber = ParseRequired(
                    columns[2], "Serial Number");

                DateTime installationDate = ParseDate(
                    columns[3], "Installation Date");

                decimal purchaseCost = ParseDecimal(
                    columns[4], "Purchase Cost");

                int vesselId = ParseId(
                    columns[5], "Vessel ID");

                // Validate vessel relationship
                Vessel? vessel =
                    await _vesselRepository.GetByIdAsync(vesselId);

                if (vessel == null)
                {
                    throw new EntityNotFoundException(
                        $"Vessel with ID {vesselId} does not exist.");
                }

                // Validate installation date
                if (installationDate < vessel.BuildDate ||
                    installationDate > DateTime.Today)
                {
                    throw new CsvValidationException(
                        "Invalid equipment installation date.");
                }

                // Check duplicate serial number
                var existingEquipment =
                    await _equipmentRepository.GetAllAsync();

                if (existingEquipment.Any(
                    x => x.SerialNumber.Equals(
                        serialNumber,
                        StringComparison.OrdinalIgnoreCase)))
                {
                    throw new DuplicateEntityException(
                        $"Duplicate serial number: {serialNumber}");
                }

                // Create equipment object
                Equipment equipment = new Equipment
                {
                    Id = id,
                    Name = name,
                    SerialNumber = serialNumber,
                    InstallationDate = installationDate,
                    PurchaseCost = purchaseCost,
                    VesselId = vesselId
                };

                // Add to repository
                await _equipmentRepository.AddAsync(equipment);

                // Establish vessel relationship
                vessel.Equipments.Add(equipment);

                importedCount++;
            }
            catch (Exception ex) when (
                ex is ArgumentException or EntityNotFoundException)
            {
                rejectedCount++;

                Console.WriteLine(
                    $"Equipment import error: {ex.Message}");
            }
        }

        Console.WriteLine($"Equipment imported: {importedCount}");
        Console.WriteLine($"Equipment rejected: {rejectedCount}");

        return importedCount;
    }


    public async Task<int> ImportMaintenanceJobsAsync(
        string filePath)
    {
        int importedCount = 0;
        int rejectedCount = 0;

        await foreach (var columns in ReadCsvAsync(filePath))
        {
            try
            {
                // Validate column count
                if (columns.Length != 8)
                {
                    throw new CsvValidationException(
                        "Invalid maintenance job column count.");
                }

                // Validate CSV values
                int id = ParseId(
                    columns[0], "Maintenance Job ID");

                string description = ParseRequired(
                    columns[1], "Description");

                DateTime scheduledDate = ParseDate(
                    columns[2], "Scheduled Date");

                DateTime? completedDate = ParseNullableDate(
                    columns[3], "Completed Date");

                decimal cost = ParseDecimal(
                    columns[4], "Maintenance Cost");

                string status = ParseRequired(
                    columns[5], "Status");

                int vesselId = ParseId(
                    columns[6], "Vessel ID");

                int? equipmentId = ParseNullableId(
                    columns[7], "Equipment ID");

                // Validate maintenance status
                if (status != "Pending" &&
                    status != "Completed" &&
                    status != "InProgress")
                {
                    throw new CsvValidationException(
                        $"Invalid maintenance status: {status}");
                }

                // Validate completion date
                if (status == "Completed" &&
                    !completedDate.HasValue)
                {
                    throw new CsvValidationException(
                        "Completed jobs require a completion date.");
                }

                if (status != "Completed" &&
                    completedDate.HasValue)
                {
                    throw new CsvValidationException(
                        "Incomplete jobs cannot have a completion date.");
                }

                if (completedDate.HasValue &&
                    completedDate.Value > DateTime.Today)
                {
                    throw new CsvValidationException(
                        "Completion date cannot be in the future.");
                }

                // Validate vessel relationship
                Vessel? vessel =
                    await _vesselRepository.GetByIdAsync(vesselId);

                if (vessel == null)
                {
                    throw new EntityNotFoundException(
                        $"Vessel with ID {vesselId} does not exist.");
                }

                // Validate optional equipment relationship
                if (equipmentId.HasValue)
                {
                    Equipment? equipment =
                        await _equipmentRepository.GetByIdAsync(
                            equipmentId.Value);

                    if (equipment == null)
                    {
                        throw new EntityNotFoundException(
                            $"Equipment ID {equipmentId} does not exist.");
                    }

                    if (equipment.VesselId != vesselId)
                    {
                        throw new CsvValidationException(
                            "Equipment does not belong to the specified vessel.");
                    }
                }

                // Create maintenance job
                MaintenanceJob maintenanceJob = new MaintenanceJob
                {
                    Id = id,
                    Description = description,
                    ScheduledDate = scheduledDate,
                    CompletedDate = completedDate,
                    Cost = cost,
                    Status = status,
                    VesselId = vesselId,
                    EquipmentId = equipmentId
                };

                // Add to repository
                await _maintenanceJobRepository.AddAsync(
                    maintenanceJob);

                // Establish vessel relationship
                vessel.MaintenanceJobs.Add(maintenanceJob);

                importedCount++;
            }
            catch (Exception ex) when (
                ex is ArgumentException or EntityNotFoundException)
            {
                rejectedCount++;

                Console.WriteLine(
                    $"Maintenance job import error: {ex.Message}");
            }
        }

        Console.WriteLine(
            $"Maintenance jobs imported: {importedCount}");

        Console.WriteLine(
            $"Maintenance jobs rejected: {rejectedCount}");

        return importedCount;
    }
}
