using Mauren.DynamicDns.Application.Abstractions.Dns;
using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Core.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace Mauren.DynamicDns.Infrastructure.DnsProviders;

/// <summary>
///     Resolves keyed <see cref="IDnsProvider" /> implementations from <see cref="IServiceProvider" />.
/// </summary>
internal sealed class DnsProviderFactory : IDnsProviderFactory
{
    /// <summary>
    ///     The service provider used to resolve keyed DNS providers.
    /// </summary>
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DnsProviderFactory" /> class.
    /// </summary>
    /// <param name="serviceProvider">The service provider used to resolve keyed DNS providers.</param>
    /// <exception cref="ArgumentNullException"><paramref name="serviceProvider" /> is <see langword="null" />.</exception>
    public DnsProviderFactory(IServiceProvider serviceProvider)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        _serviceProvider = serviceProvider;
    }

    /// <inheritdoc />
    IDnsProvider IDnsProviderFactory.GetProvider(ProviderType providerType)
    {
        if (!Enum.IsDefined(providerType) || providerType == ProviderType.Unknown)
        {
            throw new ArgumentOutOfRangeException(nameof(providerType), providerType, "Unsupported DNS provider type");
        }

        return _serviceProvider.GetRequiredKeyedService<IDnsProvider>(providerType);
    }
}
