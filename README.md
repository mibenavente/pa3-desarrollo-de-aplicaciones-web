# UniversidadXYZ — Sistema de Microservicios

Plataforma universitaria construida con **.NET 10**, **PostgreSQL** y arquitectura de microservicios.

## Arquitectura

```
Cliente
  │
  ▼
API Gateway (puerto 5000) ← YARP Reverse Proxy
  ├──► Students.Api  (puerto 5001)  ◄──► PostgreSQL students_db
  └──► Courses.Api   (puerto 5002)  ◄──► PostgreSQL courses_db
```

## Microservicios

| Servicio | Puerto | Base de datos | Swagger |
|---|---|---|---|
| Students.Api | 5001 | students_db | http://localhost:5001/swagger |
| Courses.Api | 5002 | courses_db | http://localhost:5002/swagger |
| ApiGateway | 5000 | — | — |

## Stack tecnológico

- **Backend:** ASP.NET Core Web API (.NET 10) con controladores, servicios y repositorios
- **ORM:** Entity Framework Core + Npgsql (PostgreSQL)
- **API Gateway:** YARP Reverse Proxy
- **Testing:** xUnit + Moq (unitarias) + Testcontainers PostgreSQL + `WebApplicationFactory` (integración)
- **Base de datos:** PostgreSQL 16/18 (`students_db` y `courses_db`)
- **Contenedores:** Docker / Docker Compose

## Inicio rápido

### 1. Levantar PostgreSQL

**Opción A — Con Docker Compose (crea `students_db` y `courses_db` automáticamente en el puerto 5432):**

```bash
docker compose up -d
```

**Opción B — Con PostgreSQL 18 local en Windows:**
Configura tu contraseña real en `src/Students.Api/appsettings.Development.json` y `src/Courses.Api/appsettings.Development.json` (ambos están ignorados por Git). Las bases de datos `students_db` y `courses_db` y sus tablas se crean automáticamente al iniciar cada servicio.

### 2. Instalar herramienta EF Core (si aún no la tenés)

```bash
dotnet tool install --global dotnet-ef --version 9.0.4
```

### 3. Aplicar migraciones (opcional, también se aplican automáticamente al iniciar)

```bash
dotnet ef database update --project src/Students.Api
dotnet ef database update --project src/Courses.Api
```

### 4. Ejecutar los servicios

Desde Rider: ejecutar múltiples proyectos en paralelo (`Students.Api`, `Courses.Api`, `ApiGateway`).

O desde la terminal (cada uno en su propia ventana):

```bash
dotnet run --project src/Students.Api
dotnet run --project src/Courses.Api
dotnet run --project src/ApiGateway
```

### 5. Ejecutar pruebas

```bash
# Pruebas unitarias (con Moq, no requieren PostgreSQL ni Docker)
dotnet test --filter Category=Unit

# Todas las pruebas (unitarias + integración)
# Usa Testcontainers si Docker está activo; si no, crea bases temporales en tu PostgreSQL 18 local
dotnet test
```

## Endpoints

### Estudiantes (`/api/estudiantes`)

| Método | Ruta | Descripción | Respuestas |
|--------|------|-------------|------------|
| GET | `/api/estudiantes` | Listar todos | 200 |
| GET | `/api/estudiantes/{id}` | Obtener por ID | 200, 404 |
| POST | `/api/estudiantes` | Registrar | 201, 400, 409 |
| PUT | `/api/estudiantes/{id}` | Actualizar | 204, 400, 404, 409 |
| DELETE | `/api/estudiantes/{id}` | Eliminar | 204, 404 |

**Body POST/PUT:**
```json
{
  "codigo": "20240001",
  "nombres": "Ana",
  "apellidos": "Pérez",
  "correo": "ana@uni.edu",
  "carrera": "Ingeniería de Sistemas"
}
```

### Cursos (`/api/cursos`)

| Método | Ruta | Descripción | Respuestas |
|--------|------|-------------|------------|
| GET | `/api/cursos` | Listar todos | 200 |
| GET | `/api/cursos/{id}` | Obtener por ID | 200, 404 |
| POST | `/api/cursos` | Registrar | 201, 400, 409 |
| PUT | `/api/cursos/{id}` | Actualizar | 204, 400, 404, 409 |
| DELETE | `/api/cursos/{id}` | Eliminar | 204, 404 |

**Body POST/PUT:**
```json
{
  "codigo": "CS101",
  "nombre": "Introducción a la Programación",
  "creditos": 4,
  "docente": "Dr. Juan Medina"
}
```

## Estructura del proyecto

```
UniversidadXYZ/
├── src/
│   ├── Students.Api/
│   │   ├── Controllers/EstudiantesController.cs
│   │   ├── Data/
│   │   │   ├── StudentsDbContext.cs
│   │   │   └── Migrations/
│   │   ├── DTOs/EstudianteDtos.cs
│   │   ├── Models/Estudiante.cs
│   │   ├── Repositories/
│   │   └── Services/
│   ├── Courses.Api/
│   │   ├── Controllers/CursosController.cs
│   │   ├── Data/
│   │   │   ├── CoursesDbContext.cs
│   │   │   └── Migrations/
│   │   ├── DTOs/CursoDtos.cs
│   │   ├── Models/Curso.cs
│   │   ├── Repositories/
│   │   └── Services/
│   └── ApiGateway/
│       ├── Program.cs
│       └── appsettings.json
├── tests/
│   ├── Students.Tests/
│   │   ├── EstudianteServiceTests.cs   (Unitarias con Moq)
│   │   └── EstudiantesApiTests.cs      (Integración con Testcontainers)
│   └── Courses.Tests/
│       ├── CursoServiceTests.cs        (Unitarias con Moq)
│       └── CursosApiTests.cs           (Integración con Testcontainers)
├── docker/
│   └── init-databases.sql
├── docs/
│   └── DocumentoTecnico.md
├── docker-compose.yml
└── README.md
```

## Flujo de trabajo Git

```
main
 └── develop
      ├── feature/students-crud
      ├── feature/courses-crud
      ├── feature/api-gateway
      ├── feature/tests-integracion
      └── docs/documento-tecnico
```

Convención de commits: `feat:`, `fix:`, `test:`, `docs:`, `chore:`
