using Mauren.DynamicDns.Application.Abstractions.Validation;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Validates <see cref="UpdateDomainCommand" /> instances before they reach the command handler.
/// </summary>
internal sealed class UpdateDomainCommandValidator : IValidator<UpdateDomainCommand>
{
    /// <inheritdoc />
    public ValueTask<IReadOnlyList<ValidationError>> ValidateAsync(
        UpdateDomainCommand request, CancellationToken cancellationToken = default)
    {
        List<ValidationError> errors = [];

        if (request.Id == Guid.Empty)
        {
            ValidationError error = new(nameof(UpdateDomainCommand.Id), "A domain ID is required");
            errors.Add(error);
        }

        if (String.IsNullOrWhiteSpace(request.Name))
        {
            ValidationError error = new(nameof(UpdateDomainCommand.Name), "Domain name is required");
            errors.Add(error);
        }
        else if (Uri.CheckHostName(request.Name.Trim().TrimEnd('.')) != UriHostNameType.Dns)
        {
            ValidationError error = new(nameof(UpdateDomainCommand.Name), "Domain name must be a valid DNS hostname");
            errors.Add(error);
        }

        if (request.AccountId == Guid.Empty)
        {
            ValidationError error = new(nameof(UpdateDomainCommand.AccountId), "A provider account ID is required");
            errors.Add(error);
        }

        return ValueTask.FromResult<IReadOnlyList<ValidationError>>(errors);
    }
}
