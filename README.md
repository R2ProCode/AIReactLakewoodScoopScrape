# Scoop Reader

A responsive reader for The Lakewood Scoop. The ASP.NET Core backend retrieves the homepage through Jina AI, parses its article blocks with AngleSharp, and serves the results to a React and Vite frontend.

Each story includes a clickable title, its thumbnail and excerpt when available, and the reported comment count. The reader also supports searching the loaded stories and refreshing the feed.

## Requirements

- .NET 9 SDK
- Node.js 20.19+ or 22.12+ and npm
- Internet access to Jina AI and the article image hosts

## Setup and run

From the repository root, install the frontend dependencies and restore the solution.

```sh
npm --prefix AIReactLakewoodScoopScrape.Web/ClientApp ci
dotnet restore AIReactLakewoodScoopScrape.sln
```

Run the existing development profile.

```sh
dotnet run --project AIReactLakewoodScoopScrape.Web
```

The development backend starts the Vite server automatically. Open [http://localhost:3000](http://localhost:3000). The checked-in launch profile and Vite proxy currently use backend port **5039**. Their existing settings are preserved.

## API

- `GET /api/scoop` returns the article feed and its fetch timestamp.
- `GET /api/scoop?refresh=true` requests a fresh scrape.

The backend caches successful results for three minutes. If Jina is unavailable or the page contains no recognizable article blocks, the API returns HTTP 502. Missing comment counts are reported as unavailable. An explicit zero remains zero.

## Build and test

```sh
dotnet build AIReactLakewoodScoopScrape.sln
dotnet run --project AIReactLakewoodScoopScrape.Tests
npm --prefix AIReactLakewoodScoopScrape.Web/ClientApp run build
```

The test executable runs deterministic parser checks for links, images, excerpts, comment counts, duplicate stories and missing fields. To check the live integration, run the application and request `/api/scoop` from the backend.

## Project structure

- `AIReactLakewoodScoopScrape.Web/Services` contains the Jina client integration and AngleSharp parser.
- `AIReactLakewoodScoopScrape.Web/Controllers` exposes the feed endpoint.
- `AIReactLakewoodScoopScrape.Web/Models` contains the response models.
- `AIReactLakewoodScoopScrape.Web/ClientApp/src` contains the React pages, components and styles.
- `AIReactLakewoodScoopScrape.Tests` contains the parser checks.

The feed is read from the public homepage. Changes to its HTML structure may require updating the parser selectors.
