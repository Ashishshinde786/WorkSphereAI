
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using WorkSphere.API.ExceptionHandlers;
using WorkSphere.Application;
using WorkSphere.Infrastructure;
using WorkSphere.Infrastructure.Authentication;
using WorkSphere.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure Swagger.
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your JWT access token."
        });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecuritySchemeReference(
                    "Bearer", document),
                new List<string>()
            }
        });
});

// Register global exception handling.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Register Application services.
builder.Services.AddApplication();

// Register Infrastructure services.
builder.Services.AddInfrastructure(builder.Configuration);

// Register JWT Bearer authentication.
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer();

// Configure JWT Bearer token validation.
builder.Services
    .AddOptions<JwtBearerOptions>(
        JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtSettings>>(
        (options, jwtOptions) =>
        {
            var jwtSettings = jwtOptions.Value;

            options.RequireHttpsMetadata = true;
            options.SaveToken = false;
            options.IncludeErrorDetails =
                builder.Environment.IsDevelopment();

            options.TokenValidationParameters =
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,

                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,

                    ValidateLifetime = true,
                    RequireExpirationTime = true,

                    RequireSignedTokens = true,
                    ValidateIssuerSigningKey = true,

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Convert.FromBase64String(jwtSettings.Key)),

                    ValidAlgorithms =
                        new[] { SecurityAlgorithms.HmacSha512 },

                    ClockSkew = TimeSpan.FromSeconds(30)
                };
        });

// Register authorization services.
builder.Services.AddAuthorization();

var app = builder.Build();

// Seed predefined Identity roles and development accounts.
await using (var scope = app.Services.CreateAsyncScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

    await IdentityRoleSeeder.SeedAsync(roleManager);

    // Seed administrator and test accounts only in Development.
    if (app.Environment.IsDevelopment())
    {
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        await IdentityAdminSeeder.SeedAsync(
            userManager,
            app.Configuration);

        // Seed non-admin accounts for RBAC testing.
        await IdentityTestUserSeeder.SeedAsync(
            userManager,
            app.Configuration);
    }
}

// Enable global exception handling.
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Authenticate incoming requests.
app.UseAuthentication();

// Authorize authenticated users.
app.UseAuthorization();

app.MapControllers();

app.Run();
