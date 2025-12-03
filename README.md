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

### Prerequisites

- .NET 8.0 SDK
- Node.js v20.x or later

### Running the application

The project consists of a backend API (.NET) and a frontend client (React/Vite) that need to be run separately.

#### Option 1: HTTP (Recommended for fresh environments)

This is the default configuration and works without any certificate setup.

1. **Start the backend API:**

   ```powershell
   cd api
   dotnet run
   ```

   The API will run on <http://localhost:5036>

2. **Start the frontend client** (in a new terminal):

   ```powershell
   cd client
   npm install
   npm run dev
   ```

   The client will run on <http://localhost:5173>

3. Open your browser to <http://localhost:5173>

#### Option 2: HTTPS (Requires certificate trust)

If you prefer to use HTTPS:

1. Trust the development certificate:

   ```powershell
   dotnet dev-certs https --trust
   ```

2. Update `api/Properties/launchSettings.json` to use the "https" profile as default

3. Update `client/.env.development` to:

   ```env
   VITE_API_URL=https://localhost:7228
   ```

4. Update `api/appsettings.json` JWT settings to use HTTPS:

   ```json
   "Issuer": "https://localhost:7228",
   "Audience": "https://localhost:7228"
   ```

5. Follow the same steps as Option 1 to start the application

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
