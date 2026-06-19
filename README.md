# FinAccount API

Cuarto proyecto del programa **Bankaool .NET Fintech Bridge Lab**.

API REST con ASP.NET Core Web API para practicar arquitectura backend fintech.

## Stack

- Ubuntu
- .NET 8
- C#
- ASP.NET Core Web API
- Swagger/OpenAPI
- Postman

## Conceptos practicados

- Controllers
- Services
- DTOs
- Models
- Dependency Injection
- Swagger
- Postman
- ApiResponse<T>
- OperationResult<T>
- Validators
- Application Service
- Helpers
- HTTP status codes: 200, 201, 400, 404, 409

## Endpoints

### Health

```http
GET /api/health
Accounts
GET /api/accounts
GET /api/accounts/{accountNumber}
POST /api/accounts
PATCH /api/accounts/{accountNumber}/status
Movements
GET /api/accounts/{accountNumber}/movements
POST /api/accounts/{accountNumber}/movements
Summary
GET /api/accounts/{accountNumber}/summary
Dashboard
GET /api/dashboard
Response standard

La API usa:

{
  "success": true,
  "message": "Operation completed successfully.",
  "data": {}
}
Comandos

Restaurar paquetes:

dotnet restore

Build:

dotnet build

Ejecutar:

dotnet run

Modo desarrollo:

dotnet watch run

Limpiar procesos si hay conflictos:

pkill -f "dotnet"
dotnet clean
rm -rf bin obj
Swagger

Con la API corriendo:

http://localhost:5261/swagger
Postman

Colección:

postman/finaccount-api.postman_collection.json

Variable base:

baseUrl = http://localhost:5261


