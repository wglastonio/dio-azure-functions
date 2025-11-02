# Functions Netflix API

## Overview
This project contains Azure Functions for a movie database application. It includes two main functions: one for retrieving all movies and another for fetching details of a specific movie.

## Project Structure
```
functions-netflix
├── fnGetAllMovies
│   ├── fnGetAllMovies.cs
│   ├── fnGetAllMovies.csproj
│   ├── host.json
│   ├── local.settings.json
│   ├── MovieResult.cs
│   └── Program.cs
├── fnGetMovieDetail
│   ├── fnGetMovieDetail.cs
│   ├── fnGetMovieDetail.csproj
│   ├── host.json
│   ├── local.settings.json
│   ├── MovieResult.cs
│   └── Program.cs
├── .vscode
│   ├── extensions.json
│   ├── launch.json
│   ├── settings.json
│   └── tasks.json
├── host.json
├── local.settings.json
├── wwwroot
│   └── index.html
└── README.md
```

## Function Endpoints

### Get All Movies
- **Endpoint:** `GET /api/GetAllMovies`
- **Description:** Retrieves a list of all movies from the database.
- **Response:** Returns a JSON array of movie objects.

### Get Movie Detail
- **Endpoint:** `GET /api/GetMovieDetail/{id}`
- **Description:** Retrieves detailed information about a specific movie by its ID.
- **Parameters:**
  - `id` (string): The unique identifier of the movie.
- **Response:** Returns a JSON object containing the details of the specified movie.

## Setup Instructions
1. Clone the repository to your local machine.
2. Navigate to the project directory.
3. Install the necessary dependencies using the command:
   ```
   dotnet restore
   ```
4. Run the functions locally using:
   ```
   func start
   ```
5. Access the endpoints via your browser or a tool like Postman.

## Usage
- Use the `/api/GetAllMovies` endpoint to fetch all movies.
- Use the `/api/GetMovieDetail/{id}` endpoint to fetch details of a specific movie by replacing `{id}` with the actual movie ID.

## License
This project is licensed under the MIT License.