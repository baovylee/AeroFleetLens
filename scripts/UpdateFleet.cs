#:package CsvHelper@33.1.0

// Rebuilds Datasets/aircraft.csv from the Canadian Civil Aircraft Register.
// Run from the project folder:
//   dotnet run --file scripts/UpdateFleet.cs
//   dotnet run --file scripts/UpdateFleet.cs -- "Jazz Aviation LP" path/to/ccarcsdb.zip
// Both arguments are optional; without a zip path the register is downloaded.

using System.Globalization;
using System.IO.Compression;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;

const string RegisterUrl =
    "https://wwwapps.tc.gc.ca/Saf-Sec-Sur/2/CCARCS-RIACC/download/ccarcsdb.zip";
const string OutputPath = "Datasets/aircraft.csv";
const string PhotoFolder = "wwwroot/images/aircraft";

// Column positions in carscurr.txt (documented in carslayout.txt inside the zip)
const int Mark = 0, CommonName = 3, ModelName = 4, Serial = 5;
const int EffectiveDate = 22, ManufactureDate = 31, Status = 38;

// Register model name -> display name and manufacturer
var models = new Dictionary<string, (string Model, string Manufacturer)>
{
    ["CL-600-2D24 (Series 900)"] = ("CRJ-900", "Bombardier"),
    ["DHC-8-402"] = ("Dash 8-400", "De Havilland Canada"),
    ["ERJ 170-200 SU"] = ("Embraer 175", "Embraer")
};

if (!File.Exists("AeroFleetLens.csproj"))
{
    Console.Error.WriteLine("Run this script from the AeroFleetLens project folder.");
    return 1;
}

string owner = args.Length > 0 ? args[0] : "Jazz Aviation LP";

byte[] data;

if (args.Length > 1)
{
    data = await File.ReadAllBytesAsync(args[1]);
}
else
{
    using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
    data = await client.GetByteArrayAsync(RegisterUrl);
}

using var archive = new ZipArchive(new MemoryStream(data));

var ownedMarks = ReadRows(archive, "carsownr.txt")
    .Where(row => row.Length > 1 &&
                  row[1].Trim().Equals(owner, StringComparison.OrdinalIgnoreCase))
    .Select(row => row[Mark].Trim())
    .ToHashSet();

var fleet = new List<string[]>();

foreach (string[] row in ReadRows(archive, "carscurr.txt"))
{
    if (row.Length <= Status ||
        !ownedMarks.Contains(row[Mark].Trim()) ||
        row[Status].Trim() != "Registered")
    {
        continue;
    }

    string registration = $"C-{row[Mark].Trim()}";

    // The register has no delivery date, so DeliveryDate holds the date
    // the current registration took effect
    string registered = row[EffectiveDate].Trim().Replace('/', '-');
    string manufactured = row[ManufactureDate].Trim();

    if (registered.Length == 0 || manufactured.Length < 4)
    {
        Console.WriteLine($"Skipped {registration}: missing date");
        continue;
    }

    string rawModel = row[ModelName].Trim();

    var (model, manufacturer) = models.TryGetValue(rawModel, out var known)
        ? known
        : (rawModel, row[CommonName].Trim());

    fleet.Add([
        registration, model, manufacturer, manufactured[..4],
        row[Serial].Trim(), registered, PhotoUrl(registration, model)
    ]);
}

if (fleet.Count == 0)
{
    Console.Error.WriteLine($"No registered aircraft found for '{owner}'; CSV not changed.");
    return 1;
}

var csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture) { NewLine = "\n" };

using (var csv = new CsvWriter(new StreamWriter(OutputPath), csvConfig))
{
    string[] header =
    [
        "Registration", "Model", "Manufacturer", "ManufacturingYear",
        "SerialNumber", "DeliveryDate", "ImageUrl"
    ];

    foreach (string[] line in fleet.OrderBy(f => f[0], StringComparer.Ordinal).Prepend(header))
    {
        foreach (string field in line)
        {
            csv.WriteField(field);
        }

        csv.NextRecord();
    }
}

Console.WriteLine($"Wrote {fleet.Count} aircraft to {OutputPath}");
return 0;

static IEnumerable<string[]> ReadRows(ZipArchive archive, string name)
{
    var entry = archive.GetEntry(name)
        ?? throw new InvalidDataException($"{name} is missing from the register zip.");

    var config = new CsvConfiguration(CultureInfo.InvariantCulture)
    {
        HasHeaderRecord = false,
        BadDataFound = null
    };

    using var reader = new StreamReader(entry.Open(), Encoding.Latin1);
    using var parser = new CsvParser(reader, config);

    while (parser.Read())
    {
        yield return parser.Record!;
    }
}

// Photo of this exact aircraft, else one of the same model, else empty
static string PhotoUrl(string registration, string model)
{
    string modelFile = "model-" + model.ToLowerInvariant().Replace(' ', '-');

    foreach (string name in new[] { registration, modelFile })
    {
        if (File.Exists($"{PhotoFolder}/{name}.jpg"))
        {
            return $"/images/aircraft/{name}.jpg";
        }
    }

    return "";
}
