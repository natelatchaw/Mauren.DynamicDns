# Mauren.DynamicDns

A lightweight, containerized ASP.NET Core & Blazor SSR application that manages DNS provider accounts, synchronized
domains, and per-domain **Quartz.NET** cron schedules, resolving the host's public IP address and updating out-of-date
DNS records.

---

## Architecture Overview

This solution follows **Clean Architecture** with a lightweight **CQRS** pipeline:

```text
+-----------------------------------+
|      Mauren.DynamicDns.Host       |  (Blazor SSR UI, Quartz.NET, DI Root)
+--------+-----------------+--------+
         |                 |
         v                 v
+-----------------+  +-------------------------------+
|   Application   |<-|        Infrastructure         |
|  (CQRS, Rules)  |  | (EF Core/SQLite, Ipify, DNS)  |
+--------+--------+  +---------------+---------------+
         |                           |
         +-------------+-------------+
                       |
                       v
               +---------------+
               |     Core      |
               |   (Entities)  |
               +---------------+
```

*Dependencies point inward toward `Core`. `Core` has no external framework or SDK dependencies.*

---

## Solution Structure

| Project                                | Responsibility                                                                                                                             | References                              |
|:---------------------------------------|:-------------------------------------------------------------------------------------------------------------------------------------------|:----------------------------------------|
| **`Mauren.DynamicDns.Core`**           | Domain entities (`ProviderAccount`, `Domain`, `Schedule`), credentials, and provider abstractions (`IPublicIpProvider`, `IDnsProvider`).   | None                                    |
| **`Mauren.DynamicDns.Application`**    | CQRS `IDispatcher`, validation/exception pipeline behaviors, command/query handlers (`Providers`, `Domains`, `Schedules`), and ports.      | `Core`                                  |
| **`Mauren.DynamicDns.Infrastructure`** | EF Core SQLite persistence (with Data Protection credential encryption), `IpifyPublicIpProvider` (with `IMemoryCache`), and DNS providers. | `Core`, `Application`                   |
| **`Mauren.DynamicDns.Host`**           | Runnable ASP.NET Core host: Blazor SSR UI (`/providers`, `/domains`, `/domains/{id}/schedules`, `/about`), Quartz jobs, and DI wiring.     | `Core`, `Application`, `Infrastructure` |
| **`Mauren.DynamicDns.Tests`**          | MSTest unit tests covering Application handlers, Infrastructure providers, and Host jobs.                                                  | `Infrastructure`, `Host`                |

---

## Key Components

### 1. Public IP resolution (`IPublicIpProvider`)

Defined in **`Core`**; implemented in **`Infrastructure`** by `IpifyPublicIpProvider`:

* Queries the [ipify](https://www.ipify.org) API (`https://api.ipify.org` by default).
* Caches the resolved address in `IMemoryCache` (configurable via `PublicIpProviders:Ipify:CacheDuration`, defaulting to
  1 minute) with a `SemaphoreSlim` lock so concurrent domain jobs share a single lookup.

### 2. DNS record management (`IDnsProvider`)

Defined in **`Core`**; resolved via `IDnsProviderFactory` in **`Infrastructure`**:

* **`Route53DnsProvider`**: reads and upserts `A`/`AAAA` records via the Route 53 REST API, signed with AWS Signature
  Version 4 (`AwsSigV4Handler`).
* **`CloudflareDnsProvider`**: reads and updates DNS records via the Cloudflare API.

### 3. Per-domain scheduling (`Quartz.NET`)

* Each domain can have **0** (inactive) or **multiple** `Schedule` entries stored in SQLite (`Schedules` table).
* `QuartzDomainSyncScheduler` (`Host`) registers one durable `UpdateDnsRecordJob` per domain
  (`JobKey("domain-{domainId}", "dns-sync")` with `DisallowConcurrentExecution`) and one cron `ITrigger` per schedule
  (`TriggerKey("schedule-{scheduleId}", "dns-sync")`).
* `UpdateDnsRecordJob` reads `DomainId` from `MergedJobDataMap` and dispatches `SyncDomainDnsRecordCommand`.

### 4. Web UI (`Host`)

Static SSR Blazor components under `Features/`:

* **`/providers`**: Create, edit, and delete DNS provider accounts (credentials are encrypted at rest via ASP.NET Core
  Data Protection).
* **`/domains`**: Create, edit, and delete synchronized domains.
* **`/domains/{id:guid}/schedules`**: Add and remove Quartz cron schedules for a domain, with preset suggestion chips
  and a link to Quartz 4.x cron documentation.
* **`/about`**: Displays application, runtime, OS, and dependency versions (Quartz.NET, EF Core, SQLite).

---

## Configuration

Configuration uses the standard .NET `IConfiguration` pipeline (`appsettings.json`, user-secrets in Development,
environment variables, and command-line arguments), plus `ShortEnvironmentVariables.cs` (`Host/Shims`) for short env var
aliases.

Key settings:

* `ConnectionStrings:DefaultConnection`: SQLite connection string (auto-migrated on startup via
  `InitializePersistenceAsync`).
* `DataProtection:KeyRingPath`: Optional directory to persist Data Protection keys (recommended in containers).
* `PublicIpProviders:Ipify:BaseAddress` / `Format` / `CacheDuration`: Ipify client and caching options.
* `DnsProviders:Route53:BaseAddress`, `Region`, `Service`, `Ttl` / `DnsProviders:Cloudflare:BaseAddress`: Provider
  defaults.

---

## Running with Docker

The Docker build context must be the repository root:

```bash
docker build -f src/Mauren.DynamicDns.Host/Dockerfile -t mauren-dynamic-dns .
```

The `Dockerfile` defaults `ConnectionStrings__DefaultConnection` to `Data Source=/data/dynamicdns.db`,
`DataProtection__KeyRingPath` to `/data/keys`, and declares `VOLUME ["/data"]`. Mount `/data` to a persistent volume so
both the SQLite database and Data Protection encryption keys survive container recreations:

```bash
docker run -d \
  --name mauren-dynamic-dns \
  -p 8080:8080 \
  -v dynamic-dns-data:/data \
  ghcr.io/<owner>/mauren-dynamic-dns:latest
```

---

## Continuous Integration

`.github/workflows/ci.yml` runs on pushes and pull requests:

1. **test**: restore, build, and run the test suite (`dotnet test --solution Mauren.DynamicDns.slnx`).
2. **docker**: after tests pass, builds the multi-arch image (`linux/amd64`, `linux/arm64`) and pushes it to GitHub
   Container Registry (`ghcr.io`) on non-PR events.
