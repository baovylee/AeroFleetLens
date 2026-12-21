using CsvHelper.Configuration;
using AeroFleetLens.Models;

namespace AeroFleetLens.Services;

public sealed class AircraftMap : ClassMap<Aircraft>
{
    public AircraftMap()
    {
        Map(a => a.Registration).Name("Registration");
        Map(a => a.Model).Name("Model");
        Map(a => a.Manufacturer).Name("Manufacturer");
        Map(a => a.ManufacturingYear).Name("ManufacturingYear");
        Map(a => a.SerialNumber).Name("SerialNumber");

        Map(a => a.DeliveryDate)
            .Name("DeliveryDate")
            .TypeConverterOption.Format("yyyy-MM-dd");

        Map(a => a.ImageUrl).Name("ImageUrl");
    }
}