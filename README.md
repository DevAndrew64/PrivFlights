# Travel Requests API

API RESTful desarrollada en .NET 9 para la gestión de solicitudes de viajes corporativos.
Implementa Clean Architecture, autenticación JWT, y persistencia con SQL Server

### Autenticación y Seguridad
-  Registro de usuarios con roles (Solicitante/Aprobador)
-  Autenticación con JWT
-  Contraseñas encriptadas con BCrypt
-  Recuperación de contraseña con código de verificación temporal
-  Protección de endpoints por roles

### Gestión de Solicitudes
-  CRUD completo de solicitudes de viaje
-  Validaciones de negocio (fechas, ciudades)
-  Aprobación/Rechazo (solo para Aprobadores)
-  Estados: Pendiente, Aprobada, Rechazada
-  Historial de solicitudes por usuario

### Características Técnicas
-  Clean Architecture (4 capas)
-  Repository Pattern
-  Inyección de dependencias
-  Validaciones con FluentValidation
-  Middleware de manejo de errores
-  Logging con Serilog
-  Documentación con Swagger/OpenAPI
-  Tests unitarios con xUnit y Moq


## 🛠️ Tecnologías

- **.NET 9.0**
- **C# 10**
- **Entity Framework Core 7**
- **SQL Server**
- **JWT Bearer Authentication**
- **BCrypt.Net** (encriptación de contraseñas)
- **FluentValidation** (validaciones)
- **Serilog** (logging)
- **Swagger/OpenAPI** (documentación)
- **xUnit & Moq** (testing)
- **Docker** (containerización)

Me fue algo confuso seguir la Clean Architecture, he trabajado mas con el patron de diseño Hexagonal

### Capas

- **Domain**: Entidades y lógica de negocio pura
- **Application**: Casos de uso, DTOs, interfaces
- **Infrastructure**: Implementación de persistencia y servicios externos
- **API**: Controllers, middleware, configuración

## Requisitos

- [.NET SDK 6.0+](https://dotnet.microsoft.com/download)
- [SQL Server 2019+](https://www.microsoft.com/sql-server/sql-server-downloads) (Express, Developer, o LocalDB)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o [VS Code](https://code.visualstudio.com/) (Yo use VS 2022)
[Postman](https://www.postman.com/downloads/) o similar para probar la API
- [Git](https://git-scm.com/)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

##  Instalación

### 1. Clonar el repositorio
bash
git clone https://github.com/tu-usuario/TravelRequestsAPI.git
cd TravelRequestsAPI


### 2. Restaurar paquetes
bash
dotnet restore

### 3. Configurar la base de datos

Editar `src/TravelRequests.Api/appsettings.json` con cadena de conexión:
json

{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TravelRequestsDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}

**Cadenas de conexión comunes:**

- **SQL Server Express**: `Server=localhost\\SQLEXPRESS;Database=TravelRequestsDB;...`
- **LocalDB**: `Server=(localdb)\\mssqllocaldb;Database=TravelRequestsDB;...`
- **SQL Server con autenticación**: `Server=localhost;Database=TravelRequestsDB;User Id=sa;Password=tupassword;...`

### 4. Crear la base de datos

#### Opción A: Con Migraciones de EF Core
bash
cd src/TravelRequests.Api

# Crear migración
dotnet ef migrations add InitialCreate --project ../TravelRequests.Infrastructure

# Aplicar migración
dotnet ef database update --project ../TravelRequests.Infrastructure


#### Opción B: Con Script SQL

Ejecuta el archivo `database-script.sql` en SSMS.

### appsettings.json

{
  "ConnectionStrings": {
    "DefaultConnection": "CADENA_CONEXION_"
  },
  "JwtSettings": {
    "SecretKey": "SK-puede ser autogenerada despues que tenga 32 caracteres alfanumericos",
    "Issuer": "TravelRequestsAPI",
    "Audience": "TravelRequestsClient",
    "ExpirationMinutes": 5
  }
}

## Ejecución

### Modo Development
bash

cd src/TravelRequests.Api
dotnet run


La API estará disponible en:
http://localhost:5255/
- Swagger: `https://localhost:5001`

## Endpoints

### Autenticación (`/api/auth`)

| Método | Endpoint | Descripción | Autenticación |
|--------|----------|-------------|---------------|
| POST | `/register` | Registrar nuevo usuario | No |
| POST | `/login` | Iniciar sesión | No |
| POST | `/request-password-reset` | Solicitar código de recuperación | No |
| POST | `/reset-password` | Restablecer contraseña | No |

### Solicitudes (`/api/travelrequests`)

| Método | Endpoint | Descripción | Autenticación | Rol |
|--------|----------|-------------|---------------|-----|
| POST | `/` | Crear solicitud | Sí | Todos |
| GET | `/my-requests` | Mis solicitudes | Sí | Todos |
| GET | `/` | Todas las solicitudes | Sí | Aprobador |
| GET | `/{id}` | Obtener solicitud | Sí | Todos |
| PATCH | `/{id}/status` | Cambiar estado | Sí | Aprobador |

### Usuarios (`/api/users`)

| Método | Endpoint | Descripción | Autenticación | Rol |
|--------|----------|-------------|---------------|-----|
| GET | `/` | Listar usuarios | Sí | Aprobador |
| GET | `/{id}` | Obtener usuario | Sí | Aprobador |

### Ejemplos de uso

#### Registrar usuario
```bash
POST /api/auth/register
Content-Type: application/json

{
  "name": "Juan Pérez",
  "email": "juan@company.com",
  "password": "Password123",
  "role": "Solicitante"
}
```

#### Crear solicitud
```bash
POST /api/travelrequests
Authorization: Bearer {token}
Content-Type: application/json

{
  "originCity": "Bogotá",
  "destinationCity": "Medellín",
  "departureDate": "2024-03-15",
  "returnDate": "2024-03-20",
  "justification": "Reunión con cliente importante"
}
```

## Docker

### Construir y ejecutar con Docker Compose
```bash

docker-compose build


docker-compose up -d


docker-compose logs -f api

# Detener servicios
docker-compose down