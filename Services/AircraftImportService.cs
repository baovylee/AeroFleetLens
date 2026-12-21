using AeroFleetLens.Models;
using CsvHelper;
using System.Globalization;

namespace AeroFleetLens.Services;

public class AircraftImportService
{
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

        List<Aircraft> aircraftList = csv
            .GetRecords<Aircraft>()
            .ToList();

        List<Aircraft> validAircraft = new List<Aircraft>();

        foreach (Aircraft aircraft in aircraftList)
        {
            CleanAircraft(aircraft);

            List<string> errors = ValidateAircraft(aircraft);

            if (errors.Count == 0)
            {
                validAircraft.Add(aircraft);
            }
            else
            {
                Console.WriteLine(
                    $"Invalid aircraft: {aircraft.Registration}"
                );

                foreach (string error in errors)
                {
                    Console.WriteLine($"- {error}");
                }
            }
        }

        Console.WriteLine($"Total records: {aircraftList.Count}");
        Console.WriteLine($"Valid records: {validAircraft.Count}");
        Console.WriteLine(
            $"Invalid records: {aircraftList.Count - validAircraft.Count}"
        );

        return validAircraft;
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
            errors.Add("Delivery date cannot be before manufacturing year.");
        }

        if (aircraft.DeliveryDate.Date > DateTime.Today)
        {
            errors.Add("Delivery date cannot be in the future.");
        }

        return errors;
    }
}