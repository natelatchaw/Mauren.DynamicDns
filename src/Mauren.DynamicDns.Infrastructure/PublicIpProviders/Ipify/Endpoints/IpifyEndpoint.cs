using Mauren.Api.Client;

namespace Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify.Endpoints;

/// <summary>
///     The root of the ipify API. The base address comes from configuration.
/// </summary>
/// <seealso href="https://www.ipify.org/" />
public class IpifyEndpoint : Endpoint<IpifyEndpoint>
{
    /// <summary>
    ///     Sets the <c>format</c> query parameter that selects the response format.
    /// </summary>
    /// <param name="format">The response format. Only <c>json</c> can be deserialized by <see cref="IpifyClient" />.</param>
    /// <returns>This endpoint, for chaining.</returns>
    public IpifyEndpoint Format(String format = "json")
    {
        return SetQueryParameter("format", format);
    }
}