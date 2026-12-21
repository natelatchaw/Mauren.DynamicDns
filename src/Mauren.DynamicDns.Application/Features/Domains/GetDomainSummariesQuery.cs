using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Query to retrieve summary projections for all configured domains.
/// </summary>
public record GetDomainSummariesQuery() : IQuery<IReadOnlyCollection<DomainSummary>>;
