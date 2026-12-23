using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Command to synchronize all persisted domains with the host's current public IP address.
/// </summary>
public sealed record SyncDnsRecordsCommand : ICommand;
