# Visual Studio Handbook Chapter 17

A minimal ASP.NET Core Web API created for Visual Studio 2026 handbook Chapter 17.

## Features

- Minimal API endpoints for managing an in-memory product list
- A weather forecast controller using ASP.NET Core MVC
- HTTP requests provided for testing the product endpoints
- .NET 10 target framework

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2026 or another compatible C# editor

## Run the API

From the repository root:

```bash
dotnet run
```

The HTTP profile uses `http://localhost:5133` by default. The launch settings also provide an HTTPS profile using `https://localhost:7195`.

## Product endpoints

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/products` | Get all products |
| `GET` | `/products/{id}` | Get a product by ID |
| `POST` | `/products` | Add a product |

Example POST request:

```bash
curl -X POST http://localhost:5133/products \
  -H "Content-Type: application/json" \
  -d '{"id":2,"name":"Notebook","price":12.50}'
```

The sample application begins with one product:

```json
{
  "id": 1,
  "name": "Pen",
  "price": 1.5
}
```

Product data is stored in memory and is reset whenever the application restarts.

## Additional endpoint

The project also includes `WeatherForecastController`, available at:

```text
GET /WeatherForecast
```

## Test with HTTP requests

Open `VS2026Handbook_Chapter17.http` in Visual Studio and run the supplied requests against the local server.

## Project structure

```text
Controllers/                        MVC weather forecast controller
Properties/launchSettings.json      HTTP and HTTPS launch profiles
Program.cs                          Minimal API configuration and product routes
WeatherForecast.cs                  Weather forecast response model
VS2026Handbook_Chapter17.csproj     Project and package configuration
VS2026Handbook_Chapter17.http       Example API requests
VS2026Handbook_Chapter17.slnx       Visual Studio solution file
```
