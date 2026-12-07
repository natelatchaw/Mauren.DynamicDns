using System.Net;
using System.Net.Sockets;
using Mauren.Api.Client;
using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Infrastructure.DnsProviders.Route53.Endpoints;
using Mauren.DynamicDns.Infrastructure.DnsProviders.Route53.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Mauren.DynamicDns.Infrastructure.DnsProviders.Route53;

/// <summary>
///     An <see cref="IDnsProvider" /> that reads and updates records in an AWS Route 53 hosted zone.
/// </summary>
public class Route53DnsProvider : IDnsProvider
{
    /// <summary>
    ///     The Route 53 REST API client used to query and update record sets.
    /// </summary>
    private readonly Route53Client _client;

    /// <summary>
    ///     The logger used to record Route 53 update diagnostics.
    /// </summary>
    private readonly ILogger<Route53DnsProvider> _logger;

    /// <summary>
    ///     The Route 53 options supplying the hosted zone ID and record TTL.
    /// </summary>
    private readonly IOptions<Route53Options> _options;

    /// <summary>
    ///     Initializes a new instance of the <see cref="Route53DnsProvider" /> class.
    /// </summary>
    /// <param name="logger">The logger used for diagnostics.</param>
    /// <param name="client">The Route 53 API client.</param>
    /// <param name="options">The hosted zone ID and record TTL.</param>
    public Route53DnsProvider(ILogger<Route53DnsProvider> logger, Route53Client client,
        IOptions<Route53Options> options)
    {
        _logger = logger;
        _client = client;
        _options = options;
    }

    /// <inheritdoc />
    /// <exception cref="NotSupportedException">
    ///     <paramref name="addressFamily" /> is neither <see cref="AddressFamily.InterNetwork" />,
    ///     <see cref="AddressFamily.InterNetworkV6" />, nor <see langword="null" />.
    /// </exception>
    public async Task<IPAddress?> GetCurrentRecordIpAsync(String recordName, AddressFamily? addressFamily = null,
        CancellationToken cancellationToken = default)
    {
        switch (addressFamily)
        {
            case AddressFamily.InterNetwork:
                return await GetRecordIpAsync(recordName, "A", cancellationToken);
            case AddressFamily.InterNetworkV6:
                return await GetRecordIpAsync(recordName, "AAAA", cancellationToken);
            case null:
                return await GetRecordIpAsync(recordName, "A", cancellationToken)
                       ?? await GetRecordIpAsync(recordName, "AAAA", cancellationToken);
            default:
                throw new NotSupportedException($"{addressFamily} is not supported");
        }
    }

    /// <inheritdoc />
    /// <exception cref="NotSupportedException"><paramref name="value" /> is neither IPv4 nor IPv6.</exception>
    public async Task UpdateRecordIpAsync(String recordName, IPAddress value,
        CancellationToken cancellationToken = default)
    {
        String zoneId = _options.Value.ZoneId;
        IEndpoint endpoint = new Route53Endpoint().HostedZone(zoneId).RecordSets();
        ChangeResourceRecordSetsRequest request = CreateUpdateRequest(recordName, value);
        ChangeResourceRecordSetsResponse? response =
            await _client.SendAsync<ChangeResourceRecordSetsRequest, ChangeResourceRecordSetsResponse>(HttpMethod.Post,
                endpoint, request, cancellationToken: cancellationToken);

        if (_logger.IsEnabled(LogLevel.Information))
            _logger.Log(LogLevel.Information, "Route 53 change {ChangeId} for {Record} is {Status}",
                response?.ChangeInfo.Id, recordName, response?.ChangeInfo.Status);
    }

    /// <summary>
    ///     Reads the first value of the record set matching <paramref name="recordName" /> and <paramref name="recordType" />.
    /// </summary>
    /// <param name="recordName">The DNS record name to look up.</param>
    /// <param name="recordType">The DNS record type to query (for example <c>A</c> or <c>AAAA</c>).</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The record's address, or <see langword="null" /> when no such record set (or value) exists.</returns>
    private async Task<IPAddress?> GetRecordIpAsync(String recordName, String recordType,
        CancellationToken cancellationToken)
    {
        // Get the zone ID from configuration options
        String zoneId = _options.Value.ZoneId;
        // Define the remote endpoint
        IEndpoint endpoint = new Route53Endpoint().HostedZone(zoneId).RecordSets().Name(recordName).Type(recordType)
            .MaxItems(1);
        // Send HTTP request to endpoint
        ListResourceRecordSetsResponse? response = await _client
            .SendAsync<ListResourceRecordSetsResponse>(HttpMethod.Get, endpoint, cancellationToken: cancellationToken);
        // Route 53 lists from the requested name/type onward, so filter to an exact match
        IEnumerable<ResourceRecordSet>? matchingRecordSets = response?.ResourceRecordSets
            .Where(recordSet => recordSet.Type == recordType)
            .Where(recordSet => recordSet.Name.TrimEnd('.')
                .Equals(recordName.TrimEnd('.'), StringComparison.OrdinalIgnoreCase));
        // Get the first matching record set
        ResourceRecordSet? matchingRecordSet = matchingRecordSets?.FirstOrDefault();
        // Conditionally return an IPAddress depending on the state of the matching record set
        return matchingRecordSet?.ResourceRecords switch
        {
            // If no records were found
            { Count: 0 } => null,
            // If 1...n records were found
            [{ } resourceRecord, ..] => IPAddress.Parse(resourceRecord.Value),
            // If null
            null => null
        };
    }

    /// <summary>
    ///     Builds an UPSERT change batch for a single record, using <c>A</c> for IPv4 and <c>AAAA</c> for IPv6.
    /// </summary>
    /// <param name="recordName">The DNS record name to upsert.</param>
    /// <param name="address">The IPv4 or IPv6 address to write to the record.</param>
    /// <returns>A <see cref="ChangeResourceRecordSetsRequest" /> configured with a single <c>UPSERT</c> change.</returns>
    /// <exception cref="NotSupportedException"><paramref name="address" /> is neither IPv4 nor IPv6.</exception>
    private ChangeResourceRecordSetsRequest CreateUpdateRequest(String recordName, IPAddress address)
    {
        return new ChangeResourceRecordSetsRequest
        {
            ChangeBatch = new ChangeBatch
            {
                Changes =
                [
                    new Change
                    {
                        Action = "UPSERT",
                        ResourceRecordSet = new ResourceRecordSet
                        {
                            Name = recordName,
                            Type = address.AddressFamily switch
                            {
                                AddressFamily.InterNetwork => "A",
                                AddressFamily.InterNetworkV6 => "AAAA",

                                _ => throw new NotSupportedException($"{address.AddressFamily} is not supported")
                            },
                            Ttl = _options.Value.Ttl,
                            ResourceRecords =
                            [
                                new ResourceRecord
                                {
                                    Value = address.ToString()
                                }
                            ]
                        }
                    }
                ]
            }
        };
    }
}