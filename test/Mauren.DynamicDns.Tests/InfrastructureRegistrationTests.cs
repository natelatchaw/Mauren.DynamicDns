using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Infrastructure;
using Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Mauren.DynamicDns.Tests;

[TestClass]
public sealed class InfrastructureRegistrationTests
{
    private static IConfiguration CreateConfiguration()
    {
        return new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<String, String?>
        {
            ["DnsProviders:Route53:BaseAddress"] = "https://route53.amazonaws.com/2013-04-01/",
            ["DnsProviders:Route53:ZoneId"] = "Z123",
            ["DnsProviders:Route53:AccessKeyId"] = "AKEY",
            ["DnsProviders:Route53:SecretAccessKey"] = "SECRET",
            ["PublicIpProviders:Ipify:BaseAddress"] = "https://api.ipify.org"
        }).Build();
    }

    private static ServiceProvider BuildProvider(IConfiguration configuration,
        Action<DynamicDnsInfrastructureOptions>? configure = null)
    {
        ServiceCollection services = new();
        services.AddLogging();
        services.AddDynamicDnsInfrastructure(configuration, configure ?? (o =>
        {
            o.DnsProvider = DnsProvider.Route53;
            o.PublicIpProvider = PublicIpProvider.Ipify;
        }));
        return services.BuildServiceProvider();
    }

    [TestMethod]
    public void AddDynamicDnsInfrastructure_ResolvesConfiguredProviders()
    {
        using ServiceProvider provider = BuildProvider(CreateConfiguration());

        Assert.IsInstanceOfType<IpifyPublicIpProvider>(provider.GetRequiredService<IPublicIpProvider>());
        Assert.IsNotNull(provider.GetRequiredService<IDnsProvider>());
    }

    [TestMethod]
    public void AddDynamicDnsInfrastructure_UnknownDnsProvider_Throws()
    {
        Assert.ThrowsExactly<InvalidOperationException>(() => BuildProvider(CreateConfiguration(),
            o => o.DnsProvider = (DnsProvider)99));
    }

    [TestMethod]
    public void AddDynamicDnsInfrastructure_UnknownPublicIpProvider_Throws()
    {
        Assert.ThrowsExactly<InvalidOperationException>(() => BuildProvider(CreateConfiguration(),
            o => o.PublicIpProvider = (PublicIpProvider)99));
    }

    [TestMethod]
    public void AddIpifyInfrastructure_MissingSection_Throws()
    {
        IConfiguration empty = new ConfigurationBuilder().Build();
        ServiceCollection services = new();

        Assert.ThrowsExactly<InvalidOperationException>(() => services.AddIpifyInfrastructure(empty));
    }

    [TestMethod]
    public void IpifyOptions_FormatDefaultsToJson()
    {
        using ServiceProvider provider = BuildProvider(CreateConfiguration());

        Assert.AreEqual("json", provider.GetRequiredService<IOptions<IpifyOptions>>().Value.Format);
    }

    [TestMethod]
    public void IpifyOptions_FormatBindsFromConfiguration()
    {
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(
            CreateConfiguration().AsEnumerable().Append(new KeyValuePair<String, String?>(
                "PublicIpProviders:Ipify:Format", "text"))).Build();

        using ServiceProvider provider = BuildProvider(configuration);

        Assert.AreEqual("text", provider.GetRequiredService<IOptions<IpifyOptions>>().Value.Format);
    }
}