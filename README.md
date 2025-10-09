# StoryGameMVC

Small ASP.NET Core MVC demo app demonstrating a choose-your-own-adventure story engine backed by SQLite.

## Quick overview
- ASP.NET Core (net8.0) MVC app.
- EF Core with SQLite for persistence.
- Seeds a demo story on startup so you can try the flow immediately.

## Prerequisites
- .NET 8 SDK
- Node.js (required for the MSBuild frontend build step) — tested with Node.js 20.x (LTS). Node.js 18.x or 20.x is recommended.

## Build & run
1. Restore and build:
   ```
   dotnet restore
   dotnet build
   ```
   The project includes an MSBuild target that runs `npm install` and copies frontend libs during build. If that fails, run `npm install` manually.

2. Run:
   ```
   dotnet run
   ```
   Open the URL shown in the console (or check `Properties/launchSettings.json` for launch profiles).

## Database & seed data
- Default connection string is in `appsettings.json` (uses `Data Source=AppDatabase.db` by default).
- On startup the app runs the DB seeder (see `Models/DbSeed.cs`) which currently recreates and seeds the database. Remove the recreate behavior in `DbSeed` if you want persistent data between runs.

## Try the demo
- From the home page click "Demo" to start the seeded story.
- Game flow is implemented in `Controllers/GameController.cs`. Views are in `Views/Game/`.

## Project layout (important files)
- `Program.cs` — app startup, DB registration, seeding.
- `StoryGameMVC.csproj` — project file, includes frontend build target.
- `appsettings.json` — configuration and connection string.
- `Models/AppDbContext.cs` — EF Core DbContext and model configuration.
- `Models/DbSeed.cs` — demo data seeder.
- `Controllers/GameController.cs` — endpoints for game flow.
- `Views/Game/StoryAct.cshtml` — gameplay view.
- `wwwroot/` — static assets and frontend scripts.
- `package.json` — frontend dependencies (optional).

## Testing
- No unit tests included by default. Add tests under a Tests project and run via:
  ```
  dotnet test
  ```

## Troubleshooting
- If MSBuild frontend step fails on CI or your machine, ensure `node` and `npm` are on PATH and run `npm install` in the project root.
- To keep data between runs, modify or remove `EnsureDeleted()` in `Models/DbSeed.cs`.

## Contributing
- This is demo/example code. If you plan to extend it, create feature branches and add tests for new behavior.

## License
- No license included. Add a LICENSE file if you intend to publish.

## Referenced files
- `Program.cs`
- `StoryGameMVC.csproj`
- `appsettings.json`
- `Models/AppDbContext.cs`
- `Models/DbSeed.cs`
- `Controllers/GameController.cs`
- `Views/Game/StoryAct.cshtml`
- `Properties/launchSettings.json`
- `wwwroot/js/site.js`
- `package.json`
