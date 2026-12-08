
using VesselRegistry.Interfaces;
using VesselRegistry.Models;
using VesselRegistry.Repositories;
using VesselRegistry.Services;

namespace VesselRegistry.Tests;

public static class DryDockReportTests
{
    public static async Task RunAsync()
    {
        IRepository<Vessel> vesselRepository =
            new Repository<Vessel>();

        IRepository<Equipment> equipmentRepository =
            new Repository<Equipment>();

        IRepository<MaintenanceJob>
            maintenanceJobRepository =
                new Repository<MaintenanceJob>();

        DateTime referenceDate =
            new DateTime(2026, 12, 7);

        var testVessels = new List<Vessel>
        {
            new Tanker
            {
                Id = 1,
                Name = "Overdue Vessel",
                LastDryDockDate =
                    new DateTime(2024, 6, 6)
            },

            new BulkVessel
            {
                Id = 2,
                Name = "Due Today Vessel",
                LastDryDockDate =
                    new DateTime(2024, 6, 7)
            },

            new Tanker
            {
                Id = 3,
                Name = "Not Yet Due Vessel",
                LastDryDockDate =
                    new DateTime(2024, 6, 8)
            },

            new BulkVessel
            {
                Id = 4,
                Name = "Unknown Date Vessel",
                LastDryDockDate = null
            },

            new Tanker
            {
                Id = 5,
                Name = "Invalid Future Date Vessel",
                LastDryDockDate =
                    new DateTime(2026, 12, 8)
            },

            new BulkVessel
            {
                Id = 6,
                Name = "Month End Vessel",
                LastDryDockDate =
                    new DateTime(2023, 8, 31)
            }
        };

        foreach (var vessel in testVessels)
        {
            await vesselRepository.AddAsync(vessel);
        }

        ReportService reportService =
            new ReportService(
                vesselRepository,
                equipmentRepository,
                maintenanceJobRepository);

        var reports =
            await reportService
                .GetDryDockDueVesselsAsync(referenceDate);

        Console.WriteLine(
            "\nDry-Dock Boundary Tests");

        Console.WriteLine(
            "-----------------------");

        Check(
            "More than 30 months",
            reports.Any(x =>
                x.VesselId == 1 &&
                x.OverdueDays == 1));

        Check(
            "Exactly 30 months",
            !reports.Any(x => x.VesselId == 2));

        Check(
            "Less than 30 months",
            !reports.Any(x => x.VesselId == 3));

        Check(
            "Null dry-dock date",
            !reports.Any(x => x.VesselId == 4));

        Check(
            "Future dry-dock date",
            !reports.Any(x => x.VesselId == 5));

        Check(
            "Month-end calculation",
            reports.Any(x =>
                x.VesselId == 6 &&
                x.DryDockDueDate ==
                    new DateTime(2026, 2, 28) &&
                x.OverdueDays == 282));

        Check(
            "Correct report count",
            reports.Count == 2);

        Check(
            "Correct sorting",
            reports.Select(x => x.VesselId)
                .SequenceEqual(new[] { 6, 1 }));

        Check(
            "Vessel type pattern matching",
            reports.Any(x =>
                x.VesselId == 1 &&
                x.VesselType == "Tanker") &&
            reports.Any(x =>
                x.VesselId == 6 &&
                x.VesselType == "Bulk Vessel"));
    }

    private static void Check(
        string testName,
        bool condition)
    {
        Console.WriteLine(
            $"{testName}: " +
            $"{(condition ? "PASSED" : "FAILED")}");
    }
}
