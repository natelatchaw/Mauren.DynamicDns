using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Features.Schedules;

/// <summary>
///     Command to delete an existing domain sync schedule.
/// </summary>
/// <param name="Id">The unique identifier of the schedule to delete.</param>
public record DeleteScheduleCommand(Guid Id) : ICommand;
