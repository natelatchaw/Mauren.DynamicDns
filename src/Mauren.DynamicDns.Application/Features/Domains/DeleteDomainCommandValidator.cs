using Mauren.DynamicDns.Application.Abstractions.Validation;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Validates <see cref="DeleteDomainCommand" /> instances before they reach the command handler.
/// </summary>
internal sealed class DeleteDomainCommandValidator : IValidator<DeleteDomainCommand>
{
    /// <inheritdoc />
    public ValueTask<IReadOnlyList<ValidationError>> ValidateAsync(
        DeleteDomainCommand request, CancellationToken cancellationToken = default)
    {
        List<ValidationError> errors = [];

        if (request.Id == Guid.Empty)
        {
            ValidationError error = new(nameof(DeleteDomainCommand.Id), "A domain ID is required");
            errors.Add(error);
        }

        return ValueTask.FromResult<IReadOnlyList<ValidationError>>(errors);
    }
}
