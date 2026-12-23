using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Query to retrieve the summary projection for a single configured domain.
/// </summary>
/// <param name="Id">The unique identifier of the domain to retrieve.</param>
public record GetDomainSummaryQuery(Guid Id) : IQuery<DomainSummary>;
