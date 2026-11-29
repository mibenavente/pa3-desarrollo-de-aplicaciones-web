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

- **Backend:** ASP.NET Core Web API (.NET 10) con controladores
- **ORM:** Entity Framework Core + Npgsql (PostgreSQL)
- **API Gateway:** YARP Reverse Proxy
- **Testing:** xUnit + Testcontainers (PostgreSQL real) + Microsoft.AspNetCore.Mvc.Testing
- **Base de datos:** PostgreSQL 16/18
- **Contenedores:** Docker / Docker Compose

## Inicio rápido

### 1. Levantar PostgreSQL con Docker

```bash
docker compose up -d
```

Esto levanta dos instancias de PostgreSQL:
- `students_db` en el puerto **5432**
- `courses_db` en el puerto **5433**

> Si preferís una sola instancia con dos bases de datos, podés usar:
> ```bash
> docker run -d --name pg-universidad -e POSTGRES_PASSWORD=postgres -p 5432:5432 postgres:16
> ```
> Y cambiar el puerto en `Courses.Api/appsettings.json` a 5432.

### 2. Instalar herramienta EF Core

```bash
dotnet tool install --global dotnet-ef
```

### 3. Crear migraciones (si aún no existen)

```bash
dotnet ef migrations add InitialCreate --project src/Students.Api
dotnet ef migrations add InitialCreate --project src/Courses.Api
```

### 4. Ejecutar los servicios

Desde Rider: ejecutar múltiples proyectos en paralelo.

O desde la terminal (cada uno en su propia ventana):

```bash
dotnet run --project src/Students.Api
dotnet run --project src/Courses.Api
dotnet run --project src/ApiGateway
```

### 5. Ejecutar pruebas (requiere Docker)

```bash
dotnet test
```

## Endpoints

### Estudiantes

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/estudiantes` | Listar todos |
| GET | `/api/estudiantes/{id}` | Obtener por ID |
| POST | `/api/estudiantes` | Crear |
| PUT | `/api/estudiantes/{id}` | Actualizar |
| DELETE | `/api/estudiantes/{id}` | Eliminar |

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

### Cursos

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/cursos` | Listar todos |
| GET | `/api/cursos/{id}` | Obtener por ID |
| POST | `/api/cursos` | Crear |
| PUT | `/api/cursos/{id}` | Actualizar |
| DELETE | `/api/cursos/{id}` | Eliminar |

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
│   │   ├── Data/StudentsDbContext.cs
│   │   ├── DTOs/EstudianteDtos.cs
│   │   ├── Models/Estudiante.cs
│   │   └── Migrations/
│   ├── Courses.Api/
│   │   ├── Controllers/CursosController.cs
│   │   ├── Data/CoursesDbContext.cs
│   │   ├── DTOs/CursoDtos.cs
│   │   ├── Models/Curso.cs
│   │   └── Migrations/
│   └── ApiGateway/
│       ├── Program.cs
│       └── appsettings.json
├── tests/
│   ├── Students.Tests/EstudiantesApiTests.cs
│   └── Courses.Tests/CursosApiTests.cs
├── docs/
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
