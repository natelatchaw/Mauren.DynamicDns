# Project Issues & Inconsistencies TODO

Generated: `2026-12-07T08:23:52Z`

## Critical / High Severity

### Build, Docker & CI

- [x] **Fix broken Docker
  build** — [src/Mauren.DynamicDns.Host/Dockerfile](src/Mauren.DynamicDns.Host/Dockerfile#L21-L25) omits
  `COPY ["src/Mauren.DynamicDns.Application/Mauren.DynamicDns.Application.csproj", "src/Mauren.DynamicDns.Application/"]`,
  causing `dotnet restore` and [.github/workflows/ci.yml](.github/workflows/ci.yml#L64-L74) to fail.
- [x] **Fix container storage & permissions** — The container runs as non-root `$APP_UID` with relative
  `DataSource=dynamicdns.db` in `/app` and no persistent Data Protection key ring configured, risking write permission
  failures and undecryptable credentials across container restarts.
- [x] **Ignore local SQLite files** — Add `*.db`, `*.db-shm`, `*.db-wal`, and `*.sqlite*` to [.gitignore](.gitignore)
  and [.dockerignore](.dockerignore) (currently `dynamicdns.db`, `dynamicdns.db-shm`, and `dynamicdns.db-wal` exist in
  `src/Mauren.DynamicDns.Host/`).

### Persistence, EF Core & Data Protection

- [ ] **Regenerate EF Core migrations and use
  `MigrateAsync`** — [20261206231306_Initial.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Migrations/20261206231306_Initial.cs)
  and [AppDbContextModelSnapshot.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Migrations/AppDbContextModelSnapshot.cs)
  still define the obsolete `DnsEntries` table instead of `Domains` and `ProviderAccounts`,
  while [Persistence/ServiceCollectionExtensions.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/ServiceCollectionExtensions.cs#L47)
  calls `EnsureCreatedAsync` instead of `MigrateAsync`.
- [ ] **Fix Data Protection purpose string & protector
  allocation** — [EncryptedProviderCredentialConverter.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Converters/EncryptedProviderCredentialConverter.cs#L17)
  uses `nameof(Mauren.DynamicDns)` (which evaluates to `"DynamicDns"`, producing `"DynamicDns.ProviderCredential.v1"`
  instead of `"Mauren.DynamicDns.ProviderCredential.v1"`), and allocates a new protector inside each read/write lambda
  instead of once in the constructor.
- [ ] **Fix `IDataProtectionProvider` capture in
  `AppDbContext.OnModelCreating`** — [AppDbContext.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/AppDbContext.cs#L49)
  captures `IDataProtectionProvider` inside `OnModelCreating` without an `IModelCacheKeyFactory` or
  `IDesignTimeDbContextFactory`,
  and [Persistence/ServiceCollectionExtensions.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/ServiceCollectionExtensions.cs)
  does not call `AddDataProtection()`.
- [ ] **Redact secrets on credential
  records** — [ProviderCredential.cs](src/Mauren.DynamicDns.Core/Entities/ProviderCredential.cs) defines
  `Route53Credential` and `CloudflareCredential` as `record` types without overridden `ToString()`/`PrintMembers`,
  exposing `SecretAccessKey`/`ApiKey` in plaintext if logged or formatted. Also validate against empty/whitespace
  secrets.
- [ ] **Fix `DomainRepository` tracking & double-save bugs**:
    - [DomainRepository.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/DomainRepository.cs#L80-L92)
      (`DeleteAsync`): queries with `AsNoTracking()` and then calls `Domains.Remove(result)` (conflicts if already
      tracked in scope; prefer `ExecuteDeleteAsync` or `FindAsync`).
    - [DomainRepository.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/DomainRepository.cs#L66-L71)
      (`GetByIdAsync`): `FindAsync` does not include `Account`, leaving non-nullable `Domain.Account` (`= null!`)
      unloaded.
    - [DomainRepository.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/DomainRepository.cs#L74-L78)
      (`UpdateAsync`): calls `_dbContext.Update(domain)` and `SaveChangesAsync`,
      while [UpdateDomainCommandHandler.cs](src/Mauren.DynamicDns.Application/Features/Domains/UpdateDomainCommandHandler.cs)
      also calls `SaveChangesAsync` (double save).
    - [IProviderAccountRepository.cs](src/Mauren.DynamicDns.Application/Abstractions/Persistence/IProviderAccountRepository.cs):
      missing `GetByIdAsync`, `UpdateAsync`, `DeleteAsync`, and `SaveChangesAsync`.
- [ ] **Validate connection string & add schema constraints** — Null-check `GetConnectionString("DefaultConnection")`
  in [Persistence/ServiceCollectionExtensions.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/ServiceCollectionExtensions.cs#L24),
  add unique indexes on `Domain.Name` and `ProviderAccount.Name`, and initialize `AppDbContext` `DbSet` properties
  (`= null!;` or `=> Set<T>()`).

### Background Job & DNS Sync

- [ ] **Re-enable and wire Quartz background job to
  persistence** — [Program.cs](src/Mauren.DynamicDns.Host/Program.cs#L77-L78) has an early `return;` inside `AddQuartz`
  (`CS0162`).
  Wire [UpdateDnsRecordJob.cs](src/Mauren.DynamicDns.Host/Jobs/UpdateDnsRecordJob.cs), [Route53DnsProvider.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Route53DnsProvider.cs),
  and [AwsSigV4Handler.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/AwsSigV4Handler.cs) to iterate
  persisted `Domains` and encrypted `ProviderAccounts` instead of single-domain `IConfiguration` options, and implement
  a Cloudflare `IDnsProvider`.

### Host UI Bugs & Broken Routes

- [ ] **Fix `Domains/Delete.razor`** — [Delete.razor](src/Mauren.DynamicDns.Host/Features/Domains/Delete.razor):
    - Line 21: Change `@if (true)` to `@if (Model is not null)` to avoid `EditForm` null-model exceptions.
    - Lines 118–119: Remove stray `return;` before `await Dispatcher.DispatchAsync(command)` (`CS0162`) so deleting a
      domain actually executes.
    - Lines 67–70: Clean up stale `if (Model is not null) return;` left from commented-out `[SupplyParameterFromForm]`.
- [ ] **Fix 404 routes and incomplete pages**:
    - Implement `Features/Providers/Delete.razor` (linked
      from [Providers/Index.razor](src/Mauren.DynamicDns.Host/Features/Providers/Index.razor#L67)).
    - Implement `Features/Settings` page (linked
      from [Layout.razor](src/Mauren.DynamicDns.Host/Features/Shared/Layout.razor#L20)).
    - Finish [Providers/Edit.razor](src/Mauren.DynamicDns.Host/Features/Providers/Edit.razor) (currently a stub that
      throws `ArgumentNullException` when an account is not found instead of rendering `_errorMessage`).
    -
  Wire [ProviderAccountFormFields.razor](src/Mauren.DynamicDns.Host/Features/Providers/Components/ProviderAccountFormFields.razor)
  into [Providers/Create.razor](src/Mauren.DynamicDns.Host/Features/Providers/Create.razor) (component is currently
  unused).

### Application Error Handling

- [ ] **Stop swallowing `OperationCanceledException` and leaking raw exception messages** — Update all 8 command and
  query handlers in `src/Mauren.DynamicDns.Application/Features/` to let `OperationCanceledException` propagate, log
  unexpected exceptions, and return safe user-facing failure messages instead of raw `exception.Message`.

### Route 53 & AWS SigV4

- [ ] **Harden
  `AwsSigV4Handler`** — [AwsSigV4Handler.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/AwsSigV4Handler.cs):
    - Validate `uri.IsAbsoluteUri`.
    - Include non-default ports in the signed `Host` header instead of using `uri.Host`.
    - Avoid duplicating headers on HTTP retries (`TryAddWithoutValidation`).
    - Avoid consuming non-success response bodies before returning `HttpResponseMessage`.
    - Inject `TimeProvider` instead of hardcoding `DateTime.UtcNow`.
    - Read `IOptionsMonitor<AwsSigV4Options>` (or per-request credentials) instead of caching
      `IOptions<AwsSigV4Options>.Value`, and add `[Required]` / `ValidateOnStart`
      on [AwsSigV4Options.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/AwsSigV4Options.cs).
- [ ] **Fix Route 53 endpoint, parsing, and response model bugs**:
    - [HostedZoneEndpoint.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Endpoints/HostedZoneEndpoint.cs#L19):
      Strip leading `/hostedzone/` prefix if supplied.
    - [RecordSetEndpoint.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Endpoints/RecordSetEndpoint.cs#L49):
      Format `count` with `CultureInfo.InvariantCulture` and validate `count > 0`.
    - [Route53DnsProvider.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Route53DnsProvider.cs): Use
      `IPAddress.TryParse` instead of `IPAddress.Parse`, and handle Alias records (no `<ResourceRecords>`) safely
      instead of treating them as missing and overwriting on `UPSERT`.
    - [ChangeResourceRecordSetsResponse.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Models/ChangeResourceRecordSetsResponse.cs#L40):
      Guard `ChangeInfo.SubmittedAtUtc` against `default(DateTime).ToUniversalTime()` shifting/throwing in UTC+ time
      zones.

---

## Medium Severity & Architectural Inconsistencies

- [ ] **Harden `Result` / `Result<T>`** — [Result.cs](src/Mauren.DynamicDns.Application/Abstractions/Result.cs): Make
  `IsSuccess`/`Error`/`Value` setters `init`/`private`, check `Value is not null` in `TryGetValue` to satisfy
  `[NotNullWhen(true)]`, guard `Failure` against null/empty error messages, and clean up `new` method hiding on
  `Result<T>.Failure`.
- [ ] **Align or remove validation
  pipeline** — [ValidationBehavior.cs](src/Mauren.DynamicDns.Application/Behaviors/ValidationBehavior.cs), [ValidationException.cs](src/Mauren.DynamicDns.Application/Abstractions/Validation/ValidationException.cs), [IValidator.cs](src/Mauren.DynamicDns.Application/Abstractions/Validation/IValidator.cs):
  Decide between `Result.Failure` vs throwing `ValidationException`, avoid double-enumerating `_validators` and
  `errors`, forward `cancellationToken`, preserve `PropertyName` in inner `AggregateException` entries, and make
  `IValidator<T>` public if intended for use (currently dead code with 0 implementations).
- [ ] **Clean up CQRS accessibility & DI registration**:
    - Align visibility
      of [ICommandHandler.cs](src/Mauren.DynamicDns.Application/Abstractions/Messaging/ICommandHandler.cs) (`internal`)
      vs [IQueryHandler.cs](src/Mauren.DynamicDns.Application/Abstractions/Messaging/IQueryHandler.cs) (`public`) and
      handler classes.
    - Reconcile generic `TResult` on `ICommandHandler<TCommand, TResult>` with `Result`-only
      `IDispatcher.DispatchAsync<TCommand>`
      in [IDispatcher.cs](src/Mauren.DynamicDns.Application/Abstractions/Messaging/IDispatcher.cs).
    - Filter out open generic types (`!type.IsGenericTypeDefinition`)
      in [Extensions/ServiceCollectionExtensions.cs](src/Mauren.DynamicDns.Application/Extensions/ServiceCollectionExtensions.cs)
      and consolidate the two `ServiceCollectionExtensions` classes in `Application`.
    - Remove `= default` from the explicit interface method
      in [UpdateDomainCommandHandler.cs](src/Mauren.DynamicDns.Application/Features/Domains/UpdateDomainCommandHandler.cs#L27)
      (`CS1066`).
- [ ] **Tighten `Domain` entity invariants** — [Domain.cs](src/Mauren.DynamicDns.Core/Entities/Domain.cs): Use
  `ThrowIfNullOrWhiteSpace` consistently in the constructor (matching `Rename`), validate `AccountId != Guid.Empty`, and
  clear stale `Account` navigation inside `ChangeAccountId`.
- [ ] **Clean up Ipify & provider options/enums**:
    - Replace bare `Exception` throw
      in [IpifyPublicIpProvider.cs](src/Mauren.DynamicDns.Infrastructure/PublicIpProviders/Ipify/IpifyPublicIpProvider.cs#L44)
      with a specific exception type.
    - Add validation attributes
      to [IpifyOptions.cs](src/Mauren.DynamicDns.Infrastructure/PublicIpProviders/Ipify/IpifyOptions.cs) (currently
      calls `ValidateDataAnnotations().ValidateOnStart()` with none).
    - Deduplicate `DnsProvider` vs `Core.Entities.ProviderType` and handle default enum value `0`
      (`DnsProvider.Route53`, `PublicIpProvider.Ipify`) so unset config doesn't silently select a provider.
- [ ] **Fix Host UI & Razor inconsistencies**:
    - Fix broken viewport `<meta>` tag in [App.razor](src/Mauren.DynamicDns.Host/App.razor#L7)
      (`content="width=device-width, initial-scale=1.0"`).
    - Wire up or remove unused `_successMessage` fields (`CS0649`)
      in [Domains/Index.razor](src/Mauren.DynamicDns.Host/Features/Domains/Index.razor#L73)
      and [Providers/Index.razor](src/Mauren.DynamicDns.Host/Features/Providers/Index.razor#L87).
    - Fix `<TableColumn Scope="Row">` without `IsHeader="true"` (silently drops `scope="row"`), add `d-flex gap-2`
      around Edit/Delete buttons in `Domains/Index.razor`, and display the `Account` column.
    - Rename files to match class
      names: [CloudflareEntryFormModel.cs](src/Mauren.DynamicDns.Host/Features/Providers/Cloudflare/CloudflareEntryFormModel.cs)
      (`CloudflareAccountFormModel`)
      and [Route53EntryFormModel.cs](src/Mauren.DynamicDns.Host/Features/Providers/Route53/Route53EntryFormModel.cs)
      (`Route53AccountFormModel`).
    - Add `required` modifier to `[EditorRequired]` parameters
      in [DomainFormFields.razor](src/Mauren.DynamicDns.Host/Features/Domains/Components/DomainFormFields.razor) and
      standardize `.form-floating` vs `.form-label` across form field components.
    - Align parameter name `account` vs `providerAccount`
      between [IProviderAccountRepository.cs](src/Mauren.DynamicDns.Application/Abstractions/Persistence/IProviderAccountRepository.cs)
      and [ProviderAccountRepository.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/ProviderAccountRepository.cs#L51).

---

## Low Severity — Tests, Config & Hygiene

- [ ] **Expand unit/integration test coverage** — Add tests for `Core` entities, `Application` layer (CQRS dispatcher,
  `ValidationBehavior`, all 8 handlers), `Infrastructure` persistence/encryption/repositories, and `Host`
  startup/forms/UI.
- [ ] **Fix existing test suite issues**:
    - Remove duplicate test
      in [Route53DnsProviderTests.cs](test/Mauren.DynamicDns.Tests/Route53DnsProviderTests.cs#L119-L137).
    - Eliminate midnight UTC wall-clock flakiness
      in [AwsSigV4HandlerTests.cs](test/Mauren.DynamicDns.Tests/AwsSigV4HandlerTests.cs#L130-L145) (using
      `TimeProvider`).
    - Cover the remaining 4 of 12 environment variables
      in [ShortEnvironmentVariablesTests.cs](test/Mauren.DynamicDns.Tests/ShortEnvironmentVariablesTests.cs).
    - Rename stale `AddDynamicDnsInfrastructure_*` tests and strengthen assertions
      in [InfrastructureRegistrationTests.cs](test/Mauren.DynamicDns.Tests/InfrastructureRegistrationTests.cs).
    - Align `MSTest.Sdk` version between [global.json](global.json) (`4.5.3`)
      and [Mauren.DynamicDns.Tests.csproj](test/Mauren.DynamicDns.Tests/Mauren.DynamicDns.Tests.csproj) (`4.2.3`).
- [ ] **Update documentation & project config**:
    - Rewrite [README.md](README.md) to reflect the current architecture (Blazor UI, `Application` project, SQLite/EF
      Core, Cloudflare, current DI methods).
    - Add `ConnectionStrings:DefaultConnection`
      to [appsettings.example.json](src/Mauren.DynamicDns.Host/appsettings.example.json).
    - Use or remove unused loggers
      in [Dispatcher.cs](src/Mauren.DynamicDns.Application/Dispatcher.cs), [Route53Client.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Route53Client.cs), [IpifyClient.cs](src/Mauren.DynamicDns.Infrastructure/PublicIpProviders/Ipify/IpifyClient.cs),
      and [IpifyPublicIpProvider.cs](src/Mauren.DynamicDns.Infrastructure/PublicIpProviders/Ipify/IpifyPublicIpProvider.cs).
    - Clean up stale `<_ContentIncludedByDefault Remove="..." />`
      in [Mauren.DynamicDns.Host.csproj](src/Mauren.DynamicDns.Host/Mauren.DynamicDns.Host.csproj), empty
      `Features\Settings` folder entries, unused `@using` directives in `.razor` files, and unused GitLab feeds
      in [NuGet.Config](NuGet.Config).
