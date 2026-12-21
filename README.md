# Zaventem Wind Meter

Zaventem Wind Meter is a full-stack application that collects wind observations for Zaventem and Brussels Airport (EBBR), stores them in SQL Server, and presents the latest conditions and historical trends in an Angular dashboard.

## Application overview

The application consists of two parts:

- **ASP.NET Core API**: exposes wind readings and runs a background synchronization worker.
- **Angular web application**: displays current wind speed, gust speed, wind direction, and a historical chart.

Wind data is sourced from Open-Meteo for the coordinates `50.9010, 4.4844`, with values measured or forecast at a 10-meter height.

## Features

### Current conditions

The dashboard shows:

- Latest wind speed in km/h
- Latest wind gusts in km/h
- Wind direction in degrees and cardinal direction
- Timestamp of the latest reading

The UI refreshes both the latest reading and the selected history by pressing **Vernieuwen**.

### Historical chart

The chart plots wind speed and wind gusts over time. The available ranges are:

- Last 24 hours
- Last 7 days
- Last 31 days

Labels use Belgian Dutch date/time formatting. The API limits history requests to 1-31 days.

### Automatic synchronization

The `WindSyncWorker` starts with the API. It:

1. Requests current and hourly wind data from Open-Meteo.
2. Filters readings to the last 31 days.
3. Converts ISO timestamps to UTC.
4. Avoids timestamps already stored in the database.
5. Inserts new hourly and current readings.
6. Deletes readings older than 31 days.
7. Repeats the synchronization every 15 minutes.

Errors are logged and the next synchronization remains scheduled.

## Architecture

```text
Open-Meteo
    |
    v
WindSyncWorker (ASP.NET Core hosted service)
    |
    v
SQL Server / WindReadings
    ^
    |
WindController
    |
    v
Angular dashboard
```

### API project structure

- `Program.cs`: configures CORS, controllers, OpenAPI, SQL Server, HTTP clients, and the worker.
- `Controllers/WindController.cs`: provides latest and historical reading endpoints.
- `Workers/WindSyncWorker.cs`: performs Open-Meteo synchronization every 15 minutes.
- `Data/AppDbContext.cs`: defines the Entity Framework database context.
- `Models/WindReading.cs`: persists each wind observation.
- `DTOs/WindReadingDto.cs`: API response shape.
- `DTOs/OpenMeteoResponse.cs`: deserializes Open-Meteo responses.
- `Migrations/`: creates the `WindReadings` table and unique timestamp index.

### Web project structure

- `src/app/app.ts`: dashboard state, API calls, chart data, and direction conversion.
- `src/app/app.html`: dashboard cards, range buttons, error state, and chart.
- `src/app/services/wind.ts`: typed Angular HTTP client.
- `src/app/app.config.ts`: HTTP client and Chart.js providers.

## API endpoints

### Get the latest reading

```http
GET /api/wind/latest
```

Response: `200 OK`

```json
{
  "recordedAt": "2026-12-21T10:00:00Z",
  "windSpeedKmh": 18.4,
  "windGustKmh": 27.2,
  "windDirectionDegrees": 225
}
```

Returns `404 Not Found` when no readings exist.

### Get history

```http
GET /api/wind/history?days=7
```

The `days` parameter is clamped to the range `1-31`. If omitted, it defaults to `7`.

Response: `200 OK`

```json
[
  {
    "recordedAt": "2026-12-20T10:00:00Z",
    "windSpeedKmh": 16.2,
    "windGustKmh": 24.8,
    "windDirectionDegrees": 218
  }
]
```

The history is ordered by `RecordedAt` from oldest to newest.

## Database

The default connection uses LocalDB:

```text
Server=(localdb)\mssqllocaldb
Database=ZaventemWindDb
```

The `WindReadings` table contains:

| Column | Type | Purpose |
| --- | --- | --- |
| `Id` | `int` | Primary key; SQL Server identity |
| `RecordedAt` | `datetime2` | UTC timestamp of the observation |
| `WindSpeedKmh` | `float` | Sustained wind speed |
| `WindGustKmh` | `float` | Gust speed |
| `WindDirectionDegrees` | `int` | Wind direction in degrees |

`RecordedAt` has a unique index, preventing duplicate timestamps for the same observation.

## Prerequisites

- .NET 10 SDK
- SQL Server LocalDB
- Node.js with npm
- Angular CLI-compatible npm environment

## Running locally

### 1. Configure the database

Ensure SQL Server LocalDB is available. Apply the initial migration from the repository root:

```powershell
dotnet ef database update --project ZaventemWindMeter.api/ZaventemWindMeter.api.csproj
```

Override the default connection string in `ZaventemWindMeter.api/appsettings.Development.json` or environment configuration if needed.

### 2. Start the API

```powershell
dotnet run --project ZaventemWindMeter.api/ZaventemWindMeter.api.csproj
```

The HTTPS launch profile uses:

- API: `https://localhost:7180`
- HTTP API: `http://localhost:5078`

OpenAPI is enabled in the Development environment.

### 3. Start the Angular app

```powershell
cd ZaventemWindMeter.web
npm install
npm start
```

Open `http://localhost:4200`.

The web app expects the API at `https://localhost:7180`. CORS allows requests from `http://localhost:4200`.

## Building and testing

Build the API:

```powershell
dotnet build ZaventemWindMeter.slnx
```

Build the web application:

```powershell
cd ZaventemWindMeter.web
npm run build
```

Run the Angular unit tests:

```powershell
npm test
```

## Behavior and limitations

- Synchronization is in-process and runs only while the API host is running.
- There is no automatic database migration at application startup.
- Retention is limited to approximately 31 days.
- The worker stores one reading per UTC timestamp; timestamps can contain hourly Open-Meteo observations and a separate current observation.
- The dashboard makes the latest and history requests independently.
- The UI is in Dutch and uses Belgian Dutch date formatting.
