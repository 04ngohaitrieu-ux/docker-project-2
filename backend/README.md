# ASP.NET Core Backend API

This is an ASP.NET Core 7.0 Web API with Entity Framework Core and SQL Server integration.

## Features
- RESTful API endpoints for Todo items
- Entity Framework Core with SQL Server database
- CORS support for Vue.js frontend
- Swagger/OpenAPI documentation
- Automatic database migrations

## API Endpoints

- `GET /api/items` - Get all items
- `GET /api/items/{id}` - Get item by ID
- `POST /api/items` - Create new item
- `PUT /api/items/{id}` - Update item
- `DELETE /api/items/{id}` - Delete item

## Development
```bash
dotnet restore
dotnet run
```

## Swagger UI
Navigate to `http://localhost:5000/swagger` to view API documentation.
