
using System.Text.Json;
using VesselRegistry.Reports;
using VesselRegistry.Services;

namespace VesselRegistry.Tests;

public static class ReportExportTests
{
    public static async Task RunAsync()
    {
        Console.WriteLine("\nReport Export Tests");
        Console.WriteLine("-------------------");

        string testDirectory = Path.Combine(
            Path.GetTempPath(),
            "VesselRegistryTests",
            Guid.NewGuid().ToString());

        Directory.CreateDirectory(testDirectory);

        try
        {
            var reports = new List<MaintenanceCostReport>
            {
                new MaintenanceCostReport(
                    1,
                    "Ocean Star",
                    2026,
                    12,
                    2,
                    15000.50m),

                new MaintenanceCostReport(
                    2,
                    "Sea, Explorer",
                    2026,
                    12,
                    1,
                    5000m),

                new MaintenanceCostReport(
                    3,
                    "Vessel \"Alpha\"",
                    2026,
                    12,
                    3,
                    10000m)
            };

            ReportExportService exportService =
                new ReportExportService();

            string jsonPath = Path.Combine(
                testDirectory,
                "test_report.json");

            string csvPath = Path.Combine(
                testDirectory,
                "test_report.csv");

            await exportService.ExportJsonAsync(
                reports, jsonPath);

            await exportService.ExportCsvAsync(
                reports, csvPath);

            // Test 1 - JSON file exists
            Check(
                "JSON File Creation",
                File.Exists(jsonPath));

            // Test 2 - CSV file exists
            Check(
                "CSV File Creation",
                File.Exists(csvPath));

            // Test 3 - JSON content verification
            string jsonContent =
                await File.ReadAllTextAsync(jsonPath);

            var deserializedReports =
                JsonSerializer.Deserialize<
                    List<MaintenanceCostReport>>(
                        jsonContent);

            Check(
                "JSON Content Verification",
                deserializedReports != null &&
                deserializedReports.SequenceEqual(reports));

            // Read CSV output
            string[] csvLines =
                await File.ReadAllLinesAsync(csvPath);

            // Test 4 - CSV header
            Check(
                "CSV Header Verification",
                csvLines.Length > 0 &&
                csvLines[0] ==
                "VesselId,VesselName,Year,Month,JobCount,TotalCost");

            // Test 5 - CSV row count
            Check(
                "CSV Record Count",
                csvLines.Length == reports.Count + 1);

            // Test 6 - Decimal formatting
            Check(
                "Decimal Formatting",
                csvLines.Any(line =>
                    line.EndsWith(",15000.50")));

            // Test 7 - Comma escaping
            Check(
                "CSV Comma Escaping",
                csvLines.Any(line =>
                    line.Contains("\"Sea, Explorer\"")));

            // Test 8 - Quote escaping
            Check(
                "CSV Quote Escaping",
                csvLines.Any(line =>
                    line.Contains(
                        "\"Vessel \"\"Alpha\"\"\"")));

            // Test 9 - Empty JSON report
            string emptyJsonPath = Path.Combine(
                testDirectory,
                "empty_report.json");

            await exportService.ExportJsonAsync(
                new List<MaintenanceCostReport>(),
                emptyJsonPath);

            string emptyJson =
                await File.ReadAllTextAsync(emptyJsonPath);

            Check(
                "Empty JSON Report",
                emptyJson.Trim() == "[]");

            // Test 10 - Empty CSV report
            string emptyCsvPath = Path.Combine(
                testDirectory,
                "empty_report.csv");

            await exportService.ExportCsvAsync(
                new List<MaintenanceCostReport>(),
                emptyCsvPath);

            string[] emptyCsvLines =
                await File.ReadAllLinesAsync(
                    emptyCsvPath);

            Check(
                "Empty CSV Report",
                emptyCsvLines.Length == 1 &&
                emptyCsvLines[0] ==
                "VesselId,VesselName,Year,Month,JobCount,TotalCost");
        }
        finally
        {
            // Remove temporary test files
            if (Directory.Exists(testDirectory))
            {
                Directory.Delete(
                    testDirectory,
                    recursive: true);
            }
        }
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
