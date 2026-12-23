using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Abstractions.Dns;

/// <summary>
///     Resolves the <see cref="IDnsProvider" /> implementation for a given <see cref="ProviderType" />.
/// </summary>
public interface IDnsProviderFactory
{
    /// <summary>
    ///     Returns the <see cref="IDnsProvider" /> registered for <paramref name="providerType" />.
    /// </summary>
    /// <param name="providerType">The DNS provider service type.</param>
    /// <returns>The matching <see cref="IDnsProvider" /> instance.</returns>
    IDnsProvider GetProvider(ProviderType providerType);
}
