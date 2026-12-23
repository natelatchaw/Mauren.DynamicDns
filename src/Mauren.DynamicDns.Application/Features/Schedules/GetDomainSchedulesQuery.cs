using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Features.Schedules;

/// <summary>
///     Query to retrieve all configured schedules for a specific domain.
/// </summary>
/// <param name="DomainId">The unique identifier of the domain.</param>
public record GetDomainSchedulesQuery(Guid DomainId) : IQuery<IReadOnlyCollection<ScheduleSummary>>;
