using System.Xml.Linq;
using System.Xml.Serialization;
using Mauren.DynamicDns.Infrastructure.DnsProviders.Route53.Models;

namespace Mauren.DynamicDns.Tests;

[TestClass]
public sealed class Route53XmlModelTests
{
    private const String Ns = "https://route53.amazonaws.com/doc/2013-04-01/";

    private const String ListResponseXml = $"""
                                            <?xml version="1.0" encoding="UTF-8"?>
                                            <ListResourceRecordSetsResponse xmlns="{Ns}">
                                              <ResourceRecordSets>
                                                <ResourceRecordSet>
                                                  <Name>home.example.com.</Name>
                                                  <Type>A</Type>
                                                  <TTL>300</TTL>
                                                  <ResourceRecords>
                                                    <ResourceRecord><Value>203.0.113.10</Value></ResourceRecord>
                                                    <ResourceRecord><Value>203.0.113.11</Value></ResourceRecord>
                                                  </ResourceRecords>
                                                </ResourceRecordSet>
                                                <ResourceRecordSet>
                                                  <Name>other.example.com.</Name>
                                                  <Type>AAAA</Type>
                                                  <TTL>60</TTL>
                                                  <ResourceRecords>
                                                    <ResourceRecord><Value>2001:db8::1</Value></ResourceRecord>
                                                  </ResourceRecords>
                                                </ResourceRecordSet>
                                              </ResourceRecordSets>
                                              <IsTruncated>false</IsTruncated>
                                              <MaxItems>100</MaxItems>
                                            </ListResourceRecordSetsResponse>
                                            """;

    private const String ChangeResponseXml = $"""
                                              <?xml version="1.0" encoding="UTF-8"?>
                                              <ChangeResourceRecordSetsResponse xmlns="{Ns}">
                                                <ChangeInfo>
                                                  <Id>/change/C2682N5HXP0BZ4</Id>
                                                  <Status>PENDING</Status>
                                                  <SubmittedAt>2026-12-05T18:00:00.000Z</SubmittedAt>
                                                </ChangeInfo>
                                              </ChangeResourceRecordSetsResponse>
                                              """;

    private static T Deserialize<T>(String xml)
    {
        XmlSerializer serializer = new(typeof(T));
        using StringReader reader = new(xml);
        return (T)serializer.Deserialize(reader)!;
    }

    private static String Serialize<T>(T value)
    {
        XmlSerializer serializer = new(typeof(T));
        using StringWriter writer = new();
        serializer.Serialize(writer, value);
        return writer.ToString();
    }

    [TestMethod]
    public void ListResponse_Deserializes_RecordSets()
    {
        ListResourceRecordSetsResponse response = Deserialize<ListResourceRecordSetsResponse>(ListResponseXml);

        Assert.HasCount(2, response.ResourceRecordSets);
        ResourceRecordSet first = response.ResourceRecordSets[0];
        Assert.AreEqual("home.example.com.", first.Name);
        Assert.AreEqual("A", first.Type);
        Assert.AreEqual(300, first.Ttl);
        Assert.HasCount(2, first.ResourceRecords);
        Assert.AreEqual("203.0.113.10", first.ResourceRecords[0].Value);
        Assert.AreEqual("2001:db8::1", response.ResourceRecordSets[1].ResourceRecords[0].Value);
    }

    [TestMethod]
    public void ListResponse_EmptyRecordSets_DeserializesToEmptyList()
    {
        String xml =
            $"""<ListResourceRecordSetsResponse xmlns="{Ns}"><ResourceRecordSets /></ListResourceRecordSetsResponse>""";

        ListResourceRecordSetsResponse response = Deserialize<ListResourceRecordSetsResponse>(xml);

        Assert.IsEmpty(response.ResourceRecordSets);
    }

    [TestMethod]
    public void ChangeResponse_Deserializes_ChangeInfo()
    {
        ChangeResourceRecordSetsResponse response = Deserialize<ChangeResourceRecordSetsResponse>(ChangeResponseXml);

        Assert.AreEqual("/change/C2682N5HXP0BZ4", response.ChangeInfo.Id);
        Assert.AreEqual("PENDING", response.ChangeInfo.Status);
        Assert.AreEqual(new DateTime(2026, 12, 5, 18, 0, 0, DateTimeKind.Utc), response.ChangeInfo.SubmittedAtUtc);
    }

    [TestMethod]
    public void ChangeRequest_Serializes_ExpectedShape()
    {
        ChangeResourceRecordSetsRequest request = new()
        {
            ChangeBatch = new ChangeBatch
            {
                Changes =
                [
                    new Change
                    {
                        Action = "UPSERT",
                        ResourceRecordSet = new ResourceRecordSet
                        {
                            Name = "home.example.com",
                            Type = "A",
                            Ttl = 300,
                            ResourceRecords = [new ResourceRecord { Value = "203.0.113.10" }]
                        }
                    }
                ]
            }
        };

        XDocument doc = XDocument.Parse(Serialize(request));
        XNamespace ns = Ns;

        Assert.AreEqual(ns + "ChangeResourceRecordSetsRequest", doc.Root!.Name);
        XElement change = doc.Root.Element(ns + "ChangeBatch")!.Element(ns + "Changes")!.Elements(ns + "Change")
            .Single();
        Assert.AreEqual("UPSERT", change.Element(ns + "Action")!.Value);

        XElement recordSet = change.Element(ns + "ResourceRecordSet")!;
        Assert.AreEqual("home.example.com", recordSet.Element(ns + "Name")!.Value);
        Assert.AreEqual("A", recordSet.Element(ns + "Type")!.Value);
        Assert.AreEqual("300", recordSet.Element(ns + "TTL")!.Value);
        Assert.AreEqual(
            "203.0.113.10",
            recordSet.Element(ns + "ResourceRecords")!.Element(ns + "ResourceRecord")!.Element(ns + "Value")!.Value);
    }

    [TestMethod]
    public void ChangeRequest_Action_DefaultsToUpsert()
    {
        Assert.AreEqual("UPSERT", new Change().Action);
    }
}