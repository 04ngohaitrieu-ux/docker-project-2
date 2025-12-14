# Docker Full Stack Project

A complete full-stack application using:
- **Frontend**: Vue.js 3 with Vite
- **Backend**: ASP.NET Core 7.0 with Entity Framework Core
- **Database**: SQL Server 2019

## Project Structure

```
docker-project-2/
├── frontend/                 # Vue.js 3 application
│   ├── src/
│   ├── package.json
│   ├── Dockerfile
│   └── vite.config.js
├── backend/                  # ASP.NET Core API
│   ├── Controllers/
│   ├── Models/
│   ├── Data/
│   ├── TodoApi.csproj
│   ├── Dockerfile
│   └── Program.cs
├── docker-compose.yml        # Docker Compose configuration
└── README.md
```

## Quick Start

### Prerequisites
- Docker and Docker Compose installed
- Windows PowerShell or equivalent terminal

### Running the Application

1. **Navigate to project directory:**
   ```powershell
   cd c:\Users\ACER\docker-project-2
   ```

2. **Build and run containers:**
   ```powershell
   docker compose up --build
   ```

3. **Access the application:**
   - Frontend: http://localhost:5173
   - Backend API: http://localhost:5000
   - Swagger UI: http://localhost:5000/swagger

4. **Stop the application:**
   ```powershell
   docker compose down
   ```

## Services

### SQL Server (sqlserver)
- **Port**: 1433
- **SA Password**: YourPassword123!
- **Database**: TodoDb
- **Volume**: sqlserver_data

### ASP.NET Core Backend (backend)
- **Port**: 5000
- **Health Check**: Waits for SQL Server to be ready
- **Features**:
  - RESTful API for todo items
  - CORS enabled
  - Swagger/OpenAPI documentation
  - Automatic database migrations

### Vue.js 3 Frontend (frontend)
- **Port**: 5173
- **Features**:
  - Item management interface
  - Real-time API communication
  - Responsive design
  - Vite hot module replacement for development

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/items` | Get all items |
| GET | `/api/items/{id}` | Get item by ID |
| POST | `/api/items` | Create new item |
| PUT | `/api/items/{id}` | Update item |
| DELETE | `/api/items/{id}` | Delete item |

## Development

### Working with the Frontend
```powershell
# The frontend runs with hot reload during development
# Any changes to src/ directory will automatically refresh the browser
```

### Working with the Backend
```powershell
# The backend container runs with volume mounts
# Changes will require rebuilding with: docker compose up --build
```

### Viewing Logs
```powershell
# View all logs
docker compose logs

# View specific service logs
docker compose logs backend
docker compose logs frontend
docker compose logs sqlserver

# Follow logs in real-time
docker compose logs -f
```

## Database Management

### Connect to SQL Server
```powershell
# Using SQL Server Management Studio (SSMS)
# Server: localhost,1433
# Username: sa
# Password: YourPassword123!
```

### Access Database via Container
```powershell
docker exec -it sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourPassword123!" -Q "SELECT * FROM TodoDb.dbo.TodoItems"
```

## Common Commands

```powershell
# Build images without starting containers
docker compose build

# Start services in background
docker compose up -d

# Stop all services
docker compose stop

# Stop and remove containers
docker compose down

# Remove volumes as well
docker compose down -v

# Rebuild specific service
docker compose up --build backend
```

## Troubleshooting

### Port Already in Use
```powershell
# Find process using port 5000
Get-NetTCPConnection -LocalPort 5000

# Find process using port 5173
Get-NetTCPConnection -LocalPort 5173

# Stop running containers
docker compose down
```

### Database Connection Issues
```powershell
# Check SQL Server container logs
docker compose logs sqlserver

# Verify SQL Server is running
docker compose ps

# Restart SQL Server
docker compose restart sqlserver
```

### Frontend Not Connecting to Backend
- Ensure backend service is running: `docker compose logs backend`
- Check network connectivity: Services communicate via `backend` service name
- Verify CORS is enabled in backend

## Environment Variables

### Backend (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=sqlserver;Database=TodoDb;User Id=sa;Password=YourPassword123!;Encrypt=false;"
  }
}
```

### Frontend
- API base URL is determined by the backend service URL

## Production Deployment

For production deployment:
1. Update connection strings and credentials
2. Set proper environment variables
3. Use production-grade database backups
4. Implement SSL/TLS certificates
5. Configure proper firewall rules
6. Set resource limits in docker-compose.yml

## License

This project is created for educational purposes.

## Author

Created as part of a Docker practical exercise.
