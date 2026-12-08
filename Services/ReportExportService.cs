
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace VesselRegistry.Services;

public class ReportExportService
{
    private static readonly JsonSerializerOptions JsonOptions =
        new JsonSerializerOptions
        {
            WriteIndented = true
        };

    // Export any report to JSON
    public async Task ExportJsonAsync<T>(
        IEnumerable<T> reports,
        string filePath)
    {
        EnsureDirectoryExists(filePath);

        await using FileStream stream =
            File.Create(filePath);

        await JsonSerializer.SerializeAsync(
            stream,
            reports,
            JsonOptions);

        Console.WriteLine(
            $"JSON exported: {filePath}");
    }

    // Export any report to CSV
    public async Task ExportCsvAsync<T>(
        IEnumerable<T> reports,
        string filePath)
    {
        EnsureDirectoryExists(filePath);

        PropertyInfo[] properties =
            typeof(T).GetProperties(
                BindingFlags.Public |
                BindingFlags.Instance);

        await using StreamWriter writer =
            new StreamWriter(
                filePath,
                false,
                new UTF8Encoding(true));

        // Write CSV header
        string header = string.Join(
            ",",
            properties.Select(
                property => EscapeCsv(property.Name)));

        await writer.WriteLineAsync(header);

        // Write report records
        foreach (var report in reports)
        {
            var values = properties.Select(property =>
            {
                object? value =
                    property.GetValue(report);

                return EscapeCsv(
                    FormatValue(value));
            });

            string line = string.Join(",", values);

            await writer.WriteLineAsync(line);
        }

        Console.WriteLine(
            $"CSV exported: {filePath}");
    }

    // Create output directory if required
    private static void EnsureDirectoryExists(
        string filePath)
    {
        string? directory =
            Path.GetDirectoryName(filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    // Convert property values to CSV-friendly text
    private static string FormatValue(object? value)
    {
        return value switch
        {
            null => string.Empty,

            DateTime date =>
                date.ToString(
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture),

            IFormattable formattable =>
                formattable.ToString(
                    null,
                    CultureInfo.InvariantCulture),

            _ => value.ToString() ?? string.Empty
        };
    }

    // Handle commas, quotes and line breaks
    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') ||
            value.Contains('"') ||
            value.Contains('\n') ||
            value.Contains('\r'))
        {
            return "\"" +
                value.Replace("\"", "\"\"") +
                "\"";
        }

        return value;
    }
}
