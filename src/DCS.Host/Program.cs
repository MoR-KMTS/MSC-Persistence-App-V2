using System.Text.Json.Serialization;
using DCS.Application;
using DCS.Host.Endpoints;
using DCS.Host.Persistence;
using DCS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Server=(localdb)\\MSSQLLocalDB;Database=MscPersistence;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

// One physical DbContext; the interface is forwarded to the same scoped instance.
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IMscDbContext>(sp => sp.GetRequiredService<AppDbContext>());

builder.Services.AddApplication();

// Accept/emit enums (SnagClass "A"/"B", etc.) as strings over the wire.
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

// Create the schema and idempotently seed the singleton MSC workflow on startup.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.EnsureCreatedAsync();
    await MscSeeder.SeedAsync(context);
}

// Serve the interaction UI (wwwroot/index.html) at the site root.
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapWorkflowEndpoints();
app.MapSnagEndpoints();

app.Run();

// Exposed for integration testing.
public partial class Program;
