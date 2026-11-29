# Documento Técnico — UniversidadXYZ

## 1. Descripción del Sistema

UniversidadXYZ es una plataforma universitaria implementada como **arquitectura de microservicios** sobre .NET 10. Gestiona dos dominios independientes: **Estudiantes** y **Cursos**, expuestos a través de un **API Gateway** unificado.

---

## 2. Arquitectura

```
                    ┌─────────────┐
     Clientes ─────►│ API Gateway │◄─── YARP Reverse Proxy
                    │  :5000      │
                    └──────┬──────┘
                           │
              ┌────────────┴────────────┐
              │                         │
     ┌────────▼────────┐     ┌──────────▼──────────┐
     │  Students.Api   │     │   Courses.Api        │
     │    :5001        │     │     :5002            │
     └────────┬────────┘     └──────────┬──────────┘
              │                         │
     ┌────────▼────────┐     ┌──────────▼──────────┐
     │   students_db   │     │    courses_db        │
     │  (PostgreSQL)   │     │  (PostgreSQL)        │
     └─────────────────┘     └──────────────────────┘
```

**Patrón:** Database-per-service (cada microservicio tiene su propia base de datos).

---

## 3. Stack Tecnológico

| Componente | Tecnología | Versión |
|---|---|---|
| Runtime | .NET | 10.0 LTS |
| Framework API | ASP.NET Core Web API | 10.0 |
| ORM | Entity Framework Core + Npgsql | 9.0.x |
| Base de datos | PostgreSQL | 16/18 |
| API Gateway | YARP Reverse Proxy | 2.3.x |
| Testing | xUnit + Testcontainers | 2.9 / 4.4 |
| Contenedores | Docker / Docker Compose | — |

---

## 4. Modelos de Datos

### Estudiante

| Campo | Tipo | Restricciones |
|---|---|---|
| Id | int | PK, identity |
| Codigo | string | Único, máx. 20 caracteres |
| Nombres | string | Requerido, máx. 100 |
| Apellidos | string | Requerido, máx. 100 |
| Correo | string | Único, email, máx. 150 |
| Carrera | string | Requerido, máx. 100 |

### Curso

| Campo | Tipo | Restricciones |
|---|---|---|
| Id | int | PK, identity |
| Codigo | string | Único, máx. 20 caracteres |
| Nombre | string | Requerido, máx. 150 |
| Creditos | int | Rango [1, 30] |
| Docente | string | Requerido, máx. 150 |

---

## 5. API REST

### Estudiantes (`/api/estudiantes`)

| Verbo | Ruta | Respuestas |
|---|---|---|
| GET | `/api/estudiantes` | 200 |
| GET | `/api/estudiantes/{id}` | 200, 404 |
| POST | `/api/estudiantes` | 201, 400, 409 |
| PUT | `/api/estudiantes/{id}` | 204, 400, 404, 409 |
| DELETE | `/api/estudiantes/{id}` | 204, 404 |

### Cursos (`/api/cursos`)

| Verbo | Ruta | Respuestas |
|---|---|---|
| GET | `/api/cursos` | 200 |
| GET | `/api/cursos/{id}` | 200, 404 |
| POST | `/api/cursos` | 201, 400, 409 |
| PUT | `/api/cursos/{id}` | 204, 400, 404, 409 |
| DELETE | `/api/cursos/{id}` | 204, 404 |

**Convención de errores:** todos los errores usan el estándar **RFC 7807 (ProblemDetails)**.

---

## 6. Estrategia de Pruebas

### Integración (Testcontainers)
- Se levanta un contenedor PostgreSQL real por clase de prueba.
- Se aplican migraciones EF Core al inicio.
- Se prueba el flujo HTTP completo (controlador → servicio → base de datos).

### Casos cubiertos
| Caso | Resultado esperado |
|---|---|
| Listar recursos vacíos | 200 |
| Crear recurso válido | 201 |
| Consultar por ID existente | 200 |
| Actualizar recurso | 204 |
| Eliminar recurso | 204 |
| Consultar ID inexistente | 404 |
| Crear con código duplicado | 409 |
| Crear con datos inválidos | 400 |

---

## 7. Flujo de Trabajo Git

```
main ◄── develop ◄── feature/students-crud
                 ◄── feature/courses-crud
                 ◄── feature/api-gateway
                 ◄── feature/tests-integracion
                 ◄── docs/documento-tecnico
```

Convención de commits: `feat:`, `fix:`, `test:`, `docs:`, `chore:`

---

## 8. Instrucciones de Despliegue

```bash
# 1. Bases de datos
docker compose up -d

# 2. Instalar EF CLI
dotnet tool install --global dotnet-ef

# 3. Migraciones
dotnet ef migrations add InitialCreate --project src/Students.Api
dotnet ef database update --project src/Students.Api

dotnet ef migrations add InitialCreate --project src/Courses.Api
dotnet ef database update --project src/Courses.Api

# 4. Ejecutar (cada uno en su terminal)
dotnet run --project src/Students.Api
dotnet run --project src/Courses.Api
dotnet run --project src/ApiGateway

# 5. Pruebas (requiere Docker)
dotnet test
```
