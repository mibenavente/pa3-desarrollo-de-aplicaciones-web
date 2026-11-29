using Microsoft.EntityFrameworkCore;
using Students.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// EF Core + PostgreSQL
builder.Services.AddDbContext<StudentsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

// Apply migrations automatically at startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StudentsDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Swagger UI via scalar (built-in .NET 10) or redirect
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/openapi/v1.json", "Students API v1"));
}

app.UseAuthorization();
app.MapControllers();

app.Run();

// Make Program partial for WebApplicationFactory in tests
public partial class Program { }
