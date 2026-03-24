# RecipeBook API

A simple ASP.NET Core Web API for managing recipes.

## Endpoints

Base URL: `https://localhost:5001`

All endpoints are under the `api/recipes` route.

## Returns a list of recipe names `GET /api/recipes`  
## Returns basic details for a single recipe `GET /api/recipes/{name}`
## Creates a new recipe `POST /api/recipes`
## Updates an existing recipe identified by recipe name `PUT /api/recipes/{name}`
## Deletes the recipe identified by recipe name `DELETE /api/recipes/{name}`
## Returns extended recipe details (ingredients and instructions) `GET /api/recipes/details/{name}`


## Swagger / API Docs

This project uses Swagger for interactive API documentation.

- Swagger is enabled automatically when the app is running in the Development environment.
- After starting the API, open: `http://localhost:5001/swagger` 


## How to Run the App

### Prerequisites

- .NET 9 SDK installed

### From the command line

1. Navigate to the solution folder

> cd RecipeBook

2. Run the API project:
   
> dotnet run --project RecipeBook.Api

3. Once running, the API will listen on `https://localhost:5001`
4. Open the Swagger UI at `http://localhost:5001/swagger/` to explore and test the endpoints.

### From VS Code/ Visual Studio

- Open the solution `RecipeBook.sln`.
- Set `RecipeBook.Api` as the startup project.
- Run/debug the project.
- Navigate to the Swagger URL shown in the debug console or browser `https://localhost:5001/swagger`
