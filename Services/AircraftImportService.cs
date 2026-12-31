using AeroFleetLens.Models;
using AeroFleetLens.Data;
using CsvHelper;
using CsvHelper.TypeConversion;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using MissingFieldException = System.MissingFieldException;

namespace AeroFleetLens.Services;

public class AircraftImportService
{
    private readonly ApplicationDbContext _context;

    public AircraftImportService(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Aircraft> ReadCsv(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "Aircraft CSV file not found.",
                filePath
            );
        }

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(
            reader,
            CultureInfo.InvariantCulture
        );

        csv.Context.RegisterClassMap<AircraftMap>();

        List<Aircraft> validAircraft = new List<Aircraft>();

        int totalRecords = 0;
        int invalidRecords = 0;

        csv.Read();
        csv.ReadHeader();
        csv.ValidateHeader<Aircraft>();

        while (csv.Read())
        {
            if (string.IsNullOrWhiteSpace(csv.Parser.RawRecord))
            {
                continue;
            }
            totalRecords++;

            Aircraft aircraft;

            try
            {
                aircraft = csv.GetRecord<Aircraft>();
            }
            catch (TypeConverterException)
            {
                invalidRecords++;

                Console.WriteLine(
                    $"Invalid data type at row {csv.Parser.Row}."
                );

                continue;
            }
            catch(MissingFieldException)
            {
                invalidRecords++;
                Console.WriteLine($"Missing fields at row {csv.Parser.Row}.");
                continue;
            }

            CleanAircraft(aircraft);

            List<string> errors = ValidateAircraft(aircraft);

            if (errors.Count == 0)
            {
                validAircraft.Add(aircraft);
            }
            else
            {
                invalidRecords++;

                Console.WriteLine(
                    $"Invalid aircraft: {aircraft.Registration}"
                );

                foreach (string error in errors)
                {
                    Console.WriteLine($"- {error}");
                }
            }
        }

        Console.WriteLine($"Total records: {totalRecords}");
        Console.WriteLine($"Valid records: {validAircraft.Count}");
        Console.WriteLine($"Invalid records: {invalidRecords}");

        return validAircraft;
    }

    public async Task<int> ImportAsync(string filePath)
    {
        List<Aircraft> aircraftList = ReadCsv(filePath);

        var existingRegistrations = await _context.Aircrafts
            .Select(a => a.Registration)
            .ToListAsync();

        HashSet<string> registrations = new HashSet<string>(
            existingRegistrations.Select(r => r.Trim()),
            StringComparer.OrdinalIgnoreCase
        );

        await UpdateImagesAsync(aircraftList);

        List<Aircraft> newAircraft = new List<Aircraft>();

        int duplicateCount = 0;

        foreach (Aircraft aircraft in aircraftList)
        {
            if (!registrations.Add(aircraft.Registration))
            {
                duplicateCount++;

                Console.WriteLine(
                    $"Duplicate aircraft skipped: {aircraft.Registration}"
                );

                continue;
            }

            newAircraft.Add(aircraft);
        }

        if (newAircraft.Count > 0)
        {
            await _context.Aircrafts.AddRangeAsync(newAircraft);
            await _context.SaveChangesAsync();
        }

        Console.WriteLine($"Duplicate records: {duplicateCount}");
        Console.WriteLine($"Imported aircraft: {newAircraft.Count}");

        return newAircraft.Count;
    }

    // Existing aircraft are not re-imported, so copy new image paths to them
    private async Task UpdateImagesAsync(List<Aircraft> aircraftList)
    {
        var existingAircraft = await _context.Aircrafts.ToListAsync();

        foreach (Aircraft existing in existingAircraft)
        {
            Aircraft? imported = aircraftList.FirstOrDefault(a =>
                a.Registration.Equals(
                    existing.Registration.Trim(),
                    StringComparison.OrdinalIgnoreCase
                )
            );

            if (!string.IsNullOrWhiteSpace(imported?.ImageUrl))
            {
                existing.ImageUrl = imported.ImageUrl;
            }
        }

        await _context.SaveChangesAsync();
    }

    private static void CleanAircraft(Aircraft aircraft)
    {
        aircraft.Registration = (aircraft.Registration ?? "")
            .Trim()
            .ToUpperInvariant();

        aircraft.Model = (aircraft.Model ?? "").Trim();

        aircraft.Manufacturer = (aircraft.Manufacturer ?? "").Trim();

        aircraft.SerialNumber = (aircraft.SerialNumber ?? "").Trim();

        aircraft.ImageUrl = (aircraft.ImageUrl ?? "").Trim();
    }

    private static List<string> ValidateAircraft(Aircraft aircraft)
    {
        List<string> errors = new List<string>();

        if (string.IsNullOrWhiteSpace(aircraft.Registration))
        {
            errors.Add("Registration is required.");
        }

        if (string.IsNullOrWhiteSpace(aircraft.Model))
        {
            errors.Add("Aircraft model is required.");
        }

        if (string.IsNullOrWhiteSpace(aircraft.Manufacturer))
        {
            errors.Add("Manufacturer is required.");
        }

        if (aircraft.ManufacturingYear < 1903 ||
            aircraft.ManufacturingYear > DateTime.Now.Year)
        {
            errors.Add("Invalid manufacturing year.");
        }

        if (string.IsNullOrWhiteSpace(aircraft.SerialNumber))
        {
            errors.Add("Serial number is required.");
        }

        if (aircraft.DeliveryDate.Year < aircraft.ManufacturingYear)
        {
            errors.Add(
                "Delivery date cannot be before manufacturing year."
            );
        }

        if (aircraft.DeliveryDate.Date > DateTime.Today)
        {
            errors.Add("Delivery date cannot be in the future.");
        }

        return errors;
    }
}