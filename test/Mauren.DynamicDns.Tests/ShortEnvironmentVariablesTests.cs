using Mauren.DynamicDns.Host.Shims;
using Microsoft.Extensions.Configuration;

namespace Mauren.DynamicDns.Tests;

[TestClass]
[DoNotParallelize]
public sealed class ShortEnvironmentVariablesTests
{
    private static readonly String[] Variables =
    [
        "DOMAIN_NAME", "SCHEDULE", "ROUTE53__ZONE_ID", "ROUTE53__TTL", "ROUTE53__REGION",
        "ROUTE53__ACCESS_KEY_ID", "ROUTE53__SECRET_ACCESS_KEY", "IPIFY__BASE_ADDRESS"
    ];

    [TestInitialize]
    [TestCleanup]
    public void ClearVariables()
    {
        foreach (String name in Variables) Environment.SetEnvironmentVariable(name, null);
    }

    private static IConfiguration Build(params (String Key, String Value)[] baseValues)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(baseValues.Select(v =>
                new KeyValuePair<String, String?>(v.Key, v.Value)))
            .AddShortEnvironmentVariables()
            .Build();
    }

    [TestMethod]
    public void TopLevelVariable_MapsToFullKey()
    {
        Environment.SetEnvironmentVariable("DOMAIN_NAME", "home.example.com");
        Environment.SetEnvironmentVariable("SCHEDULE", "0 0 * * * ?");

        IConfiguration configuration = Build();

        Assert.AreEqual("home.example.com", configuration["DynamicDns:DomainName"]);
        Assert.AreEqual("0 0 * * * ?", configuration["DynamicDns:Schedule"]);
    }

    [TestMethod]
    public void ServiceVariables_MapToProviderSections()
    {
        Environment.SetEnvironmentVariable("ROUTE53__ZONE_ID", "Z123");
        Environment.SetEnvironmentVariable("ROUTE53__ACCESS_KEY_ID", "AKEY");
        Environment.SetEnvironmentVariable("ROUTE53__SECRET_ACCESS_KEY", "SECRET");
        Environment.SetEnvironmentVariable("IPIFY__BASE_ADDRESS", "https://example.test");

        IConfiguration configuration = Build();

        Assert.AreEqual("Z123", configuration["DnsProviders:Route53:ZoneId"]);
        Assert.AreEqual("AKEY", configuration["DnsProviders:Route53:AccessKeyId"]);
        Assert.AreEqual("SECRET", configuration["DnsProviders:Route53:SecretAccessKey"]);
        Assert.AreEqual("https://example.test", configuration["PublicIpProviders:Ipify:BaseAddress"]);
    }

    [TestMethod]
    public void SetVariable_OverridesExistingValue()
    {
        Environment.SetEnvironmentVariable("ROUTE53__TTL", "60");

        IConfiguration configuration = Build(("DnsProviders:Route53:Ttl", "300"));

        Assert.AreEqual("60", configuration["DnsProviders:Route53:Ttl"]);
    }

    [TestMethod]
    public void UnsetVariable_KeepsExistingValue()
    {
        IConfiguration configuration = Build(("DnsProviders:Route53:Region", "us-east-1"));

        Assert.AreEqual("us-east-1", configuration["DnsProviders:Route53:Region"]);
    }

    [TestMethod]
    public void EmptyVariable_KeepsExistingValue()
    {
        Environment.SetEnvironmentVariable("ROUTE53__REGION", "");

        IConfiguration configuration = Build(("DnsProviders:Route53:Region", "us-east-1"));

        Assert.AreEqual("us-east-1", configuration["DnsProviders:Route53:Region"]);
    }

    [TestMethod]
    public void NothingSet_AddsNoKeys()
    {
        IConfiguration configuration = Build();

        Assert.IsFalse(configuration.AsEnumerable().Any());
    }

    [TestMethod]
    public void Variables_BindToSectionsWithoutChangingStructure()
    {
        Environment.SetEnvironmentVariable("ROUTE53__ZONE_ID", "Z999");

        IConfiguration configuration = Build();

        Assert.AreEqual("Z999", configuration.GetSection("DnsProviders:Route53")["ZoneId"]);
    }
}