# InventoryAITest

## AI-generated project notice

This project is generated with the assistance of artificial intelligence (AI). The source code, project structure, tests, and documentation may have been created or modified by AI tools. It is intended as a starting point and should be reviewed, tested, and validated by humans before being used in production.

## Overview

InventoryAITest is an ASP.NET Core Web API for managing user accounts. It is built with .NET 10 and uses Entity Framework Core with SQL Server.

The solution follows a layered architecture:

- `Inventory.Api` - HTTP controllers, middleware, authentication, Swagger, and application startup
- `Inventory.Application` - CQRS commands and queries, MediatR handlers, and validation
- `Inventory.Infrastructure` - database context, repositories, migrations, JWT, and service implementations
- `Inventory.Domain` - domain entities and shared models
- `Inventory.Test` - unit and integration-style tests

## Features

- User account creation, retrieval, update, and soft deletion
- Login/user lookup
- JWT authentication
- Fluent validation through a MediatR pipeline
- Swagger/OpenAPI documentation
- CORS configuration
- Entity Framework Core migrations
- xUnit tests and in-memory database tests

## Requirements

- .NET SDK 10.0
- SQL Server LocalDB for the Development configuration on Windows
- A SQL Server instance or another compatible connection configuration for other environments

## Getting started

Restore dependencies:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build
```

Run the API:

```bash
dotnet run --project Inventory.Api
```

The default development configuration uses:

```text
Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SampleDb;Integrated Security=True
```

Update `Inventory.Api/appsettings.Development.json` if your SQL Server connection differs.

## API endpoints

| Method | Route | Authentication | Purpose |
| --- | --- | --- | --- |
| `POST` | `/api/Login` | Anonymous | Look up a user |
| `GET` | `/api/User` | Required | List users |
| `POST` | `/api/User` | Required | Create a user |
| `PUT` | `/api/User/{id}` | Required | Update a user |
| `DELETE` | `/api/User/{id}` | Required | Soft-delete a user |

Swagger is configured by the API startup, so when the application is running, open the Swagger UI URL shown in the launch settings or terminal output.

## Testing

Run the complete test suite:

```bash
dotnet test
```

The project also builds and tests automatically through GitHub Actions on pushes and pull requests to `master`.
