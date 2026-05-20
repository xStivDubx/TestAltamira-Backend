# TestAltamira
API REST desarrollada en ASP.NET Core (.NET 10) orientada a la gestión de tickets, aplicaciones y comentarios.
El proyecto implementa una arquitectura por capas utilizando el patrón Repository, Entity Framework Core y documentación interactiva con Swagger/OpenAPI.


## Tecnologías utilizadas
- ASP.NET Core (.NET 10)
- Entity Framework Core
- SQL Server
- AutoMapper
- Swagger / OpenAPI
- Patrón Repository
- Inyección de Dependencias


## Arquitectura del proyecto

El proyecto se encuentra organizado por capas y responsabilidades para mantener un código limpio, escalable y fácil de mantener.

```text
TestAltamira
│
├── Controllers
├── Data
├── Mapping
├── Migrations
├── Models
├── Repository
│   ├── IRepository
│   └── Implementaciones
├── Program.cs
└── appsettings.json
```

### Descripción de capas

#### Controllers
Contiene los endpoints REST de la aplicación.

Responsabilidades:
- Recepción de solicitudes HTTP
- Validaciones básicas
- Manejo de respuestas HTTP
- Comunicación con repositorios

Ejemplo:
- `TicketController`
- `AplicacionController`

#### Data
Contiene la configuración de acceso a datos y el `ApplicationDbContext`.

Responsabilidades:
- Configuración de Entity Framework Core
- Definición de DbSets
- Configuración de entidades y relaciones

#### Mapping
Contiene los perfiles de AutoMapper.

Responsabilidades:
- Conversión entre DTOs y entidades
- Separación entre modelos de base de datos y modelos expuestos en la API

#### Migrations
Contiene las migraciones generadas por Entity Framework Core.

Responsabilidades:
- Control de cambios de base de datos
- Versionamiento del esquema SQL

#### Models
Contiene las entidades y DTOs del sistema.

Responsabilidades:
- Representación de tablas
- Objetos de transferencia de datos (DTOs)

Ejemplo:
- `Ticket`
- `Aplicacion`
- `Usuario`
- `TicketComentario`

#### Repository
Implementación del patrón Repository para desacoplar el acceso a datos.

##### IRepository
Contiene las interfaces.

Ejemplo:
- `ITicketRepository`
- `IAplicacionRepository`
- `IUsuarioRepository`

##### Implementaciones
Contiene la lógica de acceso a base de datos.

Ejemplo:
- `TicketRepository`
- `AplicacionRepository`
- `UsuarioRepository`

#### Funcionalidades implementadas
- Gestión de Aplicaciones
  - Crear aplicación
  - Obtener aplicaciones
  - Obtener aplicación por ID
  - Actualizar aplicación
  - Eliminar aplicación
- Gestión de Tickets
  - Crear ticket
  - Obtener tickets
  - Obtener ticket por ID
  - Filtrar tickets
  - Actualizar ticket
  - Actualizar estado del ticket
- Gestión de Comentarios
  - Asociación de comentarios a tickets
  - Historial de estados


# Configuración de base de datos y ejecución de migraciones

## 1. Configurar cadena de conexión

Modificar el archivo:

```text
appsettings.json
```

Actualizar la cadena de conexión según el entorno local:

```json
"ConnectionStrings": {
  "ConexionSql": "Server=localhost;Database=TestAltamira;User Id=usuario;Password=password;TrustServerCertificate=True;"
}
```

---

# 2. Instalar Entity Framework Tools

Si no se encuentran instaladas las herramientas de Entity Framework Core, ejecutar:

```bash
dotnet tool install --global dotnet-ef
```

Verificar instalación:

```bash
dotnet ef
```

---

# 3. Restaurar dependencias del proyecto

Ubicarse en la raíz del proyecto y ejecutar:

```bash
dotnet restore
```

---

# 4. Ejecutar migraciones

Para crear automáticamente las tablas y estructura de base de datos ejecutar:

```bash
dotnet ef database update
```

Este comando aplicará todas las migraciones existentes ubicadas en la carpeta:

```text
Migrations/
```

---

# 5. Ejecutar el proyecto

```bash
dotnet run
```

---

# 6. Acceder a Swagger

Una vez iniciado el proyecto, ingresar desde el navegador:

```text
https://localhost:7077/
```

o

```text
https://localhost:PUERTO/swagger
```

Dependiendo del puerto configurado localmente.