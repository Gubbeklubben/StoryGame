# StoryGameMVC

Small ASP.NET Core MVC demo app demonstrating a choose-your-own-adventure story engine backed by SQLite.

![Project Screenshot Placeholder](screenshot-placeholder.png)  <!-- WARNING: This image file likely doesn't exist yet -->

## Quick overview

- ASP.NET Core (net8.0) MVC app.
- EF Core with SQLite for persistence.
- Seeds a demo story on startup so you can try the flow immediately.

## Prerequisites

- .NET 8 SDK
- Node.js (required for the MSBuild frontend build step) — tested with Node.js 20.x (LTS). Node.js 18.x or 20.x is recommended.
- Visual Studio 2022, VS Code, or any preferred editor

## Getting Started

### Build & run

1. Clone this repository:

   ```bash
   git clone https://github.com/yourusername/StoryGameMVC.git  <!-- WARNING: Placeholder URL needs updating -->
   cd StoryGameMVC
   ```

2. Restore and build:

   ```bash
   dotnet restore
   dotnet build
   ```

   The project includes an MSBuild target that runs `npm install` and copies frontend libs during build. If that fails, run `npm install` manually.

3. Run:

   ```bash
   dotnet run
   ```

   Open the URL shown in the console (typically `https://localhost:5001` or `http://localhost:5000`), or check `Properties/launchSettings.json` for launch profiles.

## Database & seed data

- Default connection string is in `appsettings.json` (uses `Data Source=AppDatabase.db` by default).
- On startup the app runs the DB seeder (see `Models/DbSeed.cs`) which currently recreates and seeds the database. Remove the recreate behavior in `DbSeed` if you want persistent data between runs.

## Try the demo

- From the home page click "Demo" to start the seeded story.
- Game flow is implemented in `Controllers/GameController.cs`. Views are in `Views/Game/`.
- Navigate through the story by selecting available choices at each step.

## Project architecture

### Data Models

- Story: Represents a complete adventure with multiple acts
- StoryAct: Individual scenes in the story
- Choice: Options available to the player in each act
- GameState: Tracks player progress through a story

### Project layout (important files)

- `Program.cs` — app startup, DB registration, seeding.
- `StoryGameMVC.csproj` — project file, includes frontend build target.
- `appsettings.json` — configuration and connection string.
- `Models/AppDbContext.cs` — EF Core DbContext and model configuration.
- `Models/DbSeed.cs` — demo data seeder.
- `Controllers/GameController.cs` — endpoints for game flow.
- `Views/Game/StoryAct.cshtml` — gameplay view.
- `wwwroot/` — static assets and frontend scripts.
- `package.json` — frontend dependencies (optional).

## Creating Custom Stories

To create your own story:

1. Modify the seed data in `Models/DbSeed.cs`
2. Follow the existing pattern of Story → StoryActs → Choices
3. Restart the application to see your new story

## Testing

- No unit tests included by default. Add tests under a Tests project and run via:

  ```bash
  dotnet test
  ```

## Deployment

- The app can be deployed to any environment supporting ASP.NET Core 8
- For production, consider:
  - Using a production-grade database
  - Setting up proper authentication if needed
  - Configuring HTTPS

## Troubleshooting

- If MSBuild frontend step fails on CI or your machine, ensure `node` and `npm` are on PATH and run `npm install` in the project root.
- To keep data between runs, modify or remove `EnsureDeleted()` in `Models/DbSeed.cs`.
- If you encounter database errors, try deleting the `AppDatabase.db` file and restart the application.

## Contributing

- This is demo/example code. If you plan to extend it, create feature branches and add tests for new behavior.
- Please follow the existing code style and conventions.

## License

MIT License (consider adding a proper LICENSE file)  <!-- WARNING: Inconsistent guidance - either specify MIT License or note that it needs a license -->

## FAQ

- **Q: Can I use a different database?**  
  A: Yes, modify the DbContext configuration in Program.cs and update dependencies.
  
- **Q: How do I add user accounts?**  
  A: Consider integrating ASP.NET Core Identity for authentication.
