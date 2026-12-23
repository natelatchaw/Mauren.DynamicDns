using Mauren.DynamicDns.Application.Abstractions.Dns;
using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Core.Entities;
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
            ["ConnectionStrings:DefaultConnection"] = "DataSource=:memory:",
            ["DnsProviders:Route53:BaseAddress"] = "https://route53.amazonaws.com/2013-04-01/",
            ["PublicIpProviders:Ipify:BaseAddress"] = "https://api.ipify.org"
        }).Build();
    }

    private static ServiceProvider BuildProvider(IConfiguration configuration,
        Action<DynamicDnsInfrastructureOptions>? configure = null)
    {
        ServiceCollection services = new();
        services.AddLogging();
        services.AddInfrastructureServices(configuration,
            configure ?? (o => { o.PublicIpProvider = PublicIpProvider.Ipify; }));
        return services.BuildServiceProvider();
    }

    [TestMethod]
    public void AddDynamicDnsInfrastructure_ResolvesConfiguredProviders()
    {
        using ServiceProvider provider = BuildProvider(CreateConfiguration());

        Assert.IsInstanceOfType<IpifyPublicIpProvider>(provider.GetRequiredService<IPublicIpProvider>());
        IDnsProviderFactory factory = provider.GetRequiredService<IDnsProviderFactory>();
        Assert.IsNotNull(factory.GetProvider(ProviderType.Route53));
    }

    [TestMethod]
    public void DnsProviderFactory_UnknownDnsProvider_Throws()
    {
        using ServiceProvider provider = BuildProvider(CreateConfiguration());
        IDnsProviderFactory factory = provider.GetRequiredService<IDnsProviderFactory>();

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => factory.GetProvider((ProviderType)99));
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
