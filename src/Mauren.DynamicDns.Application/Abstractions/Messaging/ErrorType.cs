namespace Mauren.DynamicDns.Application.Abstractions.Messaging;

/// <summary>
///     Categorizes the semantic kind of an application <see cref="Error" />.
/// </summary>
public enum ErrorType
{
    /// <summary>
    ///     A general or unexpected operation failure.
    /// </summary>
    Failure = 0,

    /// <summary>
    ///     One or more input or domain validation rules failed.
    /// </summary>
    Validation = 1,

    /// <summary>
    ///     A requested resource or entity could not be found.
    /// </summary>
    NotFound = 2,

    /// <summary>
    ///     The operation conflicted with existing state (for example, a duplicate name).
    /// </summary>
    Conflict = 3
}
