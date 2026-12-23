namespace Mauren.DynamicDns.Application.Abstractions.Validation;

/// <summary>
/// Represents a single validation failure.
/// </summary>
/// <param name="PropertyName">The name of the property that failed validation.</param>
/// <param name="ErrorMessage">The human-readable validation error message.</param>
public record ValidationError(String PropertyName, String ErrorMessage);