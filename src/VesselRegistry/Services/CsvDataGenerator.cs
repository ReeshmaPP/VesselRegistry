using System.Globalization;

namespace VesselRegistry.Services;

public class CsvDataGenerator
{
    public async Task GenerateAsync(string directory)
    {
        Directory.CreateDirectory(directory);

        await GenerateVesselsAsync(directory);
        await GenerateEquipmentAsync(directory);
        await GenerateMaintenanceJobsAsync(directory);
    }

    private async Task GenerateVesselsAsync(string directory)
    {
        var lines = new List<string>
        {
            "Id,Name,ImoNumber,VesselType,BuildDate,LastDryDockDate,CargoType,Capacity"
        };

        string[] vesselNames =
        {
            "Ocean Star",
            "Sea Explorer",
            "Wave Rider",
            "Pacific Pearl",
            "Atlantic Queen",
            "Blue Horizon",
            "Sea Falcon",
            "Ocean Spirit",
            "Marine Glory",
            "Eastern Wind",
            "Western Star",
            "Silver Wave",
            "Golden Ocean",
            "Sea Voyager",
            "Ocean Pioneer"
        };

        for (int i = 1; i <= 15; i++)
        {
            string vesselType = i % 2 == 0
                ? "Bulk"
                : "Tanker";

            string cargoType = vesselType == "Tanker"
                ? "Crude Oil"
                : "Coal";

            DateTime buildDate = new DateTime(2005 + i, 1, 15);

            DateTime lastDryDockDate =
                DateTime.Today.AddMonths(-(i * 3));

            string imoNumber = GenerateImoNumber(900000 + i);

            int capacity = 50000 + (i * 5000);

            lines.Add(
                $"{i},{vesselNames[i - 1]},{imoNumber}," +
                $"{vesselType},{buildDate:yyyy-MM-dd}," +
                $"{lastDryDockDate:yyyy-MM-dd}," +
                $"{cargoType},{capacity}");
        }

        await File.WriteAllLinesAsync(
            Path.Combine(directory, "vessels.csv"),
            lines);
    }

    private async Task GenerateEquipmentAsync(string directory)
    {
        var lines = new List<string>
        {
            "Id,Name,SerialNumber,InstallationDate,PurchaseCost,VesselId"
        };

        int equipmentId = 1;

        for (int vesselId = 1; vesselId <= 15; vesselId++)
        {
            for (int j = 1; j <= 2; j++)
            {
                string name = j == 1
                    ? "Main Engine"
                    : "Auxiliary Generator";

                string serialNumber = $"EQ-{equipmentId:D3}";

                DateTime installationDate =
                    DateTime.Today.AddYears(-3);

                decimal purchaseCost =
                    10000m + (equipmentId * 2500m);

                lines.Add(
                    $"{equipmentId},{name},{serialNumber}," +
                    $"{installationDate:yyyy-MM-dd}," +
                    $"{purchaseCost.ToString(CultureInfo.InvariantCulture)}," +
                    $"{vesselId}");

                equipmentId++;
            }
        }

        await File.WriteAllLinesAsync(
            Path.Combine(directory, "equipment.csv"),
            lines);
    }

    private async Task GenerateMaintenanceJobsAsync(string directory)
    {
        var lines = new List<string>
        {
            "Id,Description,ScheduledDate,CompletedDate,Cost,Status,VesselId,EquipmentId"
        };

        string[] descriptions =
        {
            "Engine Inspection",
            "Oil Replacement",
            "Generator Servicing",
            "Safety Inspection"
        };

        int jobId = 1;

        for (int vesselId = 1; vesselId <= 15; vesselId++)
        {
            for (int j = 1; j <= 4; j++)
            {
                DateTime scheduledDate = j switch
                {
                    1 => DateTime.Today.AddDays(-30),
                    2 => DateTime.Today.AddDays(-10),
                    3 => DateTime.Today.AddDays(15),
                    _ => DateTime.Today.AddDays(-60)
                };

                string status = j == 1 || j == 4
                    ? "Completed"
                    : "Pending";

                string completedDate = status == "Completed"
                    ? scheduledDate.AddDays(2).ToString("yyyy-MM-dd")
                    : string.Empty;

                decimal cost = 500m + (jobId * 125m);

                int equipmentId =
                    ((vesselId - 1) * 2) + (j <= 2 ? 1 : 2);

                lines.Add(
                    $"{jobId},{descriptions[j - 1]}," +
                    $"{scheduledDate:yyyy-MM-dd},{completedDate}," +
                    $"{cost.ToString(CultureInfo.InvariantCulture)}," +
                    $"{status},{vesselId},{equipmentId}");

                jobId++;
            }
        }

        await File.WriteAllLinesAsync(
            Path.Combine(directory, "maintenance_jobs.csv"),
            lines);
    }

    private static string GenerateImoNumber(int prefix)
    {
        string digits = prefix.ToString("D6");

        int sum = 0;

        for (int i = 0; i < 6; i++)
        {
            sum += (digits[i] - '0') * (7 - i);
        }

        return $"{digits}{sum % 10}";
    }
}