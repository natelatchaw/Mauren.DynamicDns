using System.Net;
using System.Net.Sockets;
using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Host.Jobs;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Mauren.DynamicDns.Tests;

[TestClass]
public sealed class UpdateDnsRecordJobTests
{
    private const String Domain = "home.example.com";

    private static readonly IPAddress NewIp = IPAddress.Parse("203.0.113.10");
    private static readonly IPAddress OldIp = IPAddress.Parse("198.51.100.1");

    private static UpdateDnsRecordJob CreateJob(FakeDnsProvider dns, FakePublicIpProvider publicIp)
    {
        IOptions<DynamicDnsOptions> options = Options.Create(new DynamicDnsOptions { DomainName = Domain });
        return new UpdateDnsRecordJob(NullLogger<UpdateDnsRecordJob>.Instance, dns, publicIp, options);
    }

    private static ValueTask Run(UpdateDnsRecordJob job)
    {
        return job.Execute(null!, CancellationToken.None);
    }

    [TestMethod]
    public async Task Execute_IpDiffers_UpdatesRecord()
    {
        FakeDnsProvider dns = new() { CurrentIp = OldIp };

        await Run(CreateJob(dns, new FakePublicIpProvider { Ip = NewIp }));

        Assert.AreEqual(1, dns.Updates.Count);
        Assert.AreEqual((Domain, NewIp), dns.Updates[0]);
    }

    [TestMethod]
    public async Task Execute_RecordMissing_UpdatesRecord()
    {
        FakeDnsProvider dns = new() { CurrentIp = null };

        await Run(CreateJob(dns, new FakePublicIpProvider { Ip = NewIp }));

        Assert.AreEqual(1, dns.Updates.Count);
    }

    [TestMethod]
    public async Task Execute_IpMatches_DoesNotUpdate()
    {
        FakeDnsProvider dns = new() { CurrentIp = NewIp };

        await Run(CreateJob(dns, new FakePublicIpProvider { Ip = NewIp }));

        Assert.AreEqual(0, dns.Updates.Count);
    }

    [TestMethod]
    public async Task Execute_QueriesRecordWithPublicIpAddressFamily()
    {
        FakeDnsProvider dns = new() { CurrentIp = NewIp };
        IPAddress ipv6 = IPAddress.Parse("2001:db8::1");

        await Run(CreateJob(dns, new FakePublicIpProvider { Ip = ipv6 }));

        Assert.AreEqual(Domain, dns.QueriedName);
        Assert.AreEqual(AddressFamily.InterNetworkV6, dns.QueriedFamily);
    }

    [TestMethod]
    public async Task Execute_PublicIpLookupFails_DoesNotTouchDnsAndDoesNotThrow()
    {
        FakeDnsProvider dns = new();

        await Run(CreateJob(dns, new FakePublicIpProvider { Failure = new InvalidOperationException("boom") }));

        Assert.IsFalse(dns.WasQueried);
        Assert.AreEqual(0, dns.Updates.Count);
    }

    [TestMethod]
    public async Task Execute_RecordLookupFails_DoesNotUpdateAndDoesNotThrow()
    {
        FakeDnsProvider dns = new() { GetFailure = new HttpRequestException("403") };

        await Run(CreateJob(dns, new FakePublicIpProvider { Ip = NewIp }));

        Assert.AreEqual(0, dns.Updates.Count);
    }

    [TestMethod]
    public async Task Execute_UpdateFails_DoesNotThrow()
    {
        FakeDnsProvider dns = new() { CurrentIp = OldIp, UpdateFailure = new HttpRequestException("403") };

        await Run(CreateJob(dns, new FakePublicIpProvider { Ip = NewIp }));

        Assert.AreEqual(0, dns.Updates.Count);
    }

    private sealed class FakePublicIpProvider : IPublicIpProvider
    {
        public IPAddress Ip { get; init; } = IPAddress.Loopback;
        public Exception? Failure { get; init; }

        public Task<IPAddress> GetPublicIpAsync(CancellationToken cancellationToken = default)
        {
            return Failure is null ? Task.FromResult(Ip) : Task.FromException<IPAddress>(Failure);
        }
    }

    private sealed class FakeDnsProvider : IDnsProvider
    {
        public IPAddress? CurrentIp { get; init; }
        public Exception? GetFailure { get; init; }
        public Exception? UpdateFailure { get; init; }
        public Boolean WasQueried { get; private set; }
        public String? QueriedName { get; private set; }
        public AddressFamily? QueriedFamily { get; private set; }
        public List<(String Name, IPAddress Ip)> Updates { get; } = new();

        public Task<IPAddress?> GetCurrentRecordIpAsync(String recordName, AddressFamily? addressFamily = null,
            CancellationToken cancellationToken = default)
        {
            WasQueried = true;
            QueriedName = recordName;
            QueriedFamily = addressFamily;
            return GetFailure is null ? Task.FromResult(CurrentIp) : Task.FromException<IPAddress?>(GetFailure);
        }

        public Task UpdateRecordIpAsync(String recordName, IPAddress value,
            CancellationToken cancellationToken = default)
        {
            if (UpdateFailure is not null) return Task.FromException(UpdateFailure);
            Updates.Add((recordName, value));
            return Task.CompletedTask;
        }
    }
}