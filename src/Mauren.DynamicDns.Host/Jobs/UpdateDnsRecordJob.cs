using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Features.Domains;
using Quartz;

namespace Mauren.DynamicDns.Host.Jobs;

/// <summary>
///     A Quartz job that dispatches <see cref="SyncDnsRecordsCommand" /> to synchronize all configured DNS records
///     with the host's current public IP address.
/// </summary>
public class UpdateDnsRecordJob : IJob
{
    public const String DomainIdKey = "DomainId";

    /// <summary>
    ///     The CQRS dispatcher used to invoke <see cref="SyncDnsRecordsCommand" />.
    /// </summary>
    private readonly IDispatcher _dispatcher;

    /// <summary>
    ///     The logger used for job execution diagnostics.
    /// </summary>
    private readonly ILogger<UpdateDnsRecordJob> _logger;

    /// <summary>
    ///     Initializes a new instance of the <see cref="UpdateDnsRecordJob" /> class.
    /// </summary>
    /// <param name="logger">The logger used for diagnostics.</param>
    /// <param name="dispatcher">The CQRS dispatcher used to run the DNS sync command.</param>
    public UpdateDnsRecordJob(ILogger<UpdateDnsRecordJob> logger, IDispatcher dispatcher)
    {
        _logger = logger;
        _dispatcher = dispatcher;
    }

    /// <summary>
    ///     Dispatches <see cref="SyncDnsRecordsCommand" /> to synchronize all persisted domains.
    /// </summary>
    /// <param name="context">The Quartz execution context for this run.</param>
    /// <param name="cancellationToken">A token used to cancel the run, for example on application shutdown.</param>
    /// <returns>A <see cref="ValueTask" /> representing the asynchronous job execution.</returns>
    async ValueTask IJob.Execute(IJobExecutionContext context, CancellationToken cancellationToken)
    {
        if (!TryGetDomainId(context.MergedJobDataMap, out Guid domainId))
        {
            _logger.Log(LogLevel.Error, "DNS sync failed: Unknown domain id for key '{Key}'", DomainIdKey);
            return;
        }

        SyncDomainDnsRecordCommand command = new(domainId);
        Result result = await _dispatcher
            .DispatchAsync(command, cancellationToken)
            .ConfigureAwait(false);

        if (result.IsFailure)
        {
            _logger.LogError("DNS sync failed for {DomainId} ({Code}): {Message}", domainId, result.Error?.Code,
                result.Error?.Message);
        }
    }

    private static Boolean TryGetDomainId(JobDataMap dataMap, out Guid domainId)
    {
        if (dataMap.TryGetValue(DomainIdKey, out Object? value))
        {
            switch (value)
            {
                case Guid guid when guid != Guid.Empty:
                    domainId = guid;
                    return true;
                case String text when Guid.TryParse(text, out Guid parsed) && parsed != Guid.Empty:
                    domainId = parsed;
                    return true;
            }
        }

        domainId = Guid.Empty;
        return false;
    }
}
