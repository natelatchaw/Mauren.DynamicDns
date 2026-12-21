using Mauren.DynamicDns.Application.Abstractions.Validation;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Validates <see cref="UpdateProviderAccountCommand" /> instances before they reach the command handler.
/// </summary>
internal sealed class UpdateProviderAccountCommandValidator : IValidator<UpdateProviderAccountCommand>
{
    /// <inheritdoc />
    public ValueTask<IReadOnlyList<ValidationError>> ValidateAsync(UpdateProviderAccountCommand request,
        CancellationToken cancellationToken = default)
    {
        List<ValidationError> errors = [];

        if (request.Id == Guid.Empty)
        {
            ValidationError error = new(nameof(UpdateProviderAccountCommand.Id), "An account ID is required");
            errors.Add(error);
        }

        if (String.IsNullOrWhiteSpace(request.Name))
        {
            ValidationError error = new(nameof(UpdateProviderAccountCommand.Name), "Account name is required");
            errors.Add(error);
        }

        return ValueTask.FromResult<IReadOnlyList<ValidationError>>(errors);
    }
}
