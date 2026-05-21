using PatientManagement.API.Endpoints;
using PatientManagement.Application;
using PatientManagement.Infrastructure;
using PatientManagement.Infrastructure.Persistence;
using PatientManagement.Infrastructure.Persistence.Seeders;

var builder = WebApplication.CreateBuilder(args);

// ── Services ──────────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "Patient Management API",
        Version     = "v1",
        Description = "Minimal API for searching patient records (Clean Architecture + SQLite)"
    });
});

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// ── Build ─────────────────────────────────────────────────────────────────────
var app = builder.Build();

// ── Seed database ─────────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbSeeder.SeedAsync(db);
}

// ── Middleware ────────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Patient Management API v1"));
}

app.UseHttpsRedirection();

// ── Endpoints ─────────────────────────────────────────────────────────────────
app.MapPatientEndpoints();

app.Run();
