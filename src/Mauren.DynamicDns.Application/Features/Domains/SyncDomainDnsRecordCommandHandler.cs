using System.Net;
using Mauren.DynamicDns.Application.Abstractions.Dns;
using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Core.Entities;
using Microsoft.Extensions.Logging;

namespace Mauren.DynamicDns.Application.Features.Domains;

public class SyncDomainDnsRecordCommandHandler : ICommandHandler<SyncDomainDnsRecordCommand>
{
    private readonly IDnsProviderFactory _dnsProviderFactory;
    private readonly IDomainRepository _domainRepository;
    private readonly ILogger<SyncDomainDnsRecordCommandHandler> _logger;
    private readonly IPublicIpProvider _publicIpProvider;

    public SyncDomainDnsRecordCommandHandler(ILogger<SyncDomainDnsRecordCommandHandler> logger,
        IDnsProviderFactory dnsProviderFactory, IPublicIpProvider publicIpProvider,
        IDomainRepository domainRepository)
    {
        _logger = logger;
        _dnsProviderFactory = dnsProviderFactory;
        _publicIpProvider = publicIpProvider;
        _domainRepository = domainRepository;
    }

    async Task<Result> ICommandHandler<SyncDomainDnsRecordCommand>.HandleAsync(SyncDomainDnsRecordCommand command,
        CancellationToken cancellationToken)
    {
        Domain? domain = await _domainRepository
            .GetByIdAsync(command.DomainId, cancellationToken)
            .ConfigureAwait(false);
        if (domain is null)
        {
            Error error = Error.NotFound("Domain.NotFound", $"Domain '{command.DomainId}' was not found");
            return Result.Failure(error);
        }

        if (domain.Account is null)
        {
            Error error = Error.NotFound("Domain.NotFound", $"Account for domain '{domain.Name}' was not found");
            return Result.Failure(error);
        }

        try
        {
            IDnsProvider dnsProvider = _dnsProviderFactory.GetProvider(domain.Account.ProviderType);
            DnsRecordContext recordContext = new(domain.Name, domain.ZoneId, domain.Account.Credential);

            IPAddress currentAddress = await _publicIpProvider
                .GetPublicIpAsync(cancellationToken)
                .ConfigureAwait(false);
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

        return Result.Success();
    }
}
