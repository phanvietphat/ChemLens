using System.Text;
using ChemLens.API.Authorization;
using ChemLens.API.Infrastructure;
using ChemLens.API.Middleware;
using ChemLens.BLL.Infrastructure;
using ChemLens.BLL.Mapping;
using ChemLens.BLL.Services;
using ChemLens.BLL.Validators;
using ChemLens.DAL;
using ChemLens.DAL.Repositories;
using FluentValidation;
using FluentValidation.AspNetCore;
using Hangfire;
using Hangfire.PostgreSql;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using StackExchange.Redis;
using ChemLens.Shared;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ChemLens API",
        Version = "v1",
        Description = "Visual bilingual chemistry learning API"
    });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("A database connection string is required.");
builder.Services.AddDbContext<ChemLensDbContext>(options =>
    options.UseNpgsql(connectionString));

var redisConnection = builder.Configuration["Redis:ConnectionString"];
IConnectionMultiplexer? redisMultiplexer = null;
if (!string.IsNullOrWhiteSpace(redisConnection))
{
    try
    {
        redisMultiplexer = await ConnectionMultiplexer.ConnectAsync(redisConnection);
        builder.Services.AddSingleton(redisMultiplexer);
        builder.Services.AddSingleton<IPermissionCache, RedisPermissionCache>();
    }
    catch
    {
        builder.Services.AddSingleton<IPermissionCache, InMemoryPermissionCache>();
    }
}
else
{
    builder.Services.AddSingleton<IPermissionCache, InMemoryPermissionCache>();
}

builder.Services.AddSingleton<IDomainEventPublisher, RabbitDomainEventPublisher>();
builder.Services.AddHostedService<RabbitDomainEventConsumer>();

var signingKey = builder.Configuration["Jwt:SigningKey"]
    ?? throw new InvalidOperationException("A JWT signing key is required.");
var issuer = builder.Configuration["Jwt:Issuer"] ?? "ChemLens";
var audience = builder.Configuration["Jwt:Audience"] ?? "ChemLens.Client";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            NameClaimType = "unique_name",
            RoleClaimType = "role"
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var subject = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var tokenVersionClaim = context.Principal?.FindFirst("token_version")?.Value;
                if (!long.TryParse(subject, out var userId) ||
                    !long.TryParse(tokenVersionClaim, out var tokenVersion))
                {
                    context.Fail("Invalid token.");
                    return;
                }

                var dbContext = context.HttpContext.RequestServices.GetRequiredService<ChemLensDbContext>();
                var currentTokenVersion = await dbContext.Users
                    .AsNoTracking()
                    .Where(user => user.Id == userId)
                    .Select(user => (long?)user.TokenVersion)
                    .FirstOrDefaultAsync(context.HttpContext.RequestAborted);
                if (currentTokenVersion != tokenVersion)
                    context.Fail("Token has been revoked.");
            }
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddSingleton<IAuthorizationHandler, PermissionRequirementHandler>();
var permissionPolicies = new[]
{
    Permissions.ContentReadPublished,
    Permissions.ContentReadDrafts,
    Permissions.ContentWrite,
    Permissions.ContentPublish,
    Permissions.ContentDelete,
    Permissions.QuizTakePractice,
    Permissions.QuizTakeOfficial,
    Permissions.ProgressReadOwn,
    Permissions.SurveySubmit,
    Permissions.AnalyticsViewPublic,
    Permissions.AnalyticsViewSkkn,
    Permissions.AnalyticsExportCsv,
    Permissions.UsersProvisionStudent,
    Permissions.UsersManageStaff,
    Permissions.PermissionsManage
};
builder.Services.AddAuthorization(options =>
{
    foreach (var permission in permissionPolicies)
    {
        options.AddPolicy(permission, policy => policy.RequirePermission(permission));
    }
});

var mapsterConfig = new TypeAdapterConfig();
ChemLensMappingProfile.Register(mapsterConfig);
builder.Services.AddSingleton(mapsterConfig);

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

builder.Services.AddSingleton<IJwtTokenIssuer>(
    new JwtTokenIssuer(issuer, audience, signingKey));
builder.Services.AddScoped<PermissionService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ProvisioningService>();
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<TopicService>();
builder.Services.AddScoped<EntryTypeDefinitionService>();
builder.Services.AddScoped<LessonService>();
builder.Services.AddScoped<KnowledgeEntryService>();
builder.Services.AddScoped<QuizService>();
builder.Services.AddScoped<SurveyService>();
builder.Services.AddScoped<AnalyticsService>();
builder.Services.AddScoped<AdminService>();
builder.Services.AddScoped<BatchService>();
builder.Services.AddScoped<TeachingManagementService>();
builder.Services.AddHttpClient<TranslationService>();
builder.Services.AddScoped<ILessonRepository, LessonRepository>();
builder.Services.AddScoped<IKnowledgeEntryRepository, KnowledgeEntryRepository>();
builder.Services.AddScoped<IQuizRepository, QuizRepository>();
builder.Services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();
builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBatchRepository, BatchRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<SkknRollupJobHandler>();
builder.Services.AddScoped<StaleGuestSessionCleanupJobHandler>();

if (!string.IsNullOrWhiteSpace(connectionString))
{
    try
    {
        builder.Services.AddHangfire(configuration => configuration
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(connectionString));
        builder.Services.AddHangfireServer();
    }
    catch
    {
        builder.Services.AddHangfire(configuration => configuration
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings());
    }
}

var frontendOrigins = builder.Configuration["Cors:AllowedOrigins"];
var configuredOrigins = frontendOrigins?
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("ChemLensFrontend", policy =>
    {
        policy
            .SetIsOriginAllowed(origin =>
                origin == "http://localhost:3000" ||
                origin == "http://127.0.0.1:3000" ||
                configuredOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase) ||
                origin.EndsWith(".vercel.app", StringComparison.OrdinalIgnoreCase))
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();
app.UseCors("ChemLensFrontend");
app.UseStaticFiles();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "ChemLens API v1");
    options.RoutePrefix = "swagger";
});
app.UseMiddleware<MaskedForbiddenMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

if (app.Services.GetService<IBackgroundJobClient>() is not null)
{
    app.UseHangfireDashboard("/hangfire");
    RecurringJob.AddOrUpdate<StaleGuestSessionCleanupJobHandler>(
        "chemlens-stale-sessions",
        handler => handler.RunAsync(DateTime.UtcNow.AddHours(-24), CancellationToken.None),
        Cron.Hourly);
    RecurringJob.AddOrUpdate<SkknRollupJobHandler>(
        "chemlens-skkn-rollup",
        handler => handler.RunAsync(CancellationToken.None),
        Cron.Daily);
}

app.Run();

public partial class Program;
