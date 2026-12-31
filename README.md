# AeroFleetLens

A small ASP.NET Core app for browsing an airline fleet and tracking the status of each aircraft. It uses the 84 aircraft registered to Jazz Aviation, which flies as Air Canada Express.

The aircraft are real, but their status (available, in flight, maintenance, parked) is made up. This project isn't affiliated with Jazz or Air Canada.

## What it does

- Search, filter and sort the fleet, with a page for each aircraft
- Change an aircraft's status and see its history
- Charts for status, models, manufacturers and age
- Availability trends over 7, 14 or 30 days

## Running it

With Docker:

```bash
docker run --rm -p 5050:8080 -v aerofleet-data:/app/data ghcr.io/baovylee/aerofleetlens:latest
```

Then open http://localhost:5050. On an ARM machine, such as an Apple Silicon Mac, add `--platform linux/amd64`.

With the .NET 11 SDK:

```bash
dotnet run --launch-profile http
```

Then open http://localhost:5179. The SQLite database is created on first run and filled from `Datasets/aircraft.csv`.

## Updating the fleet

```bash
dotnet run --file scripts/UpdateFleet.cs
```

This downloads the current register and rebuilds the CSV. The app adds new aircraft the next time it starts, but it doesn't remove ones that have left the fleet.

The register has no delivery dates, so the app shows the date of the current registration instead.

## Built with

ASP.NET Core MVC, EF Core, SQLite, CsvHelper, Bootstrap and Chart.js. GitHub Actions builds the app, checks that the container starts, and publishes the image.

## Sources

- Aircraft data: [Transport Canada, Canadian Civil Aircraft Register](https://wwwapps.tc.gc.ca/Saf-Sec-Sur/2/CCARCS-RIACC/download/ccarcsdb.zip) (zip download)
- Photos: [Wikimedia Commons](https://commons.wikimedia.org/). Authors and licenses are listed in [photo-credits.html](wwwroot/photo-credits.html). For 19 aircraft the photo shows another plane of the same model.

