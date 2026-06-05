# Reservaciones API

API REST para la gestión de salas y reservaciones, construida con ASP.NET Core 8 y Entity Framework Core.

---

## Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server) (local o remoto)
- [EF Core CLI](https://learn.microsoft.com/ef/core/cli/dotnet)

Para instalar EF Core CLI si no lo tienes:

```bash
dotnet tool install --global dotnet-ef
```

---

## Configuración de la base de datos

Edita el archivo `Reservaciones/appsettings.json` y ajusta la cadena de conexión:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=ReservacionesDb;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True;Encrypt=false;"
}
```

---

## Migraciones

Desde la carpeta `Reservaciones/Reservaciones/`:

```bash
# Crear la migración inicial
dotnet ef migrations add InitialCreate --project Reservaciones.csproj

# Aplicar la migración a la base de datos
dotnet ef database update --project Reservaciones.csproj
```

---

## Ejecutar el proyecto

```bash
dotnet run --project Reservaciones.csproj
```

La API estará disponible en:

```
https://localhost:{puerto}
http://localhost:{puerto}
```

> El puerto se muestra en la consola al iniciar. Puedes configurarlo en `Properties/launchSettings.json`.

---

## Swagger

En ambiente de desarrollo, la documentación interactiva está disponible en:

```
https://localhost:{puerto}/swagger
```

---

## Endpoints

### Room `/api/room`

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/room` | Listar salas (filtros: `isActive`, `search`) |
| GET | `/api/room/{id}` | Obtener sala por ID |
| POST | `/api/room` | Crear sala |
| PUT | `/api/room/{id}` | Actualizar sala |
| PATCH | `/api/room/{id}/cancel` | Desactivar sala |
| DELETE | `/api/room/{id}` | Eliminar sala |

### Reservation `/api/reservation`

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/reservation` | Listar reservaciones (filtros: `roomId`, `status`, `reservedBy`, `startDate`, `endDate`, `page`, `pageSize`) |
| GET | `/api/reservation/{id}` | Obtener reservación por ID |
| POST | `/api/reservation` | Crear reservación |
| PUT | `/api/reservation/{id}` | Actualizar reservación |
| DELETE | `/api/reservation/{id}` | Eliminar reservación |

---

## Reglas de negocio

- No se puede reservar en una sala inactiva.
- `StartTime` debe ser mayor a la fecha y hora actual.
- `EndTime` debe ser mayor a `StartTime`.
- No se pueden traslapar horarios en la misma sala (las reservaciones con status `Cancelled` no bloquean horarios).
- No se puede modificar ni eliminar una reservación con status `Cancelled`.
- No se puede eliminar una sala que tenga reservaciones futuras activas.

---

## Pruebas con Postman

Importa el archivo `Reservaciones.postman_collection.json` en Postman y ajusta la variable `baseUrl` al puerto de tu proyecto.

---

## Estructura del proyecto

```
Reservaciones/
├── Controllers/
│   ├── RoomController.cs
│   └── ReservationController.cs
├── Data/
│   └── AppDbContext.cs
├── DTOs/
│   ├── Room/
│   │   ├── CreateRoomDto.cs
│   │   └── UpdateRoomDto.cs
│   └── Reservation/
│       ├── CreateReservationDto.cs
│       └── UpdateReservationDto.cs
├── Middleware/
│   └── ExceptionMiddleware.cs
├── Models/
│   ├── ApiErrorResponse.cs
│   ├── Reservation.cs
│   └── Room.cs
├── appsettings.json
└── Program.cs
```
