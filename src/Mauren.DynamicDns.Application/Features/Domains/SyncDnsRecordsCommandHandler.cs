using System.Net;
using Mauren.DynamicDns.Application.Abstractions.Dns;
using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Core.Entities;
using Microsoft.Extensions.Logging;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Handles <see cref="SyncDnsRecordsCommand" /> by resolving the host's public IP and updating any out-of-date
///     persisted DNS records.
/// </summary>
internal sealed class SyncDnsRecordsCommandHandler : ICommandHandler<SyncDnsRecordsCommand>
{
    /// <summary>
    ///     The factory used to resolve <see cref="IDnsProvider" /> implementations by provider type.
    /// </summary>
    private readonly IDnsProviderFactory _dnsProviderFactory;

    /// <summary>
    ///     The repository used to load persisted domains with their provider accounts.
    /// </summary>
    private readonly IDomainRepository _domainRepository;

    /// <summary>
    ///     The logger used to record per-domain sync errors.
    /// </summary>
    private readonly ILogger<SyncDnsRecordsCommandHandler> _logger;

    /// <summary>
    ///     The provider used to discover the host's current public IP address.
    /// </summary>
    private readonly IPublicIpProvider _publicIpProvider;

    /// <summary>
    ///     Initializes a new instance of the <see cref="SyncDnsRecordsCommandHandler" /> class.
    /// </summary>
    /// <param name="logger">The logger used to record per-domain sync errors.</param>
    /// <param name="publicIpProvider">The provider used to discover the host's public IP address.</param>
    /// <param name="domainRepository">The repository used to load persisted domains and accounts.</param>
    /// <param name="dnsProviderFactory">The factory used to resolve DNS providers by type.</param>
    public SyncDnsRecordsCommandHandler(ILogger<SyncDnsRecordsCommandHandler> logger,
        IPublicIpProvider publicIpProvider, IDomainRepository domainRepository,
        IDnsProviderFactory dnsProviderFactory)
    {
        _logger = logger;
        _publicIpProvider = publicIpProvider;
        _domainRepository = domainRepository;
        _dnsProviderFactory = dnsProviderFactory;
    }

    /// <inheritdoc />
    async Task<Result> ICommandHandler<SyncDnsRecordsCommand>.HandleAsync(SyncDnsRecordsCommand command,
        CancellationToken cancellationToken)
    {
        IPAddress currentAddress = await _publicIpProvider
            .GetPublicIpAsync(cancellationToken)
            .ConfigureAwait(false);
        IReadOnlyCollection<Domain> domains = await _domainRepository
            .GetAllWithAccountsAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (Domain domain in domains)
        {
            if (domain.Account is null)
            {
                continue;
            }

            try
            {
                IDnsProvider dnsProvider = _dnsProviderFactory.GetProvider(domain.Account.ProviderType);
                DnsRecordContext recordContext = new(domain.Name, domain.ZoneId, domain.Account.Credential);

                IPAddress? existingAddress = await dnsProvider
                    .GetCurrentRecordIpAsync(
                        recordContext,
                        currentAddress.AddressFamily,
                        cancellationToken)
                    .ConfigureAwait(false);

                if (!currentAddress.Equals(existingAddress))
                {
                    await dnsProvider
                        .UpdateRecordIpAsync(recordContext, currentAddress, cancellationToken)
                        .ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                if (_logger.IsEnabled(LogLevel.Error))
                {
                    _logger.Log(LogLevel.Error, exception, "Failed to sync DNS record for {Domain}", domain.Name);
                }
            }
        }

        return Result.Success();
    }
}
