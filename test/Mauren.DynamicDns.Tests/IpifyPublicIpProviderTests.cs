using System.Net;
using System.Text;
using Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Mauren.DynamicDns.Tests;

[TestClass]
public sealed class IpifyPublicIpProviderTests
{
    private static IpifyPublicIpProvider CreateProvider(StubHandler handler, String format = "json",
        TimeSpan? cacheDuration = null, IMemoryCache? cache = null)
    {
        HttpClient httpClient = new(handler) { BaseAddress = new Uri("https://api.ipify.org") };
        IpifyClient client = new(NullLogger<IpifyClient>.Instance, httpClient);
        IOptions<IpifyOptions> options = Options.Create(new IpifyOptions
        {
            Format = format,
            CacheDuration = cacheDuration ?? TimeSpan.FromMinutes(1)
        });
        IMemoryCache memoryCache = cache ?? new MemoryCache(new MemoryCacheOptions());
        return new IpifyPublicIpProvider(NullLogger<IpifyPublicIpProvider>.Instance, client, options, memoryCache);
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

    [TestMethod]
    public async Task GetPublicIp_SubsequentCallWithinCacheDuration_UsesCachedAddress()
    {
        StubHandler handler = new("""{"ip":"203.0.113.10"}""");
        using MemoryCache cache = new(new MemoryCacheOptions());
        IpifyPublicIpProvider provider = CreateProvider(handler, cache: cache);

        IPAddress first = await provider.GetPublicIpAsync();
        IPAddress second = await provider.GetPublicIpAsync();

        Assert.AreEqual(IPAddress.Parse("203.0.113.10"), first);
        Assert.AreEqual(first, second);
        Assert.AreEqual(1, handler.CallCount);
    }

    [TestMethod]
    public async Task GetPublicIp_AfterCacheExpires_QueriesClientAgain()
    {
        StubHandler handler = new("""{"ip":"203.0.113.10"}""");
        using MemoryCache cache = new(new MemoryCacheOptions());
        IpifyPublicIpProvider provider =
            CreateProvider(handler, cacheDuration: TimeSpan.FromMilliseconds(20), cache: cache);

        await provider.GetPublicIpAsync();
        await Task.Delay(50);
        await provider.GetPublicIpAsync();

        Assert.AreEqual(2, handler.CallCount);
    }

    [TestMethod]
    public async Task GetPublicIp_ConcurrentCallsOnColdCache_QueriesClientOnce()
    {
        TaskCompletionSource gate = new(TaskCreationOptions.RunContinuationsAsynchronously);
        StubHandler handler = new("""{"ip":"203.0.113.10"}""", delayTask: gate.Task);
        using MemoryCache cache = new(new MemoryCacheOptions());

        Task<IPAddress> first = CreateProvider(handler, cache: cache).GetPublicIpAsync();
        Task<IPAddress> second = CreateProvider(handler, cache: cache).GetPublicIpAsync();

        gate.SetResult();
        IPAddress[] results = await Task.WhenAll(first, second);

        Assert.AreEqual(IPAddress.Parse("203.0.113.10"), results[0]);
        Assert.AreEqual(IPAddress.Parse("203.0.113.10"), results[1]);
        Assert.AreEqual(1, handler.CallCount);
    }

    private sealed class StubHandler(
        String responseJson,
        HttpStatusCode statusCode = HttpStatusCode.OK,
        Task? delayTask = null)
        : HttpMessageHandler
    {
        private Int32 _callCount;

        public Int32 CallCount => _callCount;

        public HttpRequestMessage? Request { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _callCount);
            Request = request;
            if (delayTask is not null)
            {
                await delayTask;
            }

            return new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            };
        }
    }
}
