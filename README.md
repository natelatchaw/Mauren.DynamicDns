# Mauren.DynamicDns

A lightweight, containerized ASP.NET Core utility that periodically resolves the host's current public IP address and
updates a DNS record in **AWS Route 53**, using **Quartz.NET** for scheduling.

---

## Architecture Overview (Clean Lite)

This project follows a **Clean Lite** architecture, a pragmatic adaptation of Clean Architecture tailored for focused
I/O utilities. Because Dynamic DNS synchronization has minimal domain complexity, the traditional `Domain` and
`Application` layers are merged into a single `Core` project (with the potential to separate back out if the project
grows). This preserves dependency inversion, testability, and swappable external integrations without unnecessary
boilerplate.

### Dependency Flow

```text
+-----------------------------------+
|      Mauren.DynamicDns.Host       |  (ASP.NET Core, Quartz.NET, DI Wiring)
+-----------------+-----------------+
                  |
        +---------+---------+
        |                   |
        v                   v
+---------------+   +-------------------------------+
|     Core      |<--|        Infrastructure         |
| (Interfaces)  |   |      (Ipify, Route 53)        |
+---------------+   +-------------------------------+
        ^
        |
+---------------+
|     Tests     |
+---------------+
```

*Dependencies always point inward toward `Core`. `Core` has zero external framework or SDK dependencies.*

---

## Solution Structure

| Project                                | Responsibility                                                                                                      | References               |
|:---------------------------------------|:--------------------------------------------------------------------------------------------------------------------|:-------------------------|
| **`Mauren.DynamicDns.Core`**           | Provider interfaces (`IPublicIpProvider`, `IDnsProvider`).                                                          | None                     |
| **`Mauren.DynamicDns.Infrastructure`** | Concrete HTTP-based providers: Ipify (public IP) and Route 53 (DNS), plus their options and DI extensions.          | `Core`                   |
| **`Mauren.DynamicDns.Host`**           | The runnable ASP.NET Core application: Quartz job, options, environment variable shim, and the DI composition root. | `Core`, `Infrastructure` |
| **`Mauren.DynamicDns.Tests`**          | Unit tests for the Infrastructure providers.                                                                        | `Infrastructure`         |

---

## Key Components

### 1. Public IP resolution (`IPublicIpProvider`)

Defined in **`Core`**; abstracts how the host's public IP is discovered.

```csharp
public interface IPublicIpProvider
{
    Task<IPAddress> GetPublicIpAsync(CancellationToken cancellationToken = default);
}
```

**Implementations (`Infrastructure`):**

* **`IpifyPublicIpProvider`**: queries the [ipify](https://www.ipify.org) API (`https://api.ipify.org` by default).

### 2. DNS record management (`IDnsProvider`)

Defined in **`Core`**; abstracts reading and updating a DNS record.

```csharp
public interface IDnsProvider
{
    Task<IPAddress?> GetCurrentRecordIpAsync(String recordName, AddressFamily? addressFamily = null,
        CancellationToken cancellationToken = default);

    Task UpdateRecordIpAsync(String recordName, IPAddress value, CancellationToken cancellationToken = default);
}
```

**Implementations (`Infrastructure`):**

* **`Route53DnsProvider`**: reads and upserts `A`/`AAAA` records in a Route 53 hosted zone through the Route 53 REST API
  (via `Mauren.Api.Client`). Requests are signed with AWS Signature Version 4 by `AwsSigV4Handler`; no AWS SDK is
  required.
* **Future providers**: add a class implementing `IDnsProvider` in `Infrastructure` (with its own `DependencyInjection`
  extension and options) and select it in `Host`.

### 3. Update job (`UpdateDnsRecordJob`)

Located in **`Host`** (`Jobs/`). A Quartz `IJob` that:

1. Resolves the current public IP via `IPublicIpProvider`.
2. Reads the record's current IP via `IDnsProvider`.
3. Updates the record only if the IP differs, otherwise exits without calling the update API.

It is decorated for `DisallowConcurrentExecution` (configured in `Program.cs`) so runs never overlap. Errors are logged
and do not stop the schedule.

> **Note:** Cron triggers fire on the next matching time, not at startup. With the default schedule the first check
> occurs within 5 minutes of launch.

### 4. Short environment variable shim (`Host/Shims`)

`ShortEnvironmentVariables.cs` is a self-contained configuration source that maps short names (e.g. `ROUTE53__ZONE_ID`)
onto the full `IConfiguration` keys (e.g. `DnsProviders:Route53:ZoneId`). The configuration structure and options
classes are unchanged; it is wired in with one call at the start of `ConfigureServices`.
See [Environment Variables](#environment-variables).

---

## Provider Selection via DI

Providers are selected in `Mauren.DynamicDns.Host/Program.cs`:

```csharp
services.AddDynamicDnsInfrastructure(configuration, options =>
{
    options.DnsProvider = DnsProvider.Route53;
    options.PublicIpProvider = PublicIpProvider.Ipify;
});
```

The Quartz job is scheduled with `ScheduleJob<UpdateDnsRecordJob>`, using the cron expression from
`DynamicDns:Schedule`, and run by `AddQuartzHostedService`.

---

## Configuration

Configuration uses the standard .NET `IConfiguration` pipeline. In order of increasing precedence: `appsettings.json`,
user-secrets (Development), standard environment variables / command line, then
the [short environment variables](#environment-variables) described below.

`src/Mauren.DynamicDns.Host/appsettings.example.json` is a template of every key:

```json
{
  "DynamicDns": {
    "DomainName": "<ddns-domain-name>",
    "Schedule": "0 */5 * * * ?"
  },
  "DnsProviders": {
    "Route53": {
      "BaseAddress": "https://route53.amazonaws.com/2013-04-01/",
      "ZoneId": "<aws-hosted-zone-id>",
      "Ttl": 300,
      "AccessKeyId": "<aws-access-key-id>",
      "SecretAccessKey": "<aws-secret-access-key>",
      "SessionToken": "",
      "Region": "us-east-1",
      "Service": "route53"
    }
  },
  "PublicIpProviders": {
    "Ipify": {
      "BaseAddress": "https://api.ipify.org"
    }
  }
}
```

For local development keep secrets out of source control:

```bash
cd src/Mauren.DynamicDns.Host
dotnet user-secrets set "DnsProviders:Route53:AccessKeyId" "<key>"
dotnet user-secrets set "DnsProviders:Route53:SecretAccessKey" "<secret>"
```

---

## Environment Variables

Every setting can be supplied with a short environment variable. A set, **non-empty** variable overrides the value from
`appsettings.json`; an unset or empty variable leaves the existing value untouched. Top-level settings have no prefix;
provider settings use `__` between the provider and the field. Names are case-sensitive on Linux.

| Variable                     | Required | Default                                     | Maps to                                | Description                                                                       |
|:-----------------------------|:--------:|:--------------------------------------------|:---------------------------------------|:----------------------------------------------------------------------------------|
| `DOMAIN_NAME`                | **Yes**  | none                                        | `DynamicDns:DomainName`                | Exact DNS record name to keep updated (e.g. `home.example.com`). No wildcards.    |
| `SCHEDULE`                   |    No    | `0 */5 * * * ?`                             | `DynamicDns:Schedule`                  | Quartz cron expression (seconds first; needs `?` in day-of-month or day-of-week). |
| `ROUTE53__ZONE_ID`           | **Yes**  | none                                        | `DnsProviders:Route53:ZoneId`          | Bare hosted zone ID (e.g. `Z123ABC`), not `/hostedzone/...`.                      |
| `ROUTE53__ACCESS_KEY_ID`     | **Yes**  | none                                        | `DnsProviders:Route53:AccessKeyId`     | IAM access key ID.                                                                |
| `ROUTE53__SECRET_ACCESS_KEY` | **Yes**  | none                                        | `DnsProviders:Route53:SecretAccessKey` | IAM secret access key.                                                            |
| `ROUTE53__SESSION_TOKEN`     |    No    | empty                                       | `DnsProviders:Route53:SessionToken`    | Only for temporary STS credentials. Leave unset for long-lived IAM user keys.     |
| `ROUTE53__TTL`               |    No    | `300`                                       | `DnsProviders:Route53:Ttl`             | TTL in seconds for the record.                                                    |
| `ROUTE53__REGION`            |    No    | `us-east-1`                                 | `DnsProviders:Route53:Region`          | SigV4 signing region (Route 53 is global; keep `us-east-1`).                      |
| `ROUTE53__SERVICE`           |    No    | `route53`                                   | `DnsProviders:Route53:Service`         | SigV4 signing service name.                                                       |
| `ROUTE53__BASE_ADDRESS`      |    No    | `https://route53.amazonaws.com/2013-04-01/` | `DnsProviders:Route53:BaseAddress`     | Route 53 API endpoint.                                                            |
| `IPIFY__BASE_ADDRESS`        |    No    | `https://api.ipify.org`                     | `PublicIpProviders:Ipify:BaseAddress`  | Ipify endpoint.                                                                   |
| `IPIFY__FORMAT`              |    No    | `json`                                      | `PublicIpProviders:Ipify:Format`       | Response format requested from Ipify.                                             |

The standard ASP.NET form (e.g. `DnsProviders__Route53__ZoneId`) also works; if both forms are set, the short one wins.
To add a new short name, add one entry to the `Mappings` dictionary in `ShortEnvironmentVariables.cs`.

### AWS IAM permissions

Use a dedicated IAM user with the minimum policy, ideally scoped to your zone:

```json
{
  "Version": "2012-10-17",
  "Statement": [{
    "Effect": "Allow",
    "Action": ["route53:ListResourceRecordSets", "route53:ChangeResourceRecordSets"],
    "Resource": "arn:aws:route53:::hostedzone/<ZONE_ID>"
  }]
}
```

---

## Running with Docker

The `Host` project runs as a stateless container configured entirely by environment variables. The Docker build context
must be the repository root:

```bash
docker build -f src/Mauren.DynamicDns.Host/Dockerfile -t mauren-dynamic-dns .
```

```bash
docker run -d \
  --name mauren-dynamic-dns \
  -e DOMAIN_NAME="home.example.com" \
  -e SCHEDULE="0 */5 * * * ?" \
  -e ROUTE53__ZONE_ID="Z1234567890ABC" \
  -e ROUTE53__ACCESS_KEY_ID="your-key" \
  -e ROUTE53__SECRET_ACCESS_KEY="your-secret" \
  ghcr.io/<owner>/mauren-dynamic-dns:latest
```

The image is multi-arch (`linux/amd64`, `linux/arm64`) and exposes ports 8080/8081 (the app serves no endpoints; Quartz
runs in the background).

---

## Continuous Integration

`.github/workflows/ci.yml` runs on pushes and pull requests:

1. **test**: restore, build, and run the test suite (`dotnet test --solution Mauren.DynamicDns.slnx`).
2. **docker**: after tests pass, builds the multi-arch image and, on non-PR events, pushes it to GitHub Container
   Registry (`ghcr.io`) with `latest` (default branch), semver, and commit SHA tags using `GITHUB_TOKEN`. Set the
   package visibility in GitHub after the first push.

---

## Troubleshooting

* **403 Forbidden from Route 53**: usually IAM permissions, a wrong `ZoneId`, or a leftover placeholder `SessionToken`.
  `AwsSigV4Handler` logs the AWS error status and body as a warning on any non-success response.
* **Nothing happens at startup**: cron triggers wait for the next scheduled time; lower `SCHEDULE` to test.
* **Startup validation errors**: `DOMAIN_NAME` is required.
