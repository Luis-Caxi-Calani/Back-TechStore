# 🛒 TechStore Backend

Este es el backend de **TechStore**, un e-commerce desarrollado en **ASP.NET Core 8 Web API** con **Entity Framework Core** y **SQL Server**.

## 🚀 Tecnologías utilizadas
- [.NET 8](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [ASP.NET Core Web API](https://learn.microsoft.com/en-us/aspnet/core/web-api)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [SQL Server](https://www.microsoft.com/es-es/sql-server/sql-server-downloads)
- [Swagger](https://swagger.io/) (para la documentación de endpoints)

---

## ⚙️ Requisitos previos

Antes de levantar el proyecto necesitas:

- Tener instalado **.NET 8 SDK** → [Descargar aquí](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)  
- Tener acceso a **SQL Server** (local o en hosting).  
- Configurar la cadena de conexión en `appsettings.json`.

Ejemplo de `appsettings.json` (con SQL Server en hosting):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=SQL8010.site4now.net;Database=db_abe581_techstore;User Id=db_abe581_techstore_admin;Password=Sql12345678;Encrypt=False;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

▶️ Cómo ejecutar el proyecto

# Clonar el repositorio
- git clone https://github.com/tu-usuario/techstore-backend.git
- cd techstore-backend/Back_TechStore

# Restaurar dependencias
- dotnet restore

# Ejecutar el proyecto
- dotnet run

# Acceder a Swagger en el navegador
- https://localhost:7040/swagger
