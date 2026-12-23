using Mauren.DynamicDns.Application.Abstractions.Validation;

namespace Mauren.DynamicDns.Application.Features.Schedules;

/// <summary>
///     Validates <see cref="DeleteScheduleCommand" /> instances before persistence.
/// </summary>
public class DeleteScheduleCommandValidator : IValidator<DeleteScheduleCommand>
{
    /// <inheritdoc />
    public ValueTask<IReadOnlyList<ValidationError>> ValidateAsync(DeleteScheduleCommand request,
        CancellationToken cancellationToken = default)
    {
        List<ValidationError> errors = [];

        if (request.Id == Guid.Empty)
        {
            ValidationError error = new(nameof(DeleteScheduleCommand.Id), "A schedule ID is required");
            errors.Add(error);
        }

        return ValueTask.FromResult<IReadOnlyList<ValidationError>>(errors);
    }
}
