using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Query to retrieve summary projections for all configured provider accounts.
/// </summary>
public record GetProviderAccountSummariesQuery() : IQuery<IReadOnlyCollection<ProviderAccountSummary>>;
