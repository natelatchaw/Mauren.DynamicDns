using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Features.Schedules;

/// <summary>
///     Command to create a new sync schedule for an existing domain.
/// </summary>
/// <param name="DomainId">The unique identifier of the domain to schedule.</param>
/// <param name="CronExpression">The Quartz cron expression defining when the domain is synchronized.</param>
public record CreateScheduleCommand(Guid DomainId, String CronExpression) : ICommand<Guid>;
