using System.Net;
using Mauren.DynamicDns.Core;
using Microsoft.Extensions.Options;
using Quartz;

namespace Mauren.DynamicDns.Host.Jobs;

/// <summary>
///     A Quartz job that looks up the host's public IP address and, when it differs from the configured DNS record,
///     updates the record through the configured <see cref="IDnsProvider" />.
/// </summary>
public class UpdateDnsRecordJob : IJob
{
    /// <summary>
    ///     The provider used to read and update the DNS record.
    /// </summary>
    private readonly IDnsProvider _dnsProvider;

    /// <summary>
    ///     The logger used for job execution diagnostics.
    /// </summary>
    private readonly ILogger<UpdateDnsRecordJob> _logger;

    /// <summary>
    ///     The configured domain name and schedule options.
    /// </summary>
    private readonly IOptions<DynamicDnsOptions> _options;

    /// <summary>
    ///     The provider used to discover the host's current public IP address.
    /// </summary>
    private readonly IPublicIpProvider _publicIpProvider;

    /// <summary>
    ///     Initializes a new instance of the <see cref="UpdateDnsRecordJob" /> class.
    /// </summary>
    /// <param name="logger">The logger used for diagnostics.</param>
    /// <param name="dnsProvider">The provider that reads and updates the DNS record.</param>
    /// <param name="publicIpProvider">The provider that discovers the host's public IP address.</param>
    /// <param name="options">The record name and schedule settings.</param>
    public UpdateDnsRecordJob(ILogger<UpdateDnsRecordJob> logger, IDnsProvider dnsProvider,
        IPublicIpProvider publicIpProvider, IOptions<DynamicDnsOptions> options)
    {
        _logger = logger;
        _dnsProvider = dnsProvider;
        _publicIpProvider = publicIpProvider;
        _options = options;
    }

    /// <summary>
    ///     Compares the current public IP with the DNS record and updates the record when they differ
    ///     (or when the record does not exist yet).
    /// </summary>
    /// <param name="context">The Quartz execution context for this run.</param>
    /// <param name="cancellationToken">A token used to cancel the run, for example on application shutdown.</param>
    /// <returns>A <see cref="ValueTask" /> representing the asynchronous job execution.</returns>
    public async ValueTask Execute(IJobExecutionContext context,
        CancellationToken cancellationToken = new())
    {
        // Get the domain name to update from configuration options
        String domainName = _options.Value.DomainName;

        // Initialize variable for current IP address
        IPAddress currentAddress;
        try
        {
            // Get the current public IP address
            currentAddress = await _publicIpProvider.GetPublicIpAsync(cancellationToken);

            if (_logger.IsEnabled(LogLevel.Information))
                _logger.Log(LogLevel.Information, "Determined current public IP address to be {Address}",
                    currentAddress);
        }
        catch (Exception exception)
        {
            if (_logger.IsEnabled(LogLevel.Error))
                _logger.Log(LogLevel.Error, exception, "Error getting current public IP address");
            return;
        }

        IPAddress? existingAddress;
        try
        {
            // Get the existing public IP address from the DNS provider
            existingAddress =
                await _dnsProvider.GetCurrentRecordIpAsync(domainName, currentAddress.AddressFamily, cancellationToken);
        }
        catch (Exception exception)
        {
            if (_logger.IsEnabled(LogLevel.Error))
                _logger.Log(LogLevel.Error, exception, "Error getting current DNS record IP address");
            return;
        }

        try
        {
            if (currentAddress.Equals(existingAddress))
            {
                if (_logger.IsEnabled(LogLevel.Information))
                    _logger.Log(LogLevel.Information, "IP address for {Domain} matches {Address}", domainName,
                        currentAddress);
            }
            else
            {
                if (_logger.IsEnabled(LogLevel.Information))
                    _logger.Log(LogLevel.Information, "IP address for {Domain} does not match {Address}", domainName,
                        currentAddress);

                await _dnsProvider.UpdateRecordIpAsync(domainName, currentAddress, cancellationToken);

                if (_logger.IsEnabled(LogLevel.Information))
                    _logger.Log(LogLevel.Information, "IP address for {Domain} updated to {Address}", domainName,
                        currentAddress);
            }

            if (_logger.IsEnabled(LogLevel.Information))
                _logger.Log(LogLevel.Information, "Job completed for {Domain}", domainName);
        }
        catch (Exception exception)
        {
            if (_logger.IsEnabled(LogLevel.Error))
                _logger.Log(LogLevel.Error, exception, "Error updating DNS record");
        }
    }
}