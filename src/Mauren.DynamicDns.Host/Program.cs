using Mauren.DynamicDns.Core.Compliance;
using Mauren.DynamicDns.Host.Components;
using Mauren.DynamicDns.Host.Jobs;
using Mauren.DynamicDns.Host.Shims;
using Mauren.DynamicDns.Infrastructure;
using Mauren.DynamicDns.Infrastructure.Persistence;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Compliance.Classification;
using Microsoft.Extensions.Compliance.Redaction;
using Microsoft.Extensions.Options;
using Quartz;

namespace Mauren.DynamicDns.Host;

/// <summary>
///     The application entry point.
/// </summary>
public static class Program
{
    /// <summary>
    ///     Builds and runs the web application.
    /// </summary>
    /// <param name="args">The command-line arguments.</param>
    public static async Task Main(String[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Services.ConfigureServices(builder.Configuration);

        builder.Logging.EnableRedaction();
        builder.Services.AddRedaction(redaction =>
        {
            redaction.SetRedactor<ErasingRedactor>(new DataClassificationSet(DataTaxonomy.Secret));
        });

        WebApplication application = builder.Build();

        application.Configure(application.Environment);

        await application.Services.InitializePersistenceAsync();

        await application.RunAsync();
    }
}

/// <summary>
///     Service and pipeline configuration extensions used by the host.
/// </summary>
public static class ProgramExtensions
{
    /// <summary>
    ///     Register application services in the provided <paramref name="services" />.
    /// </summary>
    /// <param name="services">
    ///     The <see cref="IServiceCollection" /> to register services in.
    /// </param>
    /// <param name="configuration">
    ///     The application's <see cref="IConfiguration" /> provider.
    /// </param>
    public static void ConfigureServices(this IServiceCollection services, IConfigurationManager configuration)
    {
        // Add Razor Components services
        services.AddRazorComponents();

        // Allow short environment variable names such as ROUTE53__ZONE_ID
        configuration.AddShortEnvironmentVariables();

        // Configure Data Protection, persisting keys to a configured directory when provided (e.g. in containers)
        IDataProtectionBuilder dataProtection = services.AddDataProtection()
            .SetApplicationName("Mauren.DynamicDns");

        String? keyRingPath = configuration["DataProtection:KeyRingPath"];
        if (!String.IsNullOrWhiteSpace(keyRingPath))
        {
            DirectoryInfo keyRingDirectory = Directory.CreateDirectory(keyRingPath);
            dataProtection.PersistKeysToFileSystem(keyRingDirectory);
        }

        // Add application services
        services.AddApplicationServices();

        // Add infrastructure services
        services.AddInfrastructureServices(configuration, options =>
        {
            options.DnsProvider = DnsProvider.Route53;
            options.PublicIpProvider = PublicIpProvider.Ipify;
        });

        // Add Dynamic DNS configuration options
        services.AddOptions<DynamicDnsOptions>()
            .Bind(configuration.GetSection(DynamicDnsOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Add Quartz
        services.AddQuartz(configuration, builder =>
        {
            if (!configuration.GetValue<Boolean>("DynamicDns:EnableBackgroundSync")) return;

            builder.ScheduleJob(
                (provider, trigger) =>
                {
                    DynamicDnsOptions options = provider.GetRequiredService<IOptions<DynamicDnsOptions>>().Value;
                    trigger
                        .WithIdentity("UpdateDnsRecord", "Core")
                        .WithCronSchedule(options.Schedule);
                },
                (IServiceProvider provider, IJobConfigurator<UpdateDnsRecordJob> job) =>
                {
                    job
                        .WithIdentity("UpdateDnsRecord", "Core")
                        .DisallowConcurrentExecution();
                });
        });
        // Add Quartz hosted service
        services.AddQuartzHostedService(options => { options.WaitForJobsToComplete = true; });
    }

    /// <summary>
    ///     Configure the application request processing pipeline.
    /// </summary>
    /// <param name="application">
    ///     The application host.
    /// </param>
    /// <param name="environment">
    ///     The application's <see cref="IWebHostEnvironment" />.
    /// </param>
    public static void Configure(this IApplicationBuilder application, IWebHostEnvironment environment)
    {
        // Use HTTPS Redirection
        application.UseHttpsRedirection();

        // Use Routing
        application.UseRouting();

        // Use Antiforgery
        application.UseAntiforgery();

        // Map Razor Pages
        application.UseEndpoints((IEndpointRouteBuilder builder) =>
        {
            // Map static assets
            builder.MapStaticAssets();

            // Redirect root to configured default path
            builder.MapGet("/", () =>
                Results.Redirect(Routes.Providers.Root));

            // Map Razor Components
            builder.MapRazorComponents<App>();
        });
    }
}
