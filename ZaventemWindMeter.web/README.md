# Zaventem Wind Meter Web

This Angular application provides the dashboard for Zaventem Wind Meter.

## Main functionality

- Loads the latest reading from `https://localhost:7180/api/wind/latest`.
- Loads 1, 7, or 31 days of history from `/api/wind/history`.
- Displays wind speed, gust speed, direction, and update time.
- Converts direction degrees to Dutch compass labels.
- Displays speed history with Chart.js.
- Shows API connection and history-loading errors.

## Development

```powershell
npm install
npm start
```

Open `http://localhost:4200`.

The application connects to the HTTPS API by default. Start the API first and ensure that CORS and local development certificates are available.

## Build and test

```powershell
npm run build
npm test
```

See the repository [README](../README.md) for architecture, API endpoints, database setup, and complete local setup instructions.
