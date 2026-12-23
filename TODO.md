# Project Issues & Inconsistencies TODO

Generated: `2026-12-07T08:23:52Z`
Last Reviewed: `2026-12-08T05:49:00Z`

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

- [x] **Regenerate EF Core migrations and use
  `MigrateAsync`** —
  Regenerated [20261208040808_Initial.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Migrations/20261208040808_Initial.cs)
  and [AppDbContextModelSnapshot.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Migrations/AppDbContextModelSnapshot.cs)
  for `Domains` and `ProviderAccounts` (with unique indexes),
  and [Persistence/ServiceCollectionExtensions.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/ServiceCollectionExtensions.cs#L68)
  now calls `MigrateAsync`.
- [x] **Fix Data Protection purpose string & protector
  allocation** — Replaced `EncryptedProviderCredentialConverter` with singleton
  [CredentialProtector](src/Mauren.DynamicDns.Infrastructure/Persistence/ICredentialProtector.cs#L30-L77), using
  constant purpose `"Mauren.DynamicDns.CredentialProtector.v1"` and creating `IDataProtector` once in the constructor.
- [x] **Fix `IDataProtectionProvider` capture in
  `AppDbContext.OnModelCreating`** — Removed `IDataProtectionProvider` from
  [AppDbContext.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/AppDbContext.cs) by mapping dedicated persistence
  entities (`DomainEntity` / `ProviderAccountEntity`) and encrypting via `ICredentialProtector` in repositories;
  [Persistence/ServiceCollectionExtensions.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/ServiceCollectionExtensions.cs#L36-L37)
  now calls `AddDataProtection()` and registers `ICredentialProtector`.
- [x] **Redact secrets on credential
  records** — Overrode `PrintMembers` and added `ThrowIfNullOrWhiteSpace` validation on `Route53Credential` and
  `CloudflareCredential` in [ProviderCredential.cs](src/Mauren.DynamicDns.Core/Entities/ProviderCredential.cs), added
  `[SecretData]` / [DataTaxonomy.cs](src/Mauren.DynamicDns.Core/Compliance/DataTaxonomy.cs), and enabled
  `Microsoft.Extensions.Compliance.Redaction` in [Program.cs](src/Mauren.DynamicDns.Host/Program.cs#L30-L34).
- [x] **Fix repository tracking, double-save & missing `IProviderAccountRepository` methods**:
    - [x] [DomainRepository.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/DomainRepository.cs#L100-L105)
      (`DeleteAsync`): switched to `ExecuteDeleteAsync`.
    - [x] [DomainRepository.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/DomainRepository.cs#L66-L85)
      (`GetByIdAsync`): uses `.AsNoTracking().Include(domain => domain.Account)` and hydrates `Domain.Account`.
    - [x] [DomainRepository.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/DomainRepository.cs#L88-L96)
      (`UpdateAsync`): removed duplicate `SaveChangesAsync` so
      [UpdateDomainCommandHandler.cs](src/Mauren.DynamicDns.Application/Features/Domains/UpdateDomainCommandHandler.cs#L40-L41)
      only saves once.
    - [x] [IProviderAccountRepository.cs](src/Mauren.DynamicDns.Application/Abstractions/Persistence/IProviderAccountRepository.cs)
      & [ProviderAccountRepository.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/ProviderAccountRepository.cs):
      implemented `GetByIdAsync`, `UpdateAsync`, `DeleteAsync`, and `SaveChangesAsync`, and
      [CreateProviderAccountCommandHandler.cs](src/Mauren.DynamicDns.Application/Features/Providers/CreateProviderAccountCommandHandler.cs#L33-L34)
      now calls `SaveChangesAsync`.
- [x] **Validate connection string & add schema constraints**:
    - [x] Added null/whitespace check on `GetConnectionString("DefaultConnection")`
      in [Persistence/ServiceCollectionExtensions.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/ServiceCollectionExtensions.cs#L26-L29).
    - [x] Added unique indexes on `DomainEntity.Name` and `ProviderAccountEntity.Name`
      in [DomainEntityConfiguration.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Configurations/DomainEntityConfiguration.cs#L25-L26)
      and [ProviderAccountEntityConfiguration.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Configurations/ProviderAccountEntityConfiguration.cs#L26-L27).
    - [x] Initialized [AppDbContext.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/AppDbContext.cs#L21-L26)
      `DbSet`
      properties via `=> Set<T>()`.

### Background Job & DNS Sync

- [ ] **Re-enable and wire Quartz background job to
  persistence** — [Program.cs](src/Mauren.DynamicDns.Host/Program.cs#L98-L99) has an early `return;` inside `AddQuartz`
  (`CS0162`).
  Wire [UpdateDnsRecordJob.cs](src/Mauren.DynamicDns.Host/Jobs/UpdateDnsRecordJob.cs), [Route53DnsProvider.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Route53DnsProvider.cs),
  and [AwsSigV4Handler.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/AwsSigV4Handler.cs) to iterate
  persisted `Domains` and encrypted `ProviderAccounts` instead of single-domain `IConfiguration` options, and implement
  a Cloudflare `IDnsProvider`.

### Host UI Bugs & Broken Routes

- [x] **Fix `Domains/Delete.razor`** — [Delete.razor](src/Mauren.DynamicDns.Host/Features/Domains/Delete.razor):
    - [x] Line 21: Changed `@if (true)` to `@if (Model is not null)`.
    - [x] Removed stray `return;` before `await Dispatcher.DispatchAsync(command)` (`CS0162`).
    - [x] Cleaned up stale `if (Model is not null) return;`.
- [ ] **Fix 404 routes and incomplete pages**:
    - [ ] Implement `Features/Providers/Delete.razor` (linked
      from [Providers/Index.razor](src/Mauren.DynamicDns.Host/Features/Providers/Index.razor#L67)) and corresponding
      delete/update provider account commands in `Application/Features/Providers/`.
    - [ ] Implement `Features/Settings` page (linked
      from [Layout.razor](src/Mauren.DynamicDns.Host/Features/Shared/Layout.razor#L20)).
    - [ ] Finish [Providers/Edit.razor](src/Mauren.DynamicDns.Host/Features/Providers/Edit.razor) (currently a stub that
      throws `ArgumentNullException` when an account is not found instead of rendering `_errorMessage`).
    - [ ] 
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
    - [x] Validate `uri.IsAbsoluteUri`
      ([AwsSigV4Handler.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/AwsSigV4Handler.cs#L61-L65)).
    - [x] Include non-default ports in the signed `Host` header via `uri.Authority`
      ([AwsSigV4Handler.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/AwsSigV4Handler.cs#L70-L80)).
    - [x] Inject `TimeProvider` instead of hardcoding `DateTime.UtcNow`
      ([AwsSigV4Handler.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/AwsSigV4Handler.cs#L33-L53), [Route53/DependencyInjection.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/DependencyInjection.cs#L49)).
    - [x] Read `IOptionsMonitor<AwsSigV4Options>.CurrentValue` instead of caching `IOptions<AwsSigV4Options>.Value`
      ([AwsSigV4Handler.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/AwsSigV4Handler.cs#L33-L67)).
    - [ ] Avoid duplicating headers on HTTP retries (remove existing `x-amz-date`, `x-amz-content-sha256`,
      `x-amz-security-token`, and `Authorization` headers before `TryAddWithoutValidation`).
    - [ ] Avoid consuming non-success response bodies before returning `HttpResponseMessage`
      ([AwsSigV4Handler.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/AwsSigV4Handler.cs#L108-L111)).
    - [ ] Add `[Required]` / `ValidateDataAnnotations().ValidateOnStart()`
      on [AwsSigV4Options.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/AwsSigV4Options.cs)
      and [Route53/DependencyInjection.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/DependencyInjection.cs#L40).
- [ ] **Fix Route 53 endpoint, parsing, and response model bugs**:
    - [ ] [HostedZoneEndpoint.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Endpoints/HostedZoneEndpoint.cs#L19):
      Strip leading `/hostedzone/` prefix if supplied.
    - [ ] [RecordSetEndpoint.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Endpoints/RecordSetEndpoint.cs#L49):
      Format `count` with `CultureInfo.InvariantCulture` and validate `count > 0`.
    - [ ] [Route53DnsProvider.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Route53DnsProvider.cs): Use
      `IPAddress.TryParse` instead of `IPAddress.Parse`, and handle Alias records (no `<ResourceRecords>`) safely
      instead of treating them as missing and overwriting on `UPSERT`.
    - [ ] [ChangeResourceRecordSetsResponse.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Models/ChangeResourceRecordSetsResponse.cs#L40):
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
    - [ ] Align visibility
      of [ICommandHandler.cs](src/Mauren.DynamicDns.Application/Abstractions/Messaging/ICommandHandler.cs) (`internal`)
      vs [IQueryHandler.cs](src/Mauren.DynamicDns.Application/Abstractions/Messaging/IQueryHandler.cs) (`public`) and
      handler classes.
    - [ ] Reconcile generic `TResult` on `ICommandHandler<TCommand, TResult>` with `Result`-only
      `IDispatcher.DispatchAsync<TCommand>`
      in [IDispatcher.cs](src/Mauren.DynamicDns.Application/Abstractions/Messaging/IDispatcher.cs).
    - [ ] Filter out open generic types (`!type.IsGenericTypeDefinition`)
      in [Extensions/ServiceCollectionExtensions.cs](src/Mauren.DynamicDns.Application/Extensions/ServiceCollectionExtensions.cs)
      and consolidate the two `ServiceCollectionExtensions` classes in `Application`.
    - [ ] Remove `= default` from the explicit interface method
      in [UpdateDomainCommandHandler.cs](src/Mauren.DynamicDns.Application/Features/Domains/UpdateDomainCommandHandler.cs#L28)
      (`CS1066`).
- [ ] **Align repository `CreateAsync` save semantics & tighten entity invariants**:
    - [x] [Domain.cs](src/Mauren.DynamicDns.Core/Entities/Domain.cs): Uses `ThrowIfNullOrWhiteSpace` in constructor and
      clears stale `Account` navigation inside `ChangeAccountId`.
    - [ ] Validate `AccountId != Guid.Empty` in [Domain.cs](src/Mauren.DynamicDns.Core/Entities/Domain.cs) constructor
      and `ChangeAccountId`.
    - [ ] Align `CreateAsync` `SaveChangesAsync` convention between
      [DomainRepository.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/DomainRepository.cs#L58-L63)
      (saves inside `CreateAsync`) and
      [ProviderAccountRepository.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/ProviderAccountRepository.cs#L60-L67)
      (relies on caller calling `SaveChangesAsync`), and use `ThrowIfNullOrWhiteSpace` in
      [ProviderAccountEntity.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Entities/ProviderAccountEntity.cs#L61-L82)
      `Rename`/`SetEncryptedCredential`.
- [ ] **Clean up Ipify & provider options/enums**:
    - [ ] Replace bare `Exception` throw
      in [IpifyPublicIpProvider.cs](src/Mauren.DynamicDns.Infrastructure/PublicIpProviders/Ipify/IpifyPublicIpProvider.cs#L44)
      with a specific exception type.
    - [ ] Add validation attributes
      to [IpifyOptions.cs](src/Mauren.DynamicDns.Infrastructure/PublicIpProviders/Ipify/IpifyOptions.cs) (currently
      calls `ValidateDataAnnotations().ValidateOnStart()` with none).
    - [ ] Deduplicate `DnsProvider` vs `Core.Entities.ProviderType` and handle default enum value `0`
      (`DnsProvider.Route53`, `PublicIpProvider.Ipify`) so unset config doesn't silently select a provider.
- [ ] **Fix Host UI & Razor inconsistencies**:
    - [ ] Fix broken viewport `<meta>` tag in [Components/App.razor](src/Mauren.DynamicDns.Host/Components/App.razor#L5)
      (`content="width=device-width, initial-scale=1.0"`).
    - [ ] Wire up or remove unused `_successMessage` fields (`CS0649`)
      in [Domains/Index.razor](src/Mauren.DynamicDns.Host/Features/Domains/Index.razor#L75)
      and [Providers/Index.razor](src/Mauren.DynamicDns.Host/Features/Providers/Index.razor#L90).
    - [ ] Fix `<TableColumn Scope="Row">` without `IsHeader="true"` (silently drops `scope="row"`), add `d-flex gap-2`
      around Edit/Delete buttons in `Domains/Index.razor`, and display the `Account` column.
    - [ ] Rename files to match class
      names: [CloudflareEntryFormModel.cs](src/Mauren.DynamicDns.Host/Features/Providers/Cloudflare/CloudflareEntryFormModel.cs)
      (`CloudflareAccountFormModel`)
      and [Route53EntryFormModel.cs](src/Mauren.DynamicDns.Host/Features/Providers/Route53/Route53EntryFormModel.cs)
      (`Route53AccountFormModel`).
    - [ ] Add `required` modifier to `[EditorRequired]` parameters
      in [DomainFormFields.razor](src/Mauren.DynamicDns.Host/Features/Domains/Components/DomainFormFields.razor) and
      standardize `.form-floating` vs `.form-label` across form field components.
    - [x] Aligned parameter name `providerAccount`
      between [IProviderAccountRepository.cs](src/Mauren.DynamicDns.Application/Abstractions/Persistence/IProviderAccountRepository.cs#L32)
      and [ProviderAccountRepository.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/ProviderAccountRepository.cs#L60).

---

## Low Severity — Tests, Config & Hygiene

- [ ] **Expand unit/integration test coverage** — Add tests for `Core` entities, `Application` layer (CQRS dispatcher,
  `ValidationBehavior`, all 8 handlers), `Infrastructure` persistence/encryption/repositories, and `Host`
  startup/forms/UI.
- [ ] **Fix existing test suite issues**:
    - [ ] Remove duplicate test
      in [Route53DnsProviderTests.cs](test/Mauren.DynamicDns.Tests/Route53DnsProviderTests.cs#L119-L137).
    - [x] Eliminated wall-clock flakiness
      in [AwsSigV4HandlerTests.cs](test/Mauren.DynamicDns.Tests/AwsSigV4HandlerTests.cs) using `FakeTimeProvider`
      (`Microsoft.Extensions.TimeProvider.Testing`) and added non-default port & relative URI tests.
    - [ ] Cover the remaining 4 of 12 environment variables
      in [ShortEnvironmentVariablesTests.cs](test/Mauren.DynamicDns.Tests/ShortEnvironmentVariablesTests.cs).
    - [ ] Rename stale `AddDynamicDnsInfrastructure_*` tests and strengthen assertions
      in [InfrastructureRegistrationTests.cs](test/Mauren.DynamicDns.Tests/InfrastructureRegistrationTests.cs).
    - [ ] Align `MSTest.Sdk` version between [global.json](global.json) (`4.5.3`)
      and [Mauren.DynamicDns.Tests.csproj](test/Mauren.DynamicDns.Tests/Mauren.DynamicDns.Tests.csproj) (`4.2.3`).
- [ ] **Update documentation & project config**:
    - [ ] Rewrite [README.md](README.md) to reflect the current architecture (Blazor UI, `Application` project,
      SQLite/EF
      Core, Cloudflare, current DI methods).
    - [ ] Add `ConnectionStrings:DefaultConnection`
      to [appsettings.example.json](src/Mauren.DynamicDns.Host/appsettings.example.json).
    - [ ] Use or remove unused loggers
      in [Dispatcher.cs](src/Mauren.DynamicDns.Application/Dispatcher.cs), [Route53Client.cs](src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Route53Client.cs), [IpifyClient.cs](src/Mauren.DynamicDns.Infrastructure/PublicIpProviders/Ipify/IpifyClient.cs),
      and [IpifyPublicIpProvider.cs](src/Mauren.DynamicDns.Infrastructure/PublicIpProviders/Ipify/IpifyPublicIpProvider.cs).
    - [ ] Clean up stale `<_ContentIncludedByDefault Remove="..." />`
      in [Mauren.DynamicDns.Host.csproj](src/Mauren.DynamicDns.Host/Mauren.DynamicDns.Host.csproj), empty
      `Features\Settings` folder entries, unused `@using` directives in `.razor` files, unused GitLab feeds
      in [NuGet.Config](NuGet.Config), `static` modifier
      on [DataTaxonomy.cs](src/Mauren.DynamicDns.Core/Compliance/DataTaxonomy.cs#L8),
      and the `domain` lambda parameter name
      in [ProviderAccountRepository.cs](src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/ProviderAccountRepository.cs#L74).
