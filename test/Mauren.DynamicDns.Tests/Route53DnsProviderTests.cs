using System.Net;
using System.Net.Sockets;
using System.Text;
using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Core.Entities;
using Mauren.DynamicDns.Infrastructure.DnsProviders.Route53;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Mauren.DynamicDns.Tests;

[TestClass]
public sealed class Route53DnsProviderTests
{
    private const String Ns = "https://route53.amazonaws.com/doc/2013-04-01/";
    private const String ZoneId = "Z123";

    private const String ChangeResponse = $"""
                                           <ChangeResourceRecordSetsResponse xmlns="{Ns}">
                                             <ChangeInfo><Id>/change/C1</Id><Status>PENDING</Status><SubmittedAt>2026-12-05T18:00:00.000Z</SubmittedAt></ChangeInfo>
                                           </ChangeResourceRecordSetsResponse>
                                           """;

    private static IDnsProvider CreateProvider(StubHandler handler, Int32 ttl = 300)
    {
        HttpClient httpClient = new(handler) { BaseAddress = new Uri("https://route53.amazonaws.com/2013-04-01/") };
        Route53Client client = new(httpClient, NullLogger<Route53Client>.Instance);
        IOptions<Route53Options> options = Options.Create(new Route53Options { Ttl = ttl });
        return new Route53DnsProvider(NullLogger<Route53DnsProvider>.Instance, client, options);
    }

    private static DnsRecordContext CreateContext(String recordName) =>
        new(recordName, ZoneId, new Route53Credential("AKIA_TEST", "SECRET_TEST"));

    private static String ListResponse(params (String Name, String Type, String Value)[] records)
    {
        String sets = String.Concat(records.Select(r =>
            $"<ResourceRecordSet><Name>{r.Name}</Name><Type>{r.Type}</Type><TTL>300</TTL>" +
            $"<ResourceRecords><ResourceRecord><Value>{r.Value}</Value></ResourceRecord></ResourceRecords></ResourceRecordSet>"));
        return
            $"""<ListResourceRecordSetsResponse xmlns="{Ns}"><ResourceRecordSets>{sets}</ResourceRecordSets></ListResourceRecordSetsResponse>""";
    }

    [TestMethod]
    public async Task GetCurrentRecordIp_MatchingRecord_ReturnsAddress()
    {
        StubHandler handler = new(ListResponse(("home.example.com.", "A", "203.0.113.10")));

        IPAddress? ip = await CreateProvider(handler).GetCurrentRecordIpAsync(CreateContext("home.example.com"));

        Assert.AreEqual(IPAddress.Parse("203.0.113.10"), ip);
    }

    [TestMethod]
    public async Task GetCurrentRecordIp_SendsExpectedRequest()
    {
        StubHandler handler = new(ListResponse(("home.example.com.", "A", "203.0.113.10")));

        await CreateProvider(handler).GetCurrentRecordIpAsync(CreateContext("home.example.com"));

        Assert.AreEqual(HttpMethod.Get, handler.Request!.Method);
        Assert.AreEqual($"/2013-04-01/hostedzone/{ZoneId}/rrset", handler.Request.RequestUri!.AbsolutePath);
        StringAssert.Contains(handler.Request.RequestUri.Query, "name=home.example.com");
        StringAssert.Contains(handler.Request.RequestUri.Query, "type=A");
        StringAssert.Contains(handler.Request.RequestUri.Query, "maxitems=1");
    }

    [TestMethod]
    public async Task GetCurrentRecordIp_DifferentName_ReturnsNull()
    {
        // Route 53 lists from the requested name onward, so the first hit may be a different record.
        StubHandler handler = new(ListResponse(("other.example.com.", "A", "198.51.100.1")));

        IPAddress? ip = await CreateProvider(handler).GetCurrentRecordIpAsync(CreateContext("home.example.com"));

        Assert.IsNull(ip);
    }

    [TestMethod]
    public async Task GetCurrentRecordIp_DifferentType_ReturnsNull()
    {
        StubHandler handler = new(ListResponse(("home.example.com.", "AAAA", "2001:db8::1")));

        IPAddress? ip = await CreateProvider(handler)
            .GetCurrentRecordIpAsync(CreateContext("home.example.com"), AddressFamily.InterNetwork);

        Assert.IsNull(ip);
    }

    [TestMethod]
    public async Task GetCurrentRecordIp_Ipv6Requested_OnlyARecordExists_ReturnsNull()
    {
        StubHandler handler = new(ListResponse(("home.example.com.", "A", "203.0.113.10")));

        IPAddress? ip = await CreateProvider(handler)
            .GetCurrentRecordIpAsync(CreateContext("home.example.com"), AddressFamily.InterNetworkV6);

        Assert.IsNull(ip);
        StringAssert.Contains(handler.Request!.RequestUri!.Query, "type=AAAA");
    }

    [TestMethod]
    public async Task GetCurrentRecordIp_Ipv6Requested_ReturnsAaaaRecord()
    {
        StubHandler handler = new(ListResponse(("home.example.com.", "AAAA", "2001:db8::1")));

        IPAddress? ip = await CreateProvider(handler)
            .GetCurrentRecordIpAsync(CreateContext("home.example.com"), AddressFamily.InterNetworkV6);

        Assert.AreEqual(IPAddress.Parse("2001:db8::1"), ip);
    }

    [TestMethod]
    public async Task GetCurrentRecordIp_NoFamily_NoARecord_FallsBackToAaaa()
    {
        StubHandler handler = new(ListResponse(("home.example.com.", "AAAA", "2001:db8::1")));

        IPAddress? ip = await CreateProvider(handler).GetCurrentRecordIpAsync(CreateContext("home.example.com"));

        Assert.AreEqual(IPAddress.Parse("2001:db8::1"), ip);
        Assert.AreEqual(2, handler.RequestCount);
    }

    [TestMethod]
    public async Task GetCurrentRecordIp_NoFamily_NoRecordsAtAll_ReturnsNull()
    {
        StubHandler handler = new(ListResponse());

        IPAddress? ip = await CreateProvider(handler).GetCurrentRecordIpAsync(CreateContext("home.example.com"));

        Assert.IsNull(ip);
    }

    [TestMethod]
    public async Task GetCurrentRecordIp_NoRecords_ReturnsNull()
    {
        StubHandler handler = new(ListResponse());

        IPAddress? ip = await CreateProvider(handler).GetCurrentRecordIpAsync(CreateContext("home.example.com"));

        Assert.IsNull(ip);
    }

    [TestMethod]
    public async Task GetCurrentRecordIp_NameMatchIgnoresCaseAndTrailingDot()
    {
        StubHandler handler = new(ListResponse(("Home.Example.com.", "A", "203.0.113.10")));

        IPAddress? ip = await CreateProvider(handler).GetCurrentRecordIpAsync(CreateContext("home.example.com."));

        Assert.AreEqual(IPAddress.Parse("203.0.113.10"), ip);
    }

    [TestMethod]
    [DataRow("203.0.113.10", "A")]
    [DataRow("2001:db8::1", "AAAA")]
    public async Task UpdateRecordIp_PostsUpsertWithMatchingRecordType(String address, String expectedType)
    {
        StubHandler handler = new(ChangeResponse);

        await CreateProvider(handler, 120)
            .UpdateRecordIpAsync(CreateContext("home.example.com"), IPAddress.Parse(address));

        Assert.AreEqual(HttpMethod.Post, handler.Request!.Method);
        Assert.AreEqual($"/2013-04-01/hostedzone/{ZoneId}/rrset", handler.Request.RequestUri!.AbsolutePath);
        StringAssert.Contains(handler.RequestBody, "<Action>UPSERT</Action>");
        StringAssert.Contains(handler.RequestBody, "<Name>home.example.com</Name>");
        StringAssert.Contains(handler.RequestBody, $"<Type>{expectedType}</Type>");
        StringAssert.Contains(handler.RequestBody, "<TTL>120</TTL>");
        StringAssert.Contains(handler.RequestBody, $"<Value>{address}</Value>");
        StringAssert.Contains(handler.RequestBody, Ns);
    }

    private sealed class StubHandler(String responseXml) : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }
        public String RequestBody { get; private set; } = String.Empty;
        public Int32 RequestCount { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Request = request;
            RequestCount++;
            if (request.Content is not null) RequestBody = await request.Content.ReadAsStringAsync(cancellationToken);

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseXml, Encoding.UTF8, "application/xml")
            };
        }
    }
}
