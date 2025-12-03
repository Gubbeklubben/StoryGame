# StoryGame<br>ITPE3200 Final Exam &ndash; Task 3

A web-based interactive story game (MVP) implemented with ASP.NET Core MVC + React for the ITPE3200 final exam (task 3).

For more information, see the included project documentation (uploaded as PDF in Inspera).

## How to Run the Project
#### (Note: This section is copied verbatim from the project documentation.)

The recommended method for running the project is using the built-in Visual Studio Code configuration. First, open the application root folder in VSCode and navigate to the "Run and Debug" panel. From the launch dropdown, select the "API + React" compound configuration and press F5 to start debugging. This single action automates the entire startup process: it launches the .NET API backend (after its build-api pre-task), runs `npm install` in the client directory to ensure all dependencies are installed, and then starts the React development server with `npm run dev`. The client will automatically open in the browser at http://localhost:5173.

Alternatively, the project can be run manually from two separate terminals. In the first terminal, navigate to the api folder (`cd api`) and execute `dotnet run` to start the backend. The API will then be accessible at https://localhost:7228, with its Swagger interface available at https://localhost:7228/swagger. In a second terminal, navigate to the client folder (`cd client`) and run `npm install` to install its dependencies. Once installed, run `npm run dev` to start the frontend development server. The application can then be accessed by opening http://localhost:5173 in a browser. 

The project can also be found self-hosted here: https://StoryGame.no.