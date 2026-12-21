using Mauren.DynamicDns.Application.Abstractions.Validation;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Validates <see cref="CreateProviderAccountCommand" /> instances before they reach the command handler.
/// </summary>
internal sealed class CreateProviderAccountCommandValidator : IValidator<CreateProviderAccountCommand>
{
    /// <inheritdoc />
    public ValueTask<IReadOnlyList<ValidationError>> ValidateAsync(
        CreateProviderAccountCommand request, CancellationToken cancellationToken = default)
    {
        List<ValidationError> errors = [];

        if (String.IsNullOrWhiteSpace(request.Name))
        {
            ValidationError error = new(nameof(CreateProviderAccountCommand.Name), "Account name is required");
            errors.Add(error);
        }

        if (request.ProviderCredential is null)
        {
            ValidationError error = new(nameof(CreateProviderAccountCommand.ProviderCredential),
                "Provider credentials are required");
            errors.Add(error);
        }

        return ValueTask.FromResult<IReadOnlyList<ValidationError>>(errors);
    }
}
