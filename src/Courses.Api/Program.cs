using Courses.Api.Data;
using Courses.Api.Repositories;
using Courses.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// EF Core + PostgreSQL
builder.Services.AddDbContext<CoursesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<ICursoRepository, CursoRepository>();
builder.Services.AddScoped<ICursoService, CursoService>();

builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

// Ensure target database exists and apply migrations automatically at startup
PostgresDatabaseInitializer.EnsureDatabaseExists(builder.Configuration.GetConnectionString("Default"));
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CoursesDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/openapi/v1.json", "Courses API v1"));
}

app.UseExceptionHandler();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Make Program partial for WebApplicationFactory in tests
public partial class Program { }
