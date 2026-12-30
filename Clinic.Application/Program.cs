using Clinics.Branches.Infrastructure;
using Clinics.Branches.Presentation;
using Clinics.Branches.Presentation.Clinics;
using Clinics.Identity.Infrastructure;
using Clinics.Identity.Presentation.Auth;
using Clinics.Identity.Presentation;

using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, config) => config
    .WriteTo.Console()
    .WriteTo.File("logs/clinics-.txt", rollingInterval: RollingInterval.Day));

var connectionString = builder.Configuration.GetConnectionString("ClinicsDb")
    ?? throw new InvalidOperationException("Connection string 'ClinicsDb' was not found.");

builder.Services.AddBranchesInfrastructure(connectionString);
builder.Services.AddIdentityInfrastructure(connectionString, builder.Configuration);
builder.Services.AddBranchesPresentation();

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddIdentityPresentation();

var app = builder.Build();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapHealthChecks("/health/live");
app.MapBranchesEndpoints();
app.MapAuthEndpoints();

app.Run();