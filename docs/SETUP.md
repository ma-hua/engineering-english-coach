# Local Setup Guide

This document provides a detailed local setup path for Engineering English Coach.

## Prerequisites

- .NET 8 SDK
- Node.js 20+
- Angular CLI 20+ (optional if using `npx ng`)

## 1) Clone and Restore

```bash
git clone <your-fork-or-repo-url>
cd ScrumMaster
```

Backend restore:

```bash
cd src/backend
dotnet restore
```

Frontend install:

```bash
cd ../frontend/engineering-english-coach
npm install
```

## 2) Configure AI

Runtime AI features use a real OpenAI-compatible provider. The tracked default provider configuration uses qwen.

### Local AI provider setup

1. Copy example config:

```bash
cp src/backend/EngineeringEnglishCoach.Api/appsettings.Development.json.example src/backend/EngineeringEnglishCoach.Api/appsettings.Development.json
```

2. Set `AI:ApiKey` in your local config, or set env var:

```bash
# PowerShell
$env:AI_API_KEY="your-key"
```

3. Confirm `AI:Provider`, `AI:BaseUrl`, and `AI:Model` match your provider.

## 3) Database Initialization

From `src/backend`:

```bash
dotnet ef database update --project EngineeringEnglishCoach.Infrastructure --startup-project EngineeringEnglishCoach.Api
```

SQLite is used by default. The database file is local and not committed.

## 4) Run the Application

Backend:

```bash
cd src/backend
dotnet run --project EngineeringEnglishCoach.Api
```

Frontend:

```bash
cd src/frontend/engineering-english-coach
ng serve
```

Default local endpoints:

- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`
- Frontend: `http://localhost:4200`

## 5) Run Tests

Backend unit tests:

```bash
dotnet test tests/EngineeringEnglishCoach.UnitTests/EngineeringEnglishCoach.UnitTests.csproj
```

Backend integration tests:

```bash
dotnet test tests/EngineeringEnglishCoach.IntegrationTests/EngineeringEnglishCoach.IntegrationTests.csproj
```

Frontend tests:

```bash
cd src/frontend/engineering-english-coach
npm run test -- --watch=false --browsers=ChromeHeadless
```

## 6) Troubleshooting

### Port conflicts

- Frontend expects backend on `http://localhost:5000` via `proxy.conf.json`.
- If port 5000 is occupied, stop conflicting processes or update both backend URL and proxy config.

### Locked DLL warnings on Windows

If `dotnet test` shows `MSB3026` file-lock warnings, stop running backend `dotnet run` processes first.

### Missing API key errors

If no key is found for runtime AI features, either:

- set `AI_API_KEY` / `OPENAI_API_KEY`, or
- add `AI:ApiKey` to your local development config.

Integration tests still use a deterministic test-local fake AI service, so test runs do not require a live model key.

### HTTPS redirection warning in tests

`Failed to determine the https port for redirect` can appear in test hosts and is not always a failing condition.
