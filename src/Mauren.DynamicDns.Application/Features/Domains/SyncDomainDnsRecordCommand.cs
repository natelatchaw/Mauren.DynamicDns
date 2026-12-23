using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Features.Domains;

public record SyncDomainDnsRecordCommand(Guid DomainId) : ICommand;
