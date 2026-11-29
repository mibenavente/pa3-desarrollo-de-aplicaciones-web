using Microsoft.EntityFrameworkCore;
using Students.Api.Data;
using Students.Api.Repositories;
using Students.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// EF Core + PostgreSQL
builder.Services.AddDbContext<StudentsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IEstudianteRepository, EstudianteRepository>();
builder.Services.AddScoped<IEstudianteService, EstudianteService>();

builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

// Ensure target database exists and apply migrations automatically at startup
PostgresDatabaseInitializer.EnsureDatabaseExists(builder.Configuration.GetConnectionString("Default"));
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StudentsDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/openapi/v1.json", "Students API v1"));
}

app.UseExceptionHandler();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Make Program partial for WebApplicationFactory in tests
public partial class Program { }
