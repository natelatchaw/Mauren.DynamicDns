using System.Net;
using System.Net.Sockets;

namespace Mauren.DynamicDns.Core;

/// <summary>
///     Abstracts reading and updating an address record (A/AAAA) in a DNS service,
///     such as an AWS Route 53 hosted zone. Adding support for another DNS host only requires
///     a new implementation of this interface.
/// </summary>
public interface IDnsProvider
{
    /// <summary>
    ///     Retrieves the IP address the DNS record currently points to.
    /// </summary>
    /// <param name="context">The target DNS record, optional zone identifier, and account credentials.</param>
    /// <param name="addressFamily">
    ///     The record type to read: <see cref="AddressFamily.InterNetwork" /> for an A record or
    ///     <see cref="AddressFamily.InterNetworkV6" /> for an AAAA record. When <see langword="null" />, the A record is
    ///     read, falling back to the AAAA record if no A record exists. Pass the family of the address about to be
    ///     written so that an existing record of the other type is not mistaken for the one being updated.
    /// </param>
    /// <param name="cancellationToken">A token used to cancel the request.</param>
    /// <returns>
    ///     A task that resolves to the record's current <see cref="IPAddress" />,
    ///     or <see langword="null" /> if no record of the requested type exists or it has no address value.
    /// </returns>
    Task<IPAddress?> GetCurrentRecordIpAsync(DnsRecordContext context, AddressFamily? addressFamily = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates or updates the DNS record so that it points to the specified IP address.
    ///     The record type follows the address: A for IPv4, AAAA for IPv6. A record of the other type is left untouched.
    /// </summary>
    /// <param name="context">The target DNS record, optional zone identifier, and account credentials.</param>
    /// <param name="value">The new IP address the record should resolve to.</param>
    /// <param name="cancellationToken">A token used to cancel the request.</param>
    /// <returns>A task that completes when the DNS provider has accepted the change.</returns>
    Task UpdateRecordIpAsync(DnsRecordContext context, IPAddress value, CancellationToken cancellationToken = default);
}
