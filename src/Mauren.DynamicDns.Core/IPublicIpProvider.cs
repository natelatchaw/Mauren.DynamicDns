using System.Net;

namespace Mauren.DynamicDns.Core;

/// <summary>
///     Abstracts the discovery of the public IP address that this host presents to the internet.
///     Implementations typically query an external HTTP service (for example ipify or ifconfig.me),
///     allowing the lookup source to be swapped without changing the synchronization logic.
/// </summary>
public interface IPublicIpProvider
{
    /// <summary>
    ///     Resolves the current public IP address of the host.
    /// </summary>
    /// <param name="cancellationToken">A token used to cancel the lookup.</param>
    /// <returns>A task that resolves to the host's current public <see cref="IPAddress" />.</returns>
    /// <exception cref="HttpRequestException">Implementations may throw when the lookup service is unreachable.</exception>
    Task<IPAddress> GetPublicIpAsync(CancellationToken cancellationToken = default);
}