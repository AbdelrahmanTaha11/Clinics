using Clinics.Branches.Infrastructure;
using Clinics.Branches.Presentation;
using Clinics.Branches.Presentation.Clinics;
using Clinics.Identity.Infrastructure;
using Clinics.Identity.Presentation;
using Clinics.Identity.Presentation.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Clinics.Appointments.Infrastructure;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, config) => config
    .WriteTo.Console()
    .WriteTo.File("logs/clinics-.txt", rollingInterval: RollingInterval.Day));

var connectionString = builder.Configuration.GetConnectionString("ClinicsDb")
    ?? throw new InvalidOperationException("Connection string 'ClinicsDb' was not found.");

builder.Services.AddBranchesInfrastructure(connectionString);
builder.Services.AddIdentityInfrastructure(connectionString, builder.Configuration);
builder.Services.AddAppointmentsInfrastructure(connectionString);
builder.Services.AddBranchesPresentation();

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddIdentityPresentation();

var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtSecretKey = jwtSection["SecretKey"]
    ?? throw new InvalidOperationException("JWT SecretKey is not configured.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health/live");
app.MapBranchesEndpoints();
app.MapAuthEndpoints();

app.Run();