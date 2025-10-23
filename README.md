# ITPE3200 - Mandatory Assignment Basic Project 2025H

MVC Web Application MVP - Part 2 Submission

## Project overview

This repository contains the Minimum Viable Product (MVP) for a web-based interactive game implemented with ASP.NET Core MVC. The goal for Part 2 is Task 3: "A web-based interactive game" implemented as a proof-of-concept.

- Group: Gubbeklubben  
- Technology stack: ASP.NET Core 8.0 (MVC)  
- Database: EF Core with SQLite (AppDatabase.db)
- Node.js version: v20.x LTS

## Prerequisites

- .NET 8 SDK
- Node.js (tested with v20.x LTS)

## Build & Run

Open a terminal in the solution root (where StoryGameMVC.sln is located), then run:

```bash
dotnet build
dotnet run
```

The app will start and typically be available at the URL shown in the console (for example: <https://localhost:7228>).

Note: On first run the application seeds the database with a playable demo story ("The Eye of the Serpent") via DbSeed, so you can immediately try the game.

## Technical compliance

- Entities & CRUD: Story, StoryAct and GameState; CRUD implemented for Story and partial support for StoryAct/Choice. (`Models/Story.cs`, `Models/StoryAct.cs`, `Models/GameState.cs`)  
- Repository pattern & DAL: Interfaces and concrete repositories using EF Core. (`DAL/IStoryRepository.cs`, `DAL/StoryRepository.cs`)  
- Asynchronous DB access: Repository methods implemented asynchronously. (`DAL/StoryRepository.cs`)  
- Forms & validation: MVC forms with server-side validation. (`Controllers/BuildController.cs`, `Views/Build/`)  
- Error handling & logging: Global exception middleware and built-in logging. (`Middleware/GlobalExceptionHandlerMiddleware.cs`, `Program.cs`)  
- UX: Responsive "Retro" theme. (`wwwroot/css/site.retro.css`)

## Submission notes

- Images used in the project are AI-generated (Google Gemini Imagen “nano banana”).  
- The .zip submitted for the assignment excludes `/bin`, `/obj`, and `/node_modules` to reduce size.
