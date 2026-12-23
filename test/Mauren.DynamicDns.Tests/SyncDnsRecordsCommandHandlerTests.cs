using System.Net;
using System.Net.Sockets;
using Mauren.DynamicDns.Application.Abstractions.Dns;
using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Application.Features.Domains;
using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Core.Entities;
using Microsoft.Extensions.Logging.Abstractions;

namespace Mauren.DynamicDns.Tests;

[TestClass]
public sealed class SyncDnsRecordsCommandHandlerTests
{
    private const String DomainName = "home.example.com";
    private const String ZoneId = "Z123456";

    private static readonly IPAddress NewIp = IPAddress.Parse("203.0.113.10");
    private static readonly IPAddress OldIp = IPAddress.Parse("198.51.100.1");

    private static SyncDnsRecordsCommandHandler CreateHandler(
        FakeDnsProvider dns,
        FakePublicIpProvider publicIp,
        IReadOnlyCollection<Domain>? domains = null)
    {
        ProviderAccount account = new("Primary", new Route53Credential("AKIA_TEST", "SECRET_TEST"));
        IReadOnlyCollection<Domain> domainList = domains ?? [new Domain(DomainName, account, ZoneId)];
        return new SyncDnsRecordsCommandHandler(
            NullLogger<SyncDnsRecordsCommandHandler>.Instance,
            publicIp,
            new FakeDomainRepository(domainList),
            new FakeDnsProviderFactory(dns));
    }

    private static Task<Result> RunAsync(SyncDnsRecordsCommandHandler handler)
    {
        return ((ICommandHandler<SyncDnsRecordsCommand>)handler).HandleAsync(
            new SyncDnsRecordsCommand(),
            CancellationToken.None);
    }

    [TestMethod]
    public async Task HandleAsync_IpDiffers_UpdatesRecord()
    {
        FakeDnsProvider dns = new() { CurrentIp = OldIp };

        Result result = await RunAsync(CreateHandler(dns, new FakePublicIpProvider { Ip = NewIp }));

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(1, dns.Updates.Count);
        Assert.AreEqual((DomainName, NewIp), dns.Updates[0]);
    }

    [TestMethod]
    public async Task HandleAsync_RecordMissing_UpdatesRecord()
    {
        FakeDnsProvider dns = new() { CurrentIp = null };

        Result result = await RunAsync(CreateHandler(dns, new FakePublicIpProvider { Ip = NewIp }));

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(1, dns.Updates.Count);
    }

    [TestMethod]
    public async Task HandleAsync_IpMatches_DoesNotUpdate()
    {
        FakeDnsProvider dns = new() { CurrentIp = NewIp };

        Result result = await RunAsync(CreateHandler(dns, new FakePublicIpProvider { Ip = NewIp }));

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(0, dns.Updates.Count);
    }

    [TestMethod]
    public async Task HandleAsync_QueriesRecordWithPublicIpAddressFamily()
    {
        FakeDnsProvider dns = new() { CurrentIp = NewIp };
        IPAddress ipv6 = IPAddress.Parse("2001:db8::1");

        await RunAsync(CreateHandler(dns, new FakePublicIpProvider { Ip = ipv6 }));

        Assert.AreEqual(DomainName, dns.QueriedName);
        Assert.AreEqual(AddressFamily.InterNetworkV6, dns.QueriedFamily);
    }

    [TestMethod]
    public async Task HandleAsync_RecordLookupFails_DoesNotUpdateAndDoesNotThrow()
    {
        FakeDnsProvider dns = new() { GetFailure = new HttpRequestException("403") };

        Result result = await RunAsync(CreateHandler(dns, new FakePublicIpProvider { Ip = NewIp }));

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(0, dns.Updates.Count);
    }

    [TestMethod]
    public async Task HandleAsync_UpdateFails_DoesNotThrow()
    {
        FakeDnsProvider dns = new() { CurrentIp = OldIp, UpdateFailure = new HttpRequestException("403") };

        Result result = await RunAsync(CreateHandler(dns, new FakePublicIpProvider { Ip = NewIp }));

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(0, dns.Updates.Count);
    }

    private sealed class FakePublicIpProvider : IPublicIpProvider
    {
        public IPAddress Ip { get; init; } = IPAddress.Loopback;

        public Task<IPAddress> GetPublicIpAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Ip);
        }
    }

    private sealed class FakeDnsProviderFactory(IDnsProvider provider) : IDnsProviderFactory
    {
        public IDnsProvider GetProvider(ProviderType providerType) => provider;
    }

    private sealed class FakeDomainRepository(IReadOnlyCollection<Domain> domains) : IDomainRepository
    {
        public void Add(Domain domain) => throw new NotSupportedException();

        public Task CreateAsync(Domain domain, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<Domain?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task UpdateAsync(Domain domain, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<Boolean> DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<IReadOnlyCollection<Domain>> GetAllWithAccountsAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(domains);
        }
    }

    private sealed class FakeDnsProvider : IDnsProvider
    {
        public IPAddress? CurrentIp { get; init; }
        public Exception? GetFailure { get; init; }
        public Exception? UpdateFailure { get; init; }
        public String? QueriedName { get; private set; }
        public AddressFamily? QueriedFamily { get; private set; }
        public List<(String Name, IPAddress Ip)> Updates { get; } = [];

        public Task<IPAddress?> GetCurrentRecordIpAsync(DnsRecordContext context, AddressFamily? addressFamily = null,
            CancellationToken cancellationToken = default)
        {
            QueriedName = context.RecordName;
            QueriedFamily = addressFamily;
            return GetFailure is null ? Task.FromResult(CurrentIp) : Task.FromException<IPAddress?>(GetFailure);
        }

        public Task UpdateRecordIpAsync(DnsRecordContext context, IPAddress value,
            CancellationToken cancellationToken = default)
        {
            if (UpdateFailure is not null) return Task.FromException(UpdateFailure);
            Updates.Add((context.RecordName, value));
            return Task.CompletedTask;
        }
    }
}
