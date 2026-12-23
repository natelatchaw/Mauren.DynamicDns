namespace Mauren.DynamicDns.Application.Features.Schedules;

/// <summary>
///     Lightweight read projection of a configured schedule belonging to a domain.
/// </summary>
/// <param name="Id">The unique identifier of the schedule.</param>
/// <param name="DomainId">The unique identifier of the associated domain.</param>
/// <param name="CronExpression">The Quartz cron expression defining when the domain is synchronized.</param>
public record ScheduleSummary(Guid Id, Guid DomainId, String CronExpression);
