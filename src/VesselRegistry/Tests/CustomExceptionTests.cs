
using VesselRegistry.Exceptions;
using VesselRegistry.Interfaces;
using VesselRegistry.Models;
using VesselRegistry.Repositories;

namespace VesselRegistry.Tests;

public static class CustomExceptionTests
{
    public static async Task RunAsync()
    {
        Console.WriteLine("\nCustom Exception Tests");
        Console.WriteLine("----------------------");

        IRepository<Vessel> repository =
            new Repository<Vessel>();

        await repository.AddAsync(new Tanker
        {
            Id = 1,
            Name = "Test Vessel"
        });

        // Test 1 - Duplicate entity
        await CheckAsync<DuplicateEntityException>(
            "Duplicate Entity",
            () => repository.AddAsync(new Tanker
            {
                Id = 1,
                Name = "Duplicate Vessel"
            }));

        // Test 2 - Update missing entity
        await CheckAsync<EntityNotFoundException>(
            "Update Missing Entity",
            () => repository.UpdateAsync(new Tanker
            {
                Id = 999,
                Name = "Missing Vessel"
            }));

        // Test 3 - Delete missing entity
        await CheckAsync<EntityNotFoundException>(
            "Delete Missing Entity",
            () => repository.DeleteAsync(999));

        // Test 4 - CSV validation exception
        await CheckAsync<CsvValidationException>(
            "CSV Validation Exception",
            () => throw new CsvValidationException(
                "Invalid CSV data"));
    }

    private static async Task CheckAsync<TException>(
        string testName,
        Func<Task> action)
        where TException : Exception
    {
        try
        {
            await action();

            Console.WriteLine(
                $"{testName}: FAILED - No exception");
        }
        catch (TException ex)
        {
            Console.WriteLine(
                $"{testName}: PASSED");

            Console.WriteLine(
                $"  Message: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"{testName}: FAILED - " +
                $"Unexpected {ex.GetType().Name}");
        }
    }
}
