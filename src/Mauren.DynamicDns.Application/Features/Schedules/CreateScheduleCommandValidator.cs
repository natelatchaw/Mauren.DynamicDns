using Mauren.DynamicDns.Application.Abstractions.Validation;
using Quartz;

namespace Mauren.DynamicDns.Application.Features.Schedules;

/// <summary>
///     Validates <see cref="CreateScheduleCommand" /> instances before persistence.
/// </summary>
public class CreateScheduleCommandValidator : IValidator<CreateScheduleCommand>
{
    /// <inheritdoc />
    ValueTask<IReadOnlyList<ValidationError>> IValidator<CreateScheduleCommand>.ValidateAsync(
        CreateScheduleCommand request, CancellationToken cancellationToken)
    {
        List<ValidationError> errors = [];

        if (request.DomainId == Guid.Empty)
        {
            ValidationError error = new(nameof(CreateScheduleCommand.DomainId), "A domain ID is required");
            errors.Add(error);
        }

        if (!CronExpression.TryParse(request.CronExpression, out CronExpression? cronExpression))
        {
            ValidationError error = new(nameof(CreateScheduleCommand.CronExpression), "Invalid schedule provided");
            errors.Add(error);
        }

        return ValueTask.FromResult<IReadOnlyList<ValidationError>>(errors);
    }
}
