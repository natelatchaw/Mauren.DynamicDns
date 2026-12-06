using Mauren.DynamicDns.Host.Jobs;
using Mauren.DynamicDns.Host.Shims;
using Mauren.DynamicDns.Infrastructure;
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
    public static Task Main(String[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Services.ConfigureServices(builder.Configuration);

        WebApplication application = builder.Build();

        application.Configure(application.Environment);

        return application.RunAsync();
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
        // Allow short environment variable names such as ROUTE53__ZONE_ID
        configuration.AddShortEnvironmentVariables();

        // Add Dynamic DNS infrastructure
        services.AddDynamicDnsInfrastructure(configuration, options =>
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
    }
}