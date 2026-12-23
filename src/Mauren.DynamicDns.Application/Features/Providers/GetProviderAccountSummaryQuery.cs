using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Query to retrieve the summary projection for a single configured provider account.
/// </summary>
/// <param name="Id">The unique identifier of the provider account to retrieve.</param>
public record GetProviderAccountSummaryQuery(Guid Id) : IQuery<ProviderAccountSummary>;
