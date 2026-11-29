using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Students.Api.Data;
using Testcontainers.PostgreSql;
using Xunit;

namespace Students.Tests.Integration;

[Trait("Category", "Integration")]
public class EstudiantesApiTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _pg = new PostgreSqlBuilder()
        .WithImage("postgres:16")
        .Build();

    private WebApplicationFactory<Program> _factory = null!;

    public async Task InitializeAsync()
    {
        await _pg.StartAsync();

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(b =>
            {
                b.UseSetting("ConnectionStrings:Default", _pg.GetConnectionString());
            });

        // Ensure schema is up-to-date
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<StudentsDbContext>();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _factory.DisposeAsync();
        await _pg.DisposeAsync();
    }

    private HttpClient CreateClient() => _factory.CreateClient();

    // ─── Happy path ───────────────────────────────────────────────────────────

    [Fact]
    public async Task Listar_Estudiantes_RetornaOk()
    {
        var client = CreateClient();
        var response = await client.GetAsync("/api/estudiantes");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Crear_Estudiante_RetornaCreated()
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/estudiantes", new
        {
            codigo = "20240001",
            nombres = "Ana",
            apellidos = "Pérez",
            correo = "ana@uni.edu",
            carrera = "Ingeniería de Sistemas"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Consultar_EstudianteExistente_RetornaOk()
    {
        var client = CreateClient();

        // Create first
        var created = await client.PostAsJsonAsync("/api/estudiantes", new
        {
            codigo = "20240002",
            nombres = "Luis",
            apellidos = "García",
            correo = "luis@uni.edu",
            carrera = "Matemáticas"
        });
        created.EnsureSuccessStatusCode();
        var dto = await created.Content.ReadFromJsonAsync<EstudianteResponse>();

        var response = await client.GetAsync($"/api/estudiantes/{dto!.Id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Actualizar_Estudiante_RetornaNoContent()
    {
        var client = CreateClient();

        var created = await client.PostAsJsonAsync("/api/estudiantes", new
        {
            codigo = "20240003",
            nombres = "María",
            apellidos = "López",
            correo = "maria@uni.edu",
            carrera = "Física"
        });
        created.EnsureSuccessStatusCode();
        var dto = await created.Content.ReadFromJsonAsync<EstudianteResponse>();

        var update = await client.PutAsJsonAsync($"/api/estudiantes/{dto!.Id}", new
        {
            codigo = "20240003",
            nombres = "María Elena",
            apellidos = "López Ruiz",
            correo = "maria@uni.edu",
            carrera = "Física Teórica"
        });
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
    }

    [Fact]
    public async Task Eliminar_Estudiante_RetornaNoContent()
    {
        var client = CreateClient();

        var created = await client.PostAsJsonAsync("/api/estudiantes", new
        {
            codigo = "20240004",
            nombres = "Pedro",
            apellidos = "Ramírez",
            correo = "pedro@uni.edu",
            carrera = "Química"
        });
        created.EnsureSuccessStatusCode();
        var dto = await created.Content.ReadFromJsonAsync<EstudianteResponse>();

        var delete = await client.DeleteAsync($"/api/estudiantes/{dto!.Id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
    }

    // ─── Error cases ──────────────────────────────────────────────────────────

    [Fact]
    public async Task Consultar_EstudianteInexistente_RetornaNotFound()
    {
        var client = CreateClient();
        var response = await client.GetAsync("/api/estudiantes/99999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Crear_EstudianteCodigoDuplicado_RetornaConflict()
    {
        var client = CreateClient();

        await client.PostAsJsonAsync("/api/estudiantes", new
        {
            codigo = "DUP001",
            nombres = "Carlos",
            apellidos = "Vega",
            correo = "carlos@uni.edu",
            carrera = "Derecho"
        });

        var response = await client.PostAsJsonAsync("/api/estudiantes", new
        {
            codigo = "DUP001",
            nombres = "Otro",
            apellidos = "Nombre",
            correo = "otro@uni.edu",
            carrera = "Medicina"
        });
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Crear_EstudianteCorreoDuplicado_RetornaConflict()
    {
        var client = CreateClient();

        await client.PostAsJsonAsync("/api/estudiantes", new
        {
            codigo = "UNICO01",
            nombres = "Sara",
            apellidos = "Núñez",
            correo = "duplicado@uni.edu",
            carrera = "Arte"
        });

        var response = await client.PostAsJsonAsync("/api/estudiantes", new
        {
            codigo = "UNICO02",
            nombres = "Sara2",
            apellidos = "Núñez2",
            correo = "duplicado@uni.edu",
            carrera = "Arte"
        });
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Crear_EstudianteDatosInvalidos_RetornaBadRequest()
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/estudiantes", new
        {
            codigo = "",
            nombres = "",
            apellidos = "",
            correo = "no-es-un-correo",
            carrera = ""
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private record EstudianteResponse(int Id, string Codigo, string Nombres, string Apellidos, string Correo, string Carrera);
}
