using DSW_3P_PR03.Repositories;
using DSW_3P_PR03.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using DSW_3P_PR03.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Ingresa el token JWT recibido en /api/auth/login."
        };

        foreach (var (route, pathItem) in document.Paths!)
        {
            if (route.Equals("/api/auth/login", StringComparison.OrdinalIgnoreCase))
                continue;

            foreach (var operation in pathItem.Operations!.Values)
            {
                var requirement = new OpenApiSecurityRequirement();
                requirement.Add(
                    new OpenApiSecuritySchemeReference("Bearer", document, null),
                    new List<string>());
                operation.Security ??= new List<OpenApiSecurityRequirement>();
                operation.Security.Add(requirement);
            }
        }

        return Task.CompletedTask;
    });
});

var jwtSection = builder.Configuration.GetSection("Jwt");
var encodedKey = jwtSection["Key"];
if (string.IsNullOrWhiteSpace(encodedKey))
{
    throw new InvalidOperationException(
        "Falta Jwt:Key. Configúrala con dotnet user-secrets; consulta CONFIGURACION_LOCAL.md.");
}

byte[] signingKey;
try
{
    signingKey = Convert.FromBase64String(encodedKey);
}
catch (FormatException ex)
{
    throw new InvalidOperationException("Jwt:Key debe ser una clave codificada en Base64.", ex);
}

if (signingKey.Length < 32)
    throw new InvalidOperationException("Jwt:Key debe contener al menos 32 bytes.");

var issuer = jwtSection["Issuer"] ?? throw new InvalidOperationException("Falta Jwt:Issuer.");
var audience = jwtSection["Audience"] ?? throw new InvalidOperationException("Falta Jwt:Audience.");
var expirationMinutes = jwtSection.GetValue<int?>("ExpirationMinutes") ?? 60;
if (expirationMinutes <= 0)
    throw new InvalidOperationException("Jwt:ExpirationMinutes debe ser mayor que cero.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(signingKey)
        };
    });

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];
if (allowedOrigins.Length == 0)
    throw new InvalidOperationException("Configura al menos un origen en Cors:AllowedOrigins.");

builder.Services.AddCors(options =>
{
    options.AddPolicy("CharacterHubClient", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddAuthorization();
builder.Services.AddScoped<IPersonajeRepository, PersonajeSqlRepository>();
builder.Services.AddScoped<IPersonajeService, PersonajeService>();


var connectionString =
    builder.Configuration.GetConnectionString("SqlServerConnection")
    ?? throw new InvalidOperationException("Falta la cadena de conexión.");

builder.Services.AddDbContext<PersonajesDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "CharacterHub API v1"));
}

app.UseHttpsRedirection();
app.UseCors("CharacterHubClient");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();