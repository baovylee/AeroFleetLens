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

        return aircraftList;
    }
}