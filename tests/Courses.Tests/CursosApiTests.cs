using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Courses.Api.Data;
using Testcontainers.PostgreSql;
using Xunit;

namespace Courses.Tests.Integration;

[Trait("Category", "Integration")]
public class CursosApiTests : IAsyncLifetime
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

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CoursesDbContext>();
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
    public async Task Listar_Cursos_RetornaOk()
    {
        var client = CreateClient();
        var response = await client.GetAsync("/api/cursos");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Crear_Curso_RetornaCreated()
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/cursos", new
        {
            codigo = "CS101",
            nombre = "Introducción a la Programación",
            creditos = 4,
            docente = "Dr. Juan Medina"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Consultar_CursoExistente_RetornaOk()
    {
        var client = CreateClient();

        var created = await client.PostAsJsonAsync("/api/cursos", new
        {
            codigo = "CS102",
            nombre = "Estructuras de Datos",
            creditos = 3,
            docente = "Dra. Elena Torres"
        });
        created.EnsureSuccessStatusCode();
        var dto = await created.Content.ReadFromJsonAsync<CursoResponse>();

        var response = await client.GetAsync($"/api/cursos/{dto!.Id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Actualizar_Curso_RetornaNoContent()
    {
        var client = CreateClient();

        var created = await client.PostAsJsonAsync("/api/cursos", new
        {
            codigo = "MAT201",
            nombre = "Cálculo I",
            creditos = 5,
            docente = "Prof. Roberto Flores"
        });
        created.EnsureSuccessStatusCode();
        var dto = await created.Content.ReadFromJsonAsync<CursoResponse>();

        var update = await client.PutAsJsonAsync($"/api/cursos/{dto!.Id}", new
        {
            codigo = "MAT201",
            nombre = "Cálculo Diferencial",
            creditos = 5,
            docente = "Prof. Roberto Flores"
        });
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
    }

    [Fact]
    public async Task Eliminar_Curso_RetornaNoContent()
    {
        var client = CreateClient();

        var created = await client.PostAsJsonAsync("/api/cursos", new
        {
            codigo = "FIS301",
            nombre = "Física General",
            creditos = 4,
            docente = "Dr. Andrés Castro"
        });
        created.EnsureSuccessStatusCode();
        var dto = await created.Content.ReadFromJsonAsync<CursoResponse>();

        var delete = await client.DeleteAsync($"/api/cursos/{dto!.Id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
    }

    // ─── Error cases ──────────────────────────────────────────────────────────

    [Fact]
    public async Task Consultar_CursoInexistente_RetornaNotFound()
    {
        var client = CreateClient();
        var response = await client.GetAsync("/api/cursos/99999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Crear_CursoCodigoDuplicado_RetornaConflict()
    {
        var client = CreateClient();

        await client.PostAsJsonAsync("/api/cursos", new
        {
            codigo = "DUP101",
            nombre = "Álgebra Lineal",
            creditos = 3,
            docente = "Prof. Ana Ruiz"
        });

        var response = await client.PostAsJsonAsync("/api/cursos", new
        {
            codigo = "DUP101",
            nombre = "Otro Curso",
            creditos = 2,
            docente = "Otro Docente"
        });
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Crear_CursoDatosInvalidos_RetornaBadRequest()
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/cursos", new
        {
            codigo = "",
            nombre = "",
            creditos = 0, // fuera de rango [1-30]
            docente = ""
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Crear_CursoCreditosFueraDeRango_RetornaBadRequest()
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/cursos", new
        {
            codigo = "BAD001",
            nombre = "Curso Inválido",
            creditos = 100,
            docente = "Docente"
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private record CursoResponse(int Id, string Codigo, string Nombre, int Creditos, string Docente);
}
