# StoryGameMVC — ITPE3200 (Part 2 MVP)

Interactive story game (MVP) implemented with ASP.NET Core MVC as a proof-of-concept for the Part 2 assignment.

## Technology

- Backend & frontend: .NET 8.0 (ASP.NET Core MVC)
- Database: EF Core with SQLite (created at runtime)
- Node.js: v20.x

## Quick start

1. Open a terminal in the solution root.
2. Build and run:

```powershell
dotnet build
dotnet run
```

The application URL is shown in the console when it starts.
On first run the database is seeded with a demo story ("The Eye of the Serpent").

## Assignment compliance (summary)

- Implemented as an MVC web application using .NET Core 8.0 for both backend and frontend.
- MVP (proof-of-concept): demonstrates core functionality and playable story flow.
- Functionality: dynamic content, basic design, navigation, and CRUD for story-related entities (database-backed).
- Data layer: repository pattern with asynchronous EF Core access.
- Forms & validation: server-side validation where applicable.
- Error handling & logging: server-side error handling and logging are present.

## Other notes

- Images used in the project are AI-generated (Google Gemini Imagen).
