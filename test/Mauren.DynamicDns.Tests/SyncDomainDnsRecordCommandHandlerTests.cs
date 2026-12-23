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
public sealed class SyncDomainDnsRecordCommandHandlerTests
{
    private const String DomainName = "home.example.com";
    private const String ZoneId = "Z123456";

    private static readonly IPAddress NewIp = IPAddress.Parse("203.0.113.10");
    private static readonly IPAddress OldIp = IPAddress.Parse("198.51.100.1");

    [TestMethod]
    public async Task HandleAsync_DomainNotFound_ReturnsFailure()
    {
        FakeDnsProvider dns = new();
        SyncDomainDnsRecordCommandHandler handler = new(
            NullLogger<SyncDomainDnsRecordCommandHandler>.Instance,
            new FakeDnsProviderFactory(dns),
            new FakePublicIpProvider { Ip = NewIp },
            new FakeDomainRepository(null));

        Result result = await RunAsync(handler, Guid.NewGuid());

        Assert.IsTrue(result.IsFailure);
        Assert.AreEqual("Domain.NotFound", result.Error?.Code);
    }

    [TestMethod]
    public async Task HandleAsync_DomainMissingAccount_ReturnsFailure()
    {
        Domain domain = new(DomainName, Guid.NewGuid(), ZoneId);
        FakeDnsProvider dns = new();
        SyncDomainDnsRecordCommandHandler handler = new(
            NullLogger<SyncDomainDnsRecordCommandHandler>.Instance,
            new FakeDnsProviderFactory(dns),
            new FakePublicIpProvider { Ip = NewIp },
            new FakeDomainRepository(domain));

        Result result = await RunAsync(handler, domain.Id);

        Assert.IsTrue(result.IsFailure);
        Assert.AreEqual("Domain.NotFound", result.Error?.Code);
    }

    [TestMethod]
    public async Task HandleAsync_IpDiffers_UpdatesRecord()
    {
        ProviderAccount account = new("Primary", new Route53Credential("AKIA_TEST", "SECRET_TEST"));
        Domain domain = new(DomainName, account, ZoneId);
        FakeDnsProvider dns = new() { CurrentIp = OldIp };
        SyncDomainDnsRecordCommandHandler handler = new(
            NullLogger<SyncDomainDnsRecordCommandHandler>.Instance,
            new FakeDnsProviderFactory(dns),
            new FakePublicIpProvider { Ip = NewIp },
            new FakeDomainRepository(domain));

        Result result = await RunAsync(handler, domain.Id);

        Assert.IsTrue(result.IsSuccess);
        Assert.HasCount(1, dns.Updates);
        Assert.AreEqual((DomainName, NewIp), dns.Updates[0]);
    }

    [TestMethod]
    public async Task HandleAsync_IpMatches_DoesNotUpdate()
    {
        ProviderAccount account = new("Primary", new Route53Credential("AKIA_TEST", "SECRET_TEST"));
        Domain domain = new(DomainName, account, ZoneId);
        FakeDnsProvider dns = new() { CurrentIp = NewIp };
        SyncDomainDnsRecordCommandHandler handler = new(
            NullLogger<SyncDomainDnsRecordCommandHandler>.Instance,
            new FakeDnsProviderFactory(dns),
            new FakePublicIpProvider { Ip = NewIp },
            new FakeDomainRepository(domain));

        Result result = await RunAsync(handler, domain.Id);

        Assert.IsTrue(result.IsSuccess);
        Assert.IsEmpty(dns.Updates);
    }

    [TestMethod]
    public async Task HandleAsync_RecordLookupFails_DoesNotThrow()
    {
        ProviderAccount account = new("Primary", new Route53Credential("AKIA_TEST", "SECRET_TEST"));
        Domain domain = new(DomainName, account, ZoneId);
        FakeDnsProvider dns = new() { GetFailure = new HttpRequestException("403") };
        SyncDomainDnsRecordCommandHandler handler = new(
            NullLogger<SyncDomainDnsRecordCommandHandler>.Instance,
            new FakeDnsProviderFactory(dns),
            new FakePublicIpProvider { Ip = NewIp },
            new FakeDomainRepository(domain));

        Result result = await RunAsync(handler, domain.Id);

        Assert.IsTrue(result.IsSuccess);
        Assert.IsEmpty(dns.Updates);
    }

    private static Task<Result> RunAsync(SyncDomainDnsRecordCommandHandler handler, Guid domainId)
    {
        return ((ICommandHandler<SyncDomainDnsRecordCommand>)handler).HandleAsync(
            new SyncDomainDnsRecordCommand(domainId),
            CancellationToken.None);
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

    private sealed class FakeDnsProvider : IDnsProvider
    {
        public IPAddress? CurrentIp { get; init; }
        public Exception? GetFailure { get; init; }
        public List<(String Name, IPAddress Value)> Updates { get; } = [];

        public Task<IPAddress?> GetCurrentRecordIpAsync(DnsRecordContext context, AddressFamily? addressFamily = null,
            CancellationToken cancellationToken = default)
        {
            if (GetFailure is not null)
            {
                throw GetFailure;
            }

            return Task.FromResult(CurrentIp);
        }

        public Task UpdateRecordIpAsync(DnsRecordContext context, IPAddress value,
            CancellationToken cancellationToken = default)
        {
            Updates.Add((context.RecordName, value));
            return Task.CompletedTask;
        }
    }

    private sealed class FakeDomainRepository(Domain? domain) : IDomainRepository
    {
        public void Add(Domain entity) => throw new NotSupportedException();

        public Task CreateAsync(Domain entity, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<Domain?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(domain is not null && domain.Id == id ? domain : null);

        public Task UpdateAsync(Domain entity, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<Boolean> DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<IReadOnlyCollection<Domain>>
            GetAllWithAccountsAsync(CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }
}
