using System.Net;
using System.Text;
using Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Mauren.DynamicDns.Tests;

[TestClass]
public sealed class IpifyPublicIpProviderTests
{
    private static IpifyPublicIpProvider CreateProvider(StubHandler handler, String format = "json")
    {
        HttpClient httpClient = new(handler) { BaseAddress = new Uri("https://api.ipify.org") };
        IpifyClient client = new(NullLogger<IpifyClient>.Instance, httpClient);
        IOptions<IpifyOptions> options = Options.Create(new IpifyOptions { Format = format });
        return new IpifyPublicIpProvider(NullLogger<IpifyPublicIpProvider>.Instance, client, options);
    }

    [TestMethod]
    public async Task GetPublicIp_Ipv4Response_ReturnsAddress()
    {
        StubHandler handler = new("""{"ip":"203.0.113.10"}""");

        IPAddress ip = await CreateProvider(handler).GetPublicIpAsync();

        Assert.AreEqual(IPAddress.Parse("203.0.113.10"), ip);
    }

    [TestMethod]
    public async Task GetPublicIp_Ipv6Response_ReturnsAddress()
    {
        StubHandler handler = new("""{"ip":"2001:db8::1"}""");

        IPAddress ip = await CreateProvider(handler).GetPublicIpAsync();

        Assert.AreEqual(IPAddress.Parse("2001:db8::1"), ip);
    }

    [TestMethod]
    public async Task GetPublicIp_SendsGetWithConfiguredFormat()
    {
        StubHandler handler = new("""{"ip":"203.0.113.10"}""");

        await CreateProvider(handler).GetPublicIpAsync();

        Assert.AreEqual(HttpMethod.Get, handler.Request!.Method);
        Assert.AreEqual("api.ipify.org", handler.Request.RequestUri!.Host);
        StringAssert.Contains(handler.Request.RequestUri.Query, "format=json");
    }

    [TestMethod]
    public async Task GetPublicIp_InvalidAddress_Throws()
    {
        StubHandler handler = new("""{"ip":"not-an-ip"}""");

        await Assert.ThrowsAsync<Exception>(() => CreateProvider(handler).GetPublicIpAsync());
    }

    [TestMethod]
    public async Task GetPublicIp_MissingAddress_Throws()
    {
        StubHandler handler = new("{}");

        await Assert.ThrowsAsync<Exception>(() => CreateProvider(handler).GetPublicIpAsync());
    }

    [TestMethod]
    public async Task GetPublicIp_ServerError_Throws()
    {
        StubHandler handler = new("oops", HttpStatusCode.InternalServerError);

        await Assert.ThrowsAsync<HttpRequestException>(() => CreateProvider(handler).GetPublicIpAsync());
    }

    private sealed class StubHandler(String responseJson, HttpStatusCode statusCode = HttpStatusCode.OK)
        : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Request = request;
            return Task.FromResult(new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            });
        }
    }
}