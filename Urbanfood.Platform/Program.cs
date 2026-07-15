using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;
using Urbanfood.Platform.Logistics.Application.CommandServices;
using Urbanfood.Platform.Logistics.Application.Internal.CommandServices;
using Urbanfood.Platform.Logistics.Application.Internal.QueryServices;
using Urbanfood.Platform.Logistics.Application.QueryServices;
using Urbanfood.Platform.Logistics.Domain.Repositories;
using Urbanfood.Platform.Logistics.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Urbanfood.Platform.Logistics.Resources;
using Urbanfood.Platform.Shared.Domain.Repositories;
using Urbanfood.Platform.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using Urbanfood.Platform.Shared.Infrastructure.Mediator.Cortex.Configuration;
using Urbanfood.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Urbanfood.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Urbanfood.Platform.Shared.Infrastructure.Pipeline.Middleware.Extensions;
using Urbanfood.Platform.Shared.Interfaces.Rest.ProblemDetails;
using Urbanfood.Platform.Shared.Resources;
using Urbanfood.Platform.Shared.Resources.Errors;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add services to the container.

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization();

// Add ProblemDetails services
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionStringTemplate = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionStringTemplate))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    var connectionString = Environment.ExpandEnvironmentVariables(connectionStringTemplate);
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .EnableDetailedErrors();

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// Explicitly register IStringLocalizer for ErrorMessages and Commons
builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services
    .AddSingleton<IStringLocalizer<CommonMessages>,
        StringLocalizer<CommonMessages>>(); // Corrected from Common to Commons
builder.Services
    .AddSingleton<IStringLocalizer<RiderMessages>,
        StringLocalizer<RiderMessages>>(); // Added for ProfilesMessages

// Register the custom ProblemDetailsFactory
builder.Services.AddSingleton<ProblemDetailsFactory>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "Urbanfood.Platform",
            Version = "v1",
            Description = "Urbanfood.Platform API",
            TermsOfService = new Uri("https://urbanfood.com/tos"),
            Contact = new OpenApiContact
            {
                Name = "Urbanfood Studios",
                Email = "contact@urbanfood.com"
            },
            License = new OpenApiLicense
            {
                Name = "Apache 2.0",
                Url = new Uri("https://www.apache.org/licenses/LICENSE-2.0.html")
            }
        });
});


// Dependency Injection

// Shared Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Logistics Bounded Context
builder.Services.AddScoped<IRiderRepository, RiderRepository>();
builder.Services.AddScoped<IRiderCommandService, RiderCommandService>();
builder.Services.AddScoped<IRiderQueryService, RiderQueryServices>();


// Mediator Configuration

// Add Mediator Injection Configuration
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));

// Add Cortex Mediator for Event Handling
builder.Services.AddCortexMediator(
    [typeof(Program)]);

var app = builder.Build();

// Apply pending migrations on startup (safe to call even when schema is up to date)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
}


// Configure the HTTP request pipeline.
app.UseGlobalExceptionHandler();

var supportedCultures = new[] { "en", "es" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();