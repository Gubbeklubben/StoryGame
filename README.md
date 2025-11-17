# StoryGameMVC<br>ITPE3200 Mandatory Assignment, Part 2, Task 3

A web-based interactive story game (MVP) implemented with ASP.NET Core MVC as a proof-of-concept for the Part 2 assignment.

For Task 3, we chose a different topic than suggested in the assignment text. A generic fantasy story, "The Eye of the Serpent", comes bundled with the game.
However, by using the story creation mode, a user could easily build a custom story geared towards Sámi language learning or any other topic they desire.

The game engine implements branching logic and a basic variable system.
This facilitates the creation of conditional branches, meaning that the player's early choices could affect outcomes later in the story.

## Technology

- Backend & frontend: .NET 8.0 (ASP.NET Core MVC)
- Database: EF Core with SQLite (created at runtime)
- Node.js: v20.x

## Quick start

1. Open a terminal in the solution root.
2. Build and run:

```powershell
dotnet build
dotnet run --project StoryGameMVC
```

The application URL is shown in the console when started – http://localhost:5036 by default.

If the application is started via a VSCode launch profile, the default URL is https://localhost:7228 instead.

## Assignment compliance (summary)

- Implemented as an MVC web application using .NET Core 8.0 for both backend and frontend.
- MVP (proof-of-concept): demonstrates core functionality and playable story flow.
- Functionality: dynamic content, basic design, navigation, and CRUD for story-related entities (database-backed).
- Data layer: repository pattern with asynchronous EF Core access.
- Forms and validation: server-side validation where applicable.
- Error handling & logging: server-side error handling and logging are present.

## Other notes

- Images used in the project are AI-generated (Google Gemini Imagen).
- Test
