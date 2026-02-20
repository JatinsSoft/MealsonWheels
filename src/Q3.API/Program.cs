using FluentValidation.AspNetCore;

using Hangfire;
using Hangfire.Dashboard;

using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;

using NLog;
using NLog.Web;

using WC.API.ActionFilters;
using WC.API.DI;
using WC.API.Middleware;
using WC.Scheduler.Extensions;
using WC.Scheduler.JobHost;
using WC.Shared.CommonHelper;
using WC.Shared.Config;


var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Debug("init main");

try
{
    var builder = WebApplication.CreateBuilder(args);
    ConfigurationOptions config = builder.Configuration.Get<ConfigurationOptions>() ?? new ConfigurationOptions();    

    builder.Services.AddCors(o => o.AddPolicy("MyPolicy", builder =>
    {
        builder.WithOrigins(config.CorsAllowedOrigins.AllowedDomains.Split(','))
         .SetIsOriginAllowedToAllowWildcardSubdomains()
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials()
        .WithExposedHeaders(config.CorsAllowedOrigins.AllowedHeaders.Split(','));
    }));
    
    builder.Services.AddControllers(options => options.Filters.Add(new ModelStateFilter())).AddNewtonsoftJson();

    builder.Services.AddMemoryCache();
    builder.Services.AddFluentValidationAutoValidation();
    builder.Services.AddFluentValidationClientsideAdapters();
    builder.Services.Configure<SchedulerSettings>(builder.Configuration.GetSection("SchedulerSettings"));

    DependancyInjector.UseAppSettingsToFetchSensitiveInformation(builder.Services, config);
    DependancyInjector.RegisterServices(builder.Services, config);
    
    builder.Services.AddSingleton(config);

    builder.Logging.ClearProviders();
    builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
    builder.Host.UseNLog();

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.MapType<TimeSpan>(() => new OpenApiSchema
        {
            Type = "string",
            Example = new OpenApiString("00:00:00")
        });
    });

    
    // Hangfire setup
    builder.Services.AddHangfire(x =>
        x.UseSqlServerStorage((MethodHelper.Unzip(config.ConnectionStrings.DatabaseConnection))));
    builder.Services.AddHangfireServer(options =>
    {
        options.Queues = new[] { "default", "employee-sync", "job-sync", "onetime", "timesheet", "rolesync", "autoarchive", "jobsyncfailure" };
        options.WorkerCount = 5; // or tweak as needed
    });
    // Register jobs
    builder.Services.AddSchedulerJobs();

    var app = builder.Build();

    app.MapGet("/healthcheck", () => Results.Ok(new
    {
        status = "Healthy",
        time = DateTime.Now
    }));

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseMiddleware<SecurityHeadersMiddleware>();
    app.UseMiddleware<ExceptionMiddleware>();
    app.UseMiddleware<DomainValidationMiddleware>();
    app.UseMiddleware<DecodeUrlMiddleware>();
    app.UseMiddleware<RequestLoggingMiddleware>();

    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = new[] { new HangFireAuthorizationFilter() },
    });
    app.UseAuthorization();
    app.UseCors("MyPolicy");
    app.UseMiddleware<AuthorizationMiddleware>();
    app.MapControllers();
    

    // ✅ ensure recurring jobs register AFTER Hangfire starts
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        logger.Info("Registering background jobs based on config flags on app start");
        using var scope = app.Services.CreateScope();
        var provider = scope.ServiceProvider;
        provider.ConfigureRecurringJobs();
    });


    await app.RunAsync();
}
catch (Exception ex)
{
    logger.Error(ex, $"Stopped program because of exception: {ex.Message}");
    throw;
}
finally
{
    LogManager.Shutdown();
}
