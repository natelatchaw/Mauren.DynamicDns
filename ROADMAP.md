# Mauren.DynamicDns — Architecture & Engineering Roadmap

> **Snapshot Date:** 2026-12-12
> **Branch:** `feat/multi-provider-dns-management` (commit `db24a83`)
> **Target Framework:** `.NET 11` (`net11.0`)
> **Supersedes:** [`TODO.md`](TODO.md) (consolidates all remaining open items plus a full solution-wide audit across
> `Core`, `Application`, `Infrastructure`, `Host`, `Tests`, CI/CD, and repo configuration)

---

## How to Use This Document (Human + AI Orchestrator Protocol)

### For the Human Developer (Learning & Guided Implementation)

1. Work **top-to-bottom by phase** (`Phase 0` -> `Phase 5`). Earlier phases fix foundational contracts (`Result`, CQRS,
   Unit of Work, Multi-Account DNS abstractions) so later UI and test work does not need rework.
2. Each item has a stable ID (e.g., `P1-2`) you can reference in chat.
3. Update checkboxes (`- [x]`) and the **Current Health Snapshot** as you land PRs/commits so future AI sessions stay
   accurately grounded.

### For the AI Orchestrator / Mentor (READ BEFORE RESPONDING)

> **Core Rule — Mentor, Don't Vibe-Code:**
> The developer prefers to **learn and implement well-architected software themselves**. Unless explicitly instructed to
> edit files directly:
> - Explain the **architectural principle ("why")**, trade-offs, and failure modes first.
> - Provide **targeted interfaces, signatures, small illustrative snippets, and step-by-step checklists** — not full
>   drop-in file rewrites.
> - Review the developer's implementation critically for invariants, edge cases, testability, and Clean Architecture
>   boundaries.
> - **Respect the repository's C# style conventions** in every code sample you show
>   (see [Appendix B: Codebase Conventions](#appendix-b-codebase-conventions)):
>   - Use **explicit types** (no `var`), including explicitly typed lambda parameters.
>   - Use **CLR type names** (`String`, `Boolean`, `Int32`, `Object`) rather than C# aliases (`string`, `bool`, `int`,
>     `object`).
>   - Use **file-scoped namespaces**, `<Nullable>enable</Nullable>`, and XML doc comments with 4-space indentation.

### Quick Prompt Starters

- *"Let's tackle `P1-1` from `ROADMAP.md`. Walk me through the design trade-offs and propose the target
  interfaces/signatures so I can implement it."*
- *"I just implemented `P2-1` — review my changes against the acceptance criteria in `ROADMAP.md` and point out any
  subtle EF Core or concurrency edge cases."*
- *"Help me plan the vertical slice for `P3-2` (Cloudflare provider) — show me how to structure the Strategy + Factory
  without violating Clean Architecture."*

---

## Current Solution Health Snapshot

| Check                 | Status                                        | Details                                                                                                                                                                                                  |
|:----------------------|:----------------------------------------------|:---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Solution Build**    | ⚠️ `src/` builds with **0 Compiler Warnings** | `CS1066`, `CS0162`, `CS0649` cleared; `Directory.Build.props` (`NuGetAuditMode=all`) active; `Tests.csproj` not yet expanded                                                                             |
| **Test Suite**        | ⚠️ **56 / 56 Pass** (narrow coverage)         | All tests cover legacy Route 53 / Ipify / single-domain job / env shim; **0 tests** for `Core`, `Application`, `Persistence`, or `Host` UI/startup                                                       |
| **Security Advisory** | 🔴 **1 Vulnerability Error (`P0-1`)**         | `Microsoft.Bcl.Cryptography 10.0.2` flagged by NuGet security audit (transitive via `Mauren.Api.Client 2.0.0` — fixing upstream)                                                                         |
| **Core Runtime**      | 🔴 **Broken / Disabled**                      | Default startup crashes (`OptionsValidationException` on `DomainName`/`ZoneId`); Quartz scheduling gated behind `DynamicDns:EnableBackgroundSync` at `Program.cs:98`; UI & DB disconnected from DNS sync |
| **CI / Docker**       | ✅ **`linux/arm64` Fixed (`P0-2`)**           | `Dockerfile` creates `/data/keys` in `$BUILDPLATFORM` `build` stage and copies into `final` with `--chown` / `--chmod=700`                                                                               |
| **Git Index Hygiene** | ✅ **Clean (`P0-3`)**                         | 3 `AD` ghost files unstaged; local `dynamicdns.db` removed                                                                                                                                               |

---

## Phase Overview & Recommended Weekly Plan

| Phase       | Theme                                         | Why This Order                                                                                                                          | Items           |
|:------------|:----------------------------------------------|:----------------------------------------------------------------------------------------------------------------------------------------|:----------------|
| **Phase 0** | Immediate Hygiene, Security & Broken CI/Build | Clear security error, CI breakage, git ghosts, and compiler warnings before refactoring                                                 | `P0-1` – `P0-5` |
| **Phase 1** | Core Domain & Application CQRS Foundation     | Lock down entity invariants, `Result`, `IDispatcher`, visibility, error handling, validation, and UoW contract first                    | `P1-1` – `P1-9` |
| **Phase 2** | Persistence, SQLite & Credential Encryption   | Align EF Core repositories/entities/encryption with Phase 1 contracts before wiring DNS sync                                            | `P2-1` – `P2-7` |
| **Phase 3** | Multi-Account DNS Providers & Background Sync | Replace single-tenant static options with multi-account Strategy/Factory, harden Route 53/SigV4/Ipify, add Cloudflare, re-enable Quartz | `P3-1` – `P3-7` |
| **Phase 4** | Host Blazor UI, UX, Accessibility & Security  | Fix 404 routes, incomplete pages, Bootstrap/ARIA bugs, auth/error pipeline, and Docker runtime config                                   | `P4-1` – `P4-9` |
| **Phase 5** | Test Pyramid, Repo Engineering & Docs         | Add missing layer tests, fix existing test flaws, centralize packages/analyzers, harden CI, rewrite `README.md`                         | `P5-1` – `P5-7` |

---

## Phase 0 — Immediate Hygiene, Security & Broken Build/CI

### `P0-1` — Resolve `Microsoft.Bcl.Cryptography 10.0.2` NuGet Security Vulnerability

- [ ] **Severity:** Critical | **Layer:** Dependencies / Security
- **Files & Symbols:** All `*.csproj` files (inspect transitive graph via
  `dotnet list package --include-transitive --vulnerable`)
- **Problem:** Rider / NuGet security audit flags `Microsoft.Bcl.Cryptography 10.0.2` as a known vulnerable package
  (Error severity).
- **Principle / Learning Goal:** *Supply-chain hygiene & transitive dependency pinning.*
- **Design Direction:**
    1. Identify which direct dependency (`Mauren.Api.Client`, `Quartz`, or `Microsoft.*`) pulls
       `Microsoft.Bcl.Cryptography 10.0.2`.
    2. Update the parent package if a patched release exists; otherwise explicitly pin a patched version (best managed
       centrally once `Directory.Packages.props` is added in `P5-5`).
    3. Enable `<NuGetAudit>true</NuGetAudit>` and `<NuGetAuditMode>all</NuGetAuditMode>` in `Directory.Build.props`.
- **Done When:** `dotnet list package --include-transitive --vulnerable` and Rider Problems View report 0 security
  advisories.

### `P0-2` — Fix Broken Multi-Arch (`linux/arm64`) Docker Build in CI

- [x] **Severity:** Critical | **Layer:** CI / Docker
- **Files & Symbols:** `.github/workflows/ci.yml` (`L40-L74`, `L69`), `src/Mauren.DynamicDns.Host/Dockerfile` (`L5-L8`)
- **Problem:** `jobs.docker` builds `platforms: linux/amd64,linux/arm64` on `ubuntu-latest` (`amd64`) without
  `docker/setup-qemu-action`. While `build` uses `--platform=$BUILDPLATFORM`, the `base` stage executes
  `RUN mkdir -p /data/keys && chown -R $APP_UID:$APP_UID /data && chmod 700 /data/keys` inside the target-arch image,
  causing `exec /bin/sh: exec format error` on `arm64`.
- **Principle / Learning Goal:** *Zero-emulation cross-compilation in multi-arch containers.*
- **Design Direction:**
    - **Option A (Preferred — zero QEMU overhead):** Create the empty `/data/keys` directory structure in the
      `$BUILDPLATFORM` build stage and copy it into `final` via
      `COPY --from=build --chown=$APP_UID:$APP_UID --chmod=700 /data /data`, leaving zero `RUN` instructions in the
      target-arch stage.
    - **Option B:** Add `uses: docker/setup-qemu-action@v3` before `docker/setup-buildx-action@v3`.
- **Done When:** Multi-arch build (`linux/amd64,linux/arm64`) succeeds cleanly in CI.

### `P0-3` — Clean Up Git Index Ghost Files (`AD`) & Local SQLite Artifacts

- [x] **Severity:** Medium | **Layer:** Repo / Host
- **Files:** Staged-then-deleted
  `src/Mauren.DynamicDns.Host/Features/Shared/{ModuleLayout,TableBody,TableHeader}.razor`; untracked
  `src/Mauren.DynamicDns.Host/dynamicdns.db`
- **Problem:**
    1. `TableHeader.razor` and `TableBody.razor` sit in the git index (`AD`); committing or restoring them would collide
       with `<TableHeader>` / `<TableBody>` `RenderFragment` parameters in `Features/Shared/Table.razor`.
    2. Default `appsettings.json` uses relative `DataSource=dynamicdns.db`, dropping an untracked SQLite file directly
       in the `Host` source folder.
- **Design Direction:** Unstage the 3 ghost files (`git reset HEAD -- ...`), remove local `dynamicdns.db` from
  `src/Mauren.DynamicDns.Host/`, and move dev SQLite path to a local-only or `App_Data` / temp path (see `P2-6` &
  `P4-8`).
- **Done When:** `git status` shows no `AD` ghost files and no `.db` files in `src/`.

### `P0-4` — Lock Down `NuGet.Config` & `.dockerignore` Security Leaks

- [x] **Severity:** High | **Layer:** Repo / Security / Docker
- **Files & Symbols:** `NuGet.Config` (`L3-L11`), `.dockerignore` (`L4-L5`, `L27-L31`, `L47-L56`)
- **Problem:**
    1. `NuGet.Config` lacks `<packageSourceMapping>` (dependency confusion risk for `Mauren.Api.Client` and unnecessary
       calls to all 3 private GitLab feeds for every NuGet package) and still lists 2 unused feeds
       (`Mauren.Extensions.Plugins`, `Mauren.AspNetCore.Mvc`).
    2. `.dockerignore` lines 27–31 re-include `.git/config` (may contain tokens/email), `.git/HEAD`, `.git/refs/**`, and
       `!**/.gitignore` into the Docker build context, while failing to ignore `appsettings.Development.json`,
       `appsettings.*.Local.json`, and `launchSettings.json`.
- **Principle / Learning Goal:** *Least privilege & supply-chain isolation.*
- **Design Direction:** Remove the 2 unused feeds and add `<packageSourceMapping>` (`Mauren.Api.Client` -> its GitLab
  feed; `*` -> `nuget.org`). Delete `.dockerignore` lines 27–31 and exclude `**/appsettings.Development.json`,
  `**/appsettings.*.Local.json`, `**/appsettings.example.json`, and `**/launchSettings.json`.
- **Done When:** Clean restore works with source mapping enabled; Docker build context excludes `.git` and dev configs.

### `P0-5` — Eliminate All 4 Current Compiler Warnings & Fix `.editorconfig` Root Boundary

- [x] **Severity:** Medium | **Layer:** Solution-wide
- **Files:**
    - `src/Mauren.DynamicDns.Application/Features/Domains/UpdateDomainCommandHandler.cs` (`L28`, `CS1066`)
    - `src/Mauren.DynamicDns.Host/Program.cs` (`L98-L99`, `CS0162` — address in `P3-7` or replace temporary `return;`
      with a feature flag)
    - `src/Mauren.DynamicDns.Host/Features/Domains/Index.razor` (`L75`, `CS0649`)
    - `src/Mauren.DynamicDns.Host/Features/Providers/Index.razor` (`L90`, `CS0649`)
    - `.editorconfig` (`L1`, `L4` vs `L15`), `Mauren.DynamicDns.sln.DotSettings`
- **Problem:** 4 active build warnings exist; `.editorconfig` lacks `root = true` (inherits parent-directory rules
  unpredictably) and duplicates `dotnet_style_predefined_type_for_locals_parameters_members`;
  `Mauren.DynamicDns.sln.DotSettings` is orphaned because the solution is now `Mauren.DynamicDns.slnx`.
- **Design Direction:** Fix `CS1066` and `CS0649`, add `root = true` + deduplicate `.editorconfig` + add `[*]` baseline
  formatting & `.gitattributes`, and rename/prune `Mauren.DynamicDns.sln.DotSettings` ->
  `Mauren.DynamicDns.slnx.DotSettings` (keeping only Rider-specific settings like the `ipify` dictionary entry).
- **Done When:** `dotnet build` completes with **0 warnings** (after `P3-7` removes the `Program.cs` early return).

---

## Phase 1 — Core Domain & Application CQRS Foundation

### `P1-1` — Harden Core Domain Entities, Invariants & Clean Architecture Purity

- [x] **Severity:** High | **Layer:** `Core`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Core/Entities/Domain.cs` (`L16-L47`, `L70-L93`)
    - `src/Mauren.DynamicDns.Core/Entities/ProviderAccount.cs` (`L15-L43`)
    - `src/Mauren.DynamicDns.Core/Entities/ProviderType.cs` (`L6-L17`)
    - `src/Mauren.DynamicDns.Core/Entities/ProviderCredential.cs` (`L2`, `L10-L18`)
    - `src/Mauren.DynamicDns.Core/Compliance/DataTaxonomy.cs` (`L8-L27`)
- **Problem:**
    1. **Invariant bypass:** `ProviderAccount.ProviderType { get; init; }` allows constructing an account where
       `ProviderType != Credential.ProviderType`.
    2. **Weak identity & FK guards:** `Domain` accepts `Guid.Empty` for `AccountId` (constructor & `ChangeAccountId`),
       and `Domain(name, providerAccount)` copies `Guid.Empty` from an unsaved `ProviderAccount`; both entities default
       `Id` to `Guid.Empty`.
    3. **Unnormalized values:** `Domain.Name` does not trim/normalize casing/trailing dot or validate FQDN syntax;
       `ZoneId` accepts whitespace-only strings (`"   "`).
    4. **Default-`0` enum trap:** `ProviderType.Route53 = 0` means `default(ProviderType)` silently resolves to
       Route 53.
    5. **Serializer leak in Core:** `ProviderCredential` carries `[JsonPolymorphic]`, `[JsonDerivedType]`, and
       `[JsonIgnore]` attributes (`System.Text.Json`), coupling domain entities to persistence wire format.
    6. **Minor hygiene:** `DataTaxonomy` is non-static, allocates a new `DataClassification` on every property read, and
       shares a file with `SecretDataAttribute`. Redundant property initializers (`= String.Empty;`, `= null!;`) exist
       on constructor-assigned properties.
- **Principle / Learning Goal:** *Always-Valid Domain Models, Make Illegal States Unrepresentable, and Persistence
  Ignorance.*
- **Design Direction:**
    - Make `ProviderAccount.ProviderType` computed (`=> Credential.ProviderType;`) or `private init;`.
    - Decide an explicit identity strategy (e.g., assign `Guid.CreateVersion7()` in constructors with a
      `Guid? id = null` or factory/rehydration constructor for persistence) and reject `Guid.Empty` on `AccountId`.
    - Add `Unknown = 0` (or start valid members at `1`) on `ProviderType` and guard with `Enum.IsDefined`.
    - Normalize `Domain.Name` (trim, lowercase, canonical trailing-dot policy — consider a `DomainName` value object)
      and normalize blank `ZoneId` to `null`.
    - Move JSON polymorphic serialization metadata into an Infrastructure persistence DTO or custom
      `JsonConverter<ProviderCredential>` so `Core` has zero serialization attributes.
    - Make `DataTaxonomy` a `public static class` with a cached `Secret` property and move `SecretDataAttribute` to its
      own file.
- **Done When:** Illegal entity states cannot be constructed in C#, `Core` has no `System.Text.Json` attributes, and
  unit tests verify every invariant.

### `P1-2` — Redesign `Result` / `Result<T>` with Immutability & Structured `Error`

- [x] **Severity:** High | **Layer:** `Application`
- **Files & Symbols:** `src/Mauren.DynamicDns.Application/Abstractions/Messaging/Result.cs` (`L8-L93`)
- **Problem:**
    1. `IsSuccess`, `Error`, and `Value` have `public set;`, letting callers corrupt invariants.
    2. `Failure("")` / `Failure(null!)` is accepted without validation.
    3. `TryGetValue([NotNullWhen(true)] out T? value)` returns `IsSuccess` without verifying `Value is not null`,
       violating the nullability contract.
    4. Stringly-typed `String? Error` forces UI/HTTP callers to guess whether a failure is `NotFound`, `Validation`,
       `Conflict`, or `Unexpected` (`"Domain not found"` vs `"Provider Account not found"` vs
       `$"Could not find domain {command.Id}"`).
    5. `Result<T>.Failure` hides `Result.Failure` via `new`.
- **Principle / Learning Goal:** *Railway-Oriented Programming & Discriminated Error Semantics.*
- **Design Direction:**
    - Introduce a sealed `Error` record (e.g., `Error(String Code, String Message, ErrorType Type)` with
      `ErrorType { Failure, Validation, NotFound, Conflict }`, plus factory helpers like `Error.NotFound(...)`,
      `Error.Conflict(...)`, `Error.Validation(...)`).
    - Make `Result` / `Result<T>` immutable (`{ get; }`), add `IsFailure => !IsSuccess`, enforce constructor invariants
      (`isSuccess` implies `Error is null`, failure implies `Error is not null`), and fix `TryGetValue`
      (`IsSuccess && Value is not null`).
- **Done When:** `Result` state is immutable, callers can switch on `result.Error.Type`, and nullability contracts are
  provably sound.

### `P1-3` — Stop Swallowing `OperationCanceledException` & Centralize Unexpected Exception Handling

- [x] **Severity:** Critical | **Layer:** `Application`
- **Files & Symbols:** All 8 handlers in `src/Mauren.DynamicDns.Application/Features/Domains/` & `Features/Providers/`
  (`HandleAsync`)
- **Problem:** Every handler wraps its body in
  `catch (Exception exception) { return Result.Failure(exception.Message); }`:
    1. Swallows `OperationCanceledException` / `TaskCanceledException`, turning shutdown/request cancellation into a
       fake failure result.
    2. Discards stack traces and inner exceptions (0 handlers inject `ILogger`).
    3. Leaks raw internal/SQLite/EF Core/crypto exception messages directly to UI users.
    4. Duplicates boilerplate `try/catch` in all 8 handlers.
- **Principle / Learning Goal:** *Cross-Cutting Concerns via Pipeline Behaviors, Cooperative Cancellation, and Safe
  Error Boundaries.*
- **Design Direction:**
    - Strip blanket `try/catch` blocks from all handlers; handlers only return `Result.Failure(Error.NotFound(...))` /
      `Error.Conflict(...)` for expected business outcomes.
    - Add an `ExceptionHandlingBehavior<TRequest, TResult>` (or handle at the Host boundary) that:
        1. Explicitly lets `OperationCanceledException` propagate (`catch (OperationCanceledException) { throw; }`).
        2. Logs unexpected exceptions with structured request metadata (never secrets!).
        3. Returns a safe, sanitized `Result` failure (or rethrows for HTTP 500 handling — pick one consistent strategy
           with `P1-4`).
- **Done When:** Cancelling a `CancellationToken` propagates `OperationCanceledException`; unexpected exceptions are
  logged once with full stack trace and never leak raw internal messages to the UI.

### `P1-4` — Reconcile `ValidationBehavior` with `Result` Pattern & Implement Command Validators

- [x] **Severity:** High | **Layer:** `Application`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Application/Behaviors/ValidationBehavior.cs` (`L12-L57`)
    - `src/Mauren.DynamicDns.Application/Abstractions/Validation/IValidator.cs` (`L8-L19`)
    - `src/Mauren.DynamicDns.Application/Abstractions/Validation/ValidationException.cs` (`L6-L30`)
    - `src/Mauren.DynamicDns.Application/Abstractions/Validation/ValidationError.cs`
- **Problem:**
    1. **Paradigm mismatch:** Handlers return `Result`, yet `ValidationBehavior` throws `ValidationException` (which
       zero Blazor pages catch).
    2. **Dead infrastructure:** Zero `IValidator<T>` implementations exist anywhere in the solution.
    3. **Bugs in `ValidationBehavior` & `ValidationException`:** Double-enumerates `_validators` (`Any()` then
       `SelectMany()`); ignores `cancellationToken`; `ValidationException` inherits `AggregateException`, enumerates
       `errors` twice, and discards `PropertyName` in inner exceptions; `IValidator<T>` is synchronous-only.
- **Principle / Learning Goal:** *Consistent Failure Contracts & Defense-in-Depth Input Validation (UI validation is UX;
  Application validation is the real security/integrity gate).*
- **Design Direction:**
    - Decide cleanly: **Recommended** — return a failed `Result` carrying `IReadOnlyList<ValidationError>` (via a static
      factory or generic constraint on `TResult`) so callers have **one** error-handling path. (If keeping
      `ValidationException`, inherit `Exception` directly, materialize `IReadOnlyList<ValidationError>`, and catch it
      cleanly in Blazor forms.)
    - Make `IValidator<TRequest>` `public`, consider `ValidateAsync(TRequest, CancellationToken)` for async rules (e.g.,
      uniqueness/FK checks), materialize `_validators` once, and implement validators for `CreateDomainCommand`,
      `UpdateDomainCommand`, `DeleteDomainCommand`, `CreateProviderAccountCommand`, and future provider update/delete
      commands.
- **Done When:** Invalid commands are rejected by `ValidationBehavior` with field-level `ValidationError`s, zero
  double-enumerations occur, and tests cover valid + invalid requests.

### `P1-5` — Fix CQRS Visibility, Request Marker Interfaces & `IDispatcher` Design

- [x] **Severity:** High | **Layer:** `Application`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Application/Abstractions/Messaging/ICommandHandler.cs` (`L8`, `internal`)
    - `src/Mauren.DynamicDns.Application/Abstractions/Messaging/IQueryHandler.cs` (`L14`, `public`)
    - `src/Mauren.DynamicDns.Application/Abstractions/Messaging/IPipelineBehavior.cs` (`L8`, `internal`)
    - `src/Mauren.DynamicDns.Application/Abstractions/Messaging/RequestHandlerDelegate.cs` (`L15`, `public`, no
      `CancellationToken`)
    - `src/Mauren.DynamicDns.Application/Abstractions/Messaging/IDispatcher.cs` (`L7-L31`)
    - `src/Mauren.DynamicDns.Application/Dispatcher.cs` (`L11-L85`)
- **Problem:**
    1. **Untestable command handlers:** Command handlers are `public` classes with **explicit** implementations of an
       `internal` `ICommandHandler<,>` interface and no `<InternalsVisibleTo>` — external assemblies (including `Tests`)
       cannot call `HandleAsync` at all!
    2. **No typed command return:** `IDispatcher.DispatchAsync<TCommand>` hardcodes `Result` (cannot return
       `Result<Guid>` from `CreateDomainCommand` / `CreateProviderAccountCommand` even though
       `ICommandHandler<TCommand, TResult>` is generic).
    3. **Weak type safety:** `where TCommand : notnull` allows dispatching arbitrary objects; callers must manually
       specify both `<TQuery, TResult>`.
    4. **Pipeline limitations:** `RequestHandlerDelegate<TResult>()` takes no `CancellationToken` (behaviors cannot pass
       linked timeout/cancellation tokens downstream).
    5. **Dispatcher cleanup:** Unused `_logger`, missing `ArgumentNullException.ThrowIfNull`, duplicated command/query
       pipeline code, `ValueTask` vs `Task` mismatch with `Task`-based repositories.
- **Principle / Learning Goal:** *Compile-Time Contracts (Marker Interfaces), Encapsulation with Testability, and
  Avoiding Premature `ValueTask`.*
- **Design Direction:**
    - Make all abstractions (`ICommand`, `ICommand<TResult>`, `IQuery<TResult>`, `ICommandHandler<...>`,
      `IQueryHandler<...>`, `IPipelineBehavior<,>`, `RequestHandlerDelegate<TResult>`) `public`.
    - Make concrete handlers, `Dispatcher`, and behaviors `internal sealed` (with implicit `HandleAsync`
      implementations) and add `<InternalsVisibleTo Include="Mauren.DynamicDns.Tests" />`.
    - Pass `CancellationToken` in `RequestHandlerDelegate<TResult>(CancellationToken cancellationToken)`.
    - Support `DispatchAsync<TResult>(ICommand<TResult> command, ...)` so `Create*` commands return `Result<Guid>`.
    - Standardize on `Task` unless a genuine sync/cached fast path is planned; extract a private `ExecutePipelineAsync`
      helper in `Dispatcher` and either use `_logger` (or move dispatch logging into a `LoggingBehavior`) or remove it.
- **Done When:** `Tests` can invoke every handler directly; `CreateDomainCommand` and `CreateProviderAccountCommand`
  return `Result<Guid>`; compiler enforces valid command/query types at call sites.

### `P1-6` — Standardize Unit-of-Work Contract & Separate CQRS Read/Write Ports

- [ ] **Severity:** Critical | **Layer:** `Application` / `Infrastructure`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Application/Abstractions/Persistence/IDomainRepository.cs`
    - `src/Mauren.DynamicDns.Application/Abstractions/Persistence/IProviderAccountRepository.cs`
    - `CreateDomainCommandHandler.cs`, `DeleteDomainCommandHandler.cs`, `UpdateDomainCommandHandler.cs`,
      `CreateProviderAccountCommandHandler.cs`
- **Problem:**
    1. **Broken persistence contract:** `UpdateDomainCommandHandler` & `CreateProviderAccountCommandHandler` call
       `SaveChangesAsync`, whereas `CreateDomainCommandHandler` & `DeleteDomainCommandHandler` do not (relying on
       inconsistent repo implementations where `DomainRepository.CreateAsync` auto-saves and
       `ProviderAccountRepository.CreateAsync` doesn't!).
    2. **Per-repo `SaveChangesAsync`:** Putting `SaveChangesAsync` on every repository breaks multi-aggregate
       transactions.
    3. **Upward dependency & CQRS bleed:** `Abstractions.Persistence` imports `Features.Domains` / `Features.Providers`
       to return `DomainSummary`/`ProviderAccountSummary`, mixing read projections with write aggregate repositories.
    4. **Exception-based not-found:** `UpdateAsync` documents throwing `KeyNotFoundException` while handlers use
       `Result`.
- **Principle / Learning Goal:** *Unit of Work Pattern, CQRS Read/Write Segregation, and Acyclic Dependencies.*
- **Design Direction:**
    - Extract `IUnitOfWork` (`Task<Int32> SaveChangesAsync(CancellationToken cancellationToken = default);`) so all
      write repositories only stage changes (`Add`, `Update`, `Remove`) and handlers (or a transaction pipeline
      behavior) commit once via `IUnitOfWork`.
    - Consider splitting read queries (`IDomainQueries` / `IProviderAccountQueries` returning `DomainSummary` /
      `ProviderAccountSummary`) from write repositories (`IDomainRepository` / `IProviderAccountRepository` operating on
      `Domain` / `ProviderAccount`), eliminating unnecessary credential decryption during read/metadata operations.
- **Done When:** Every write operation follows one unambiguous commit rule and no repository silently auto-saves while
  another stages.

### `P1-7` — Add Missing Application Use Cases & Referential Integrity Checks

- [ ] **Severity:** High | **Layer:** `Application`
- **Files:** `src/Mauren.DynamicDns.Application/Features/Providers/`, `Features/Domains/`
- **Problem:**
    1. Missing `UpdateProviderAccountCommand` (+ handler) and `DeleteProviderAccountCommand` (+ handler) despite
       `ProviderAccount.Rename`, `RotateCredential`, and `IProviderAccountRepository.{Update,Delete}Async` existing.
    2. Missing Application-layer DNS sync use case (e.g., `SyncDomainsCommand` / `IDnsSyncService`) — currently
       `IDnsProvider` and `IPublicIpProvider` are unused in `Application` because `Host/Jobs/UpdateDnsRecordJob`
       bypasses `Application`.
    3. `CreateDomainCommandHandler` & `UpdateDomainCommandHandler` never verify that `AccountId` exists or that `Name`
       is unique (relying on raw SQLite exceptions).
    4. `DeleteDomainCommandHandler` always returns `Result.Success()` even when the ID does not exist.
- **Principle / Learning Goal:** *Application Layer as the Single Owner of Use-Case Orchestration & Business Rules.*
- **Design Direction:**
    - Implement `UpdateProviderAccountCommand` (supports renaming + optional credential rotation without overwriting
      secrets when blank) and `DeleteProviderAccountCommand` (checks if any domains reference the account and returns a
      `Conflict` error instead of crashing on FK restriction).
    - Add `ExistsAsync` / `ExistsByNameAsync` checks (or catch unique-constraint conflicts cleanly) in domain
      create/update handlers, and return `Boolean` from delete operations so handlers return `Error.NotFound` when no
      row existed.
    - Add a `SyncDnsRecordsCommand` (see `P3-7`) so both Quartz and a future manual "Sync Now" UI button invoke the
      exact same Application use case.
- **Done When:** Full CRUD exists for both Domains and ProviderAccounts in `Application`, and invalid
  FKs/duplicates/missing IDs produce clean domain `Result` errors.

### `P1-8` — Consolidate & Harden Application DI Registration

- [ ] **Severity:** High | **Layer:** `Application`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Application/ServiceCollectionExtensions.cs`
      (`namespace Microsoft.Extensions.DependencyInjection`)
    - `src/Mauren.DynamicDns.Application/Extensions/ServiceCollectionExtensions.cs`
      (`namespace Mauren.DynamicDns.Application.Extensions`)
- **Problem:** Two `public static class ServiceCollectionExtensions` classes exist in different namespaces (ambiguity
  hazard); both `AddApplicationServices` and `AddCqrsPipeline` are public (calling twice registers
  `ValidationBehavior` & validators twice!); reflection scanning omits `!type.IsGenericTypeDefinition` (breaks on
  open-generic classes); neither checks `ArgumentNullException.ThrowIfNull(services)`.
- **Design Direction:** Merge into one class matching the solution-wide DI naming convention
  (see [Appendix A](#appendix-a-namespace-filename--structure-audit)), keep `AddCqrsPipeline` `private`, filter
  `!type.IsGenericTypeDefinition && !type.ContainsGenericParameters`, use `typeof(Dispatcher).Assembly`, and use
  `TryAddScoped` / `TryAddEnumerable`.
- **Done When:** One clean DI entrypoint in `Application`; calling it twice is idempotent; open-generic types don't
  break startup.

### `P1-9` — Align External Service Port Placement (`IDnsProvider`, `IPublicIpProvider`) & Small `Application` Cleanups

- [ ] **Severity:** Medium | **Layer:** `Core` / `Application`
- **Files:** `Core/IDnsProvider.cs`, `Core/IPublicIpProvider.cs`, `Application.csproj` (`L14`), all 8 handlers
  (`sealed` + constructor null guards), `GetDomainSummaryQueryHandler.cs` (`_domainRepository` -> `_repository`).
- **Problem:** External ports (`IDnsProvider`, `IPublicIpProvider`) sit in `Core` root while persistence ports live in
  `Application.Abstractions.Persistence`; `IDnsProvider` exposes `System.Net.Sockets.AddressFamily` (30+ socket
  families) instead of a `DnsRecordType` (`A`, `Aaaa`); `IPublicIpProvider` XML docs reference `HttpRequestException`;
  handlers/records are unsealed and lack constructor null guards; `Application.csproj` has an empty `Features\Settings\`
  folder.
- **Design Direction:** Move external service ports to `Application.Abstractions` (or unify all ports under one layer),
  replace `AddressFamily?` with a focused `DnsRecordType` enum in `Core`, mark concrete leaf classes/records `sealed`,
  add `ArgumentNullException.ThrowIfNull` to constructors, and remove the empty `<Folder>` entry.
- **Done When:** Port placement is consistent across the architecture and all concrete handlers/records follow uniform
  sealing and null-guard conventions.

---

## Phase 2 — Persistence, SQLite & Credential Encryption

### `P2-1` — Unify Repository Commit Semantics, ID Generation & Delete Handling

- [ ] **Severity:** High | **Layer:** `Infrastructure.Persistence`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/DomainRepository.cs` (`L62-L109`)
    - `src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/ProviderAccountRepository.cs` (`L60-L107`)
- **Problem:**
    1. `DomainRepository.CreateAsync` calls `SaveChangesAsync` internally while `ProviderAccountRepository.CreateAsync`
       and both `UpdateAsync` methods only stage changes.
    2. `CreateAsync` ignores pre-assigned `domain.Id`/`providerAccount.Id`, fails to propagate the DB-generated `Guid`
       back, and calls `AddAsync` instead of synchronous `Add` (unnecessary async overhead for client-side `Guid`
       generation in SQLite).
    3. `DeleteAsync` uses `ExecuteDeleteAsync` (bypasses `ChangeTracker`, executes outside UoW, ignores affected-row
       count, and lets `DeleteBehavior.Restrict` throw raw `SqliteException`).
    4. `UpdateAsync` throws bare message-less `new KeyNotFoundException()`, boxes `Guid` in `Object[] keyValues`, and
       `ProviderAccountRepository.cs:74` has a copy-paste lambda parameter `domain => domain.Id == id`.
- **Principle / Learning Goal:** *EF Core Change Tracking vs Bulk Operations & Predictable Persistence Boundaries.*
- **Design Direction:** Implement `IUnitOfWork` (backed by `AppDbContext`), use synchronous `Add(...)`, preserve or
  return the generated `Guid`, use tracked `Remove` (or explicitly return `Boolean` row-count from `ExecuteDeleteAsync`
  if documented as immediate), include entity type + ID in any exception messages, and fix the `domain =>` typo.
- **Done When:** Both repositories behave identically under `IUnitOfWork`, return/preserve IDs accurately, and are
  backed by SQLite in-memory integration tests (`P5-1`).

### `P2-2` — Fix Hydration Invariant Bug & Avoid Unnecessary Credential Decryption

- [ ] **Severity:** High | **Layer:** `Infrastructure.Persistence`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/ProviderAccountRepository.cs` (`L70-L85`)
    - `src/Mauren.DynamicDns.Infrastructure/Persistence/Repositories/DomainRepository.cs` (`L70-L90`)
- **Problem:**
    1. `ProviderAccountRepository.GetByIdAsync` (`L82`) overwrites `ProviderType = providerAccountEntity.ProviderType`
       via object initializer after constructing `ProviderAccount` from the decrypted credential — silently allowing a
       mismatched DB column vs decrypted credential!
    2. `DomainRepository.GetByIdAsync` unconditionally `.Include(d => d.Account)` and decrypts credentials even when
       only editing domain metadata (`UpdateDomainCommandHandler`). If the Data Protection key ring is ever
       lost/rotated, users can't even view or edit domains.
    3. Missing bulk query (e.g., `GetAllWithAccountsAsync`) needed for scheduled DNS sync without N+1 queries.
- **Design Direction:** Validate `entity.ProviderType == credential.ProviderType` on hydration (throw
  `InvalidOperationException` on corruption) instead of overwriting; keep `DomainRepository.GetByIdAsync` metadata-only
  (no credential decryption) and add a dedicated `GetAllWithAccountsAsync` (or `GetByIdWithAccountAsync`) strictly for
  sync operations.
- **Done When:** Metadata edits work without touching Data Protection keys; mismatched persisted `ProviderType` vs
  credential throws fail-fast; bulk sync query executes in a single SQL `JOIN`.

### `P2-3` — Harden `CredentialProtector` & Fix DI `JsonSerializerOptions` Footgun

- [ ] **Severity:** High | **Layer:** `Infrastructure.Persistence` / Security
- **Files & Symbols:** `src/Mauren.DynamicDns.Infrastructure/Persistence/ICredentialProtector.cs` (`L10-L80`)
- **Problem:**
    1. **Silent DI footgun (`L53-L58`):** `CredentialProtector` accepts
       `JsonSerializerOptions? serializerOptions = null` in its DI constructor. If *any* package or host registers
       `JsonSerializerOptions` in DI, MS.DI silently injects it, changing serialization casing/polymorphism and breaking
       decryption of existing stored credentials!
    2. **Missing guards:** `Protect(null!)` encrypts literal `"null"`; `Unprotect` lacks `ThrowIfNullOrWhiteSpace`.
    3. **API & file hygiene:** `ICredentialProtector` and `CredentialProtector` share one file, are `public` (leaking
       internal persistence detail), and `CredentialProtector` uses explicit interface implementation on a public class.
    4. **Opaque crypto failures:** `CryptographicException` (e.g., missing/rotated key ring) bubbles out without safe
       contextual logging.
- **Principle / Learning Goal:** *Defensive DI Constructors & Crypto Failure Observability.*
- **Design Direction:** Split into separate `internal` files (`ICredentialProtector.cs` + `CredentialProtector.cs`),
  seal `CredentialProtector`, remove `JsonSerializerOptions?` from the constructor in favor of a private
  `static readonly JsonSerializerOptions` dedicated to credential storage, add `ThrowIfNull`/`ThrowIfNullOrWhiteSpace`,
  and log `CryptographicException` with safe non-secret diagnostics.
- **Done When:** External DI registrations of `JsonSerializerOptions` cannot affect credential encryption; round-trip,
  tamper, and null-guard tests pass.

### `P2-4` — Tighten Persistence Entities (`DomainEntity`, `ProviderAccountEntity`) & Mapping Consistency

- [ ] **Severity:** Medium | **Layer:** `Infrastructure.Persistence`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Infrastructure/Persistence/Entities/ProviderAccountEntity.cs` (`L51`, `L63-L87`)
    - `src/Mauren.DynamicDns.Infrastructure/Persistence/Entities/DomainEntity.cs` (`L23-L44`, `L61-L82`)
    - `src/Mauren.DynamicDns.Infrastructure/Persistence/Configurations/ProviderAccountEntityConfiguration.cs` (`L1`,
      `L9-L10`)
- **Problem:** `ProviderAccountEntity.SetProviderType` breaks domain immutability (and
  `ProviderAccountRepository.UpdateAsync` calls it); `Rename` & `SetEncryptedCredential` allow whitespace;
  `DomainEntity` has zero constructor/mutator guards and mixes `[MaxLength]` attributes with Fluent API;
  `ProviderAccountEntityConfiguration` has a stale XML doc and unused `using Mauren.DynamicDns.Core.Entities;`.
- **Design Direction:** Remove `SetProviderType` (make `ProviderType` immutable), add `ThrowIfNullOrWhiteSpace` and
  `accountId != Guid.Empty` guards to entity mutators, remove `[MaxLength]` attributes from `DomainEntity` in favor of
  Fluent API, and clean up the stale `using`/comment.
- **Done When:** Persistence entities enforce identical invariants to Core entities and rely solely on Fluent API for
  schema configuration.

### `P2-5` — Fix SQLite Case-Sensitive Unique Indexes, Enable WAL Mode & Concurrency Handling

- [ ] **Severity:** Medium | **Layer:** `Infrastructure.Persistence`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Infrastructure/Persistence/Configurations/DomainEntityConfiguration.cs` (`L21-L25`)
    - `src/Mauren.DynamicDns.Infrastructure/Persistence/Configurations/ProviderAccountEntityConfiguration.cs`
      (`L23-L27`)
    - `src/Mauren.DynamicDns.Infrastructure/Persistence/ServiceCollectionExtensions.cs` (`L54-L71`)
- **Problem:**
    1. SQLite defaults to case-sensitive `BINARY` collation, allowing `home.example.com` and `HOME.EXAMPLE.COM` (and
       `Prod` / `prod`) as separate rows.
    2. Default `DELETE` journal mode causes `SQLITE_BUSY` lock contention when the Quartz background job and Blazor UI
       access SQLite concurrently.
    3. Entities have no concurrency token (last-write-wins).
- **Principle / Learning Goal:** *Database-Level Integrity & SQLite Concurrency Best Practices.*
- **Design Direction:** Add `.UseCollation("NOCASE")` on `Domains.Name` and `ProviderAccounts.Name` (generate a new EF
  Core migration), normalize domain names in `Core`, execute `PRAGMA journal_mode=WAL;` and `PRAGMA busy_timeout=5000;`
  during `InitializePersistenceAsync`, and consider an optimistic concurrency token (`RowVersion` / `UpdatedAtUtc`).
- **Done When:** Case-variant duplicates fail cleanly at both application and DB level; WAL mode is active on startup.

### `P2-6` — Harden Persistence Startup (`AddPersistence`, `InitializePersistenceAsync`, Data Protection)

- [ ] **Severity:** Medium | **Layer:** `Infrastructure.Persistence` / `Host`
- **Files & Symbols:** `src/Mauren.DynamicDns.Infrastructure/Persistence/ServiceCollectionExtensions.cs` (`L28-L71`),
  `src/Mauren.DynamicDns.Host/Program.cs` (`L40`, `L69-L77`)
- **Problem:**
    1. `GetConnectionString("DefaultConnection")` is validated lazily inside `AddDbContext` on first resolution instead
       of fail-fast during registration.
    2. `InitializePersistenceAsync` resolves relative SQLite paths via `Path.GetFullPath` against CWD instead of
       `IHostEnvironment.ContentRootPath`, skips `file:` URI data sources, logs nothing, and `Program.cs:40` doesn't
       pass `ApplicationStopping`.
    3. `AddPersistence` calls bare `AddDataProtection()` without key-ring configuration (non-Host consumers silently use
       ephemeral keys), and `Program.cs:75` performs `Directory.CreateDirectory` side effects during DI registration;
       Linux container keys in `/data/keys` are unencrypted at rest.
- **Design Direction:** Validate connection string eagerly in `AddPersistence`; log migration execution and pass
  `CancellationToken`; normalize relative DB paths against `ContentRootPath`; document/support
  `ProtectKeysWithCertificate` for production containers and warn on startup if ephemeral Data Protection keys are
  active outside Development.
- **Done When:** Missing connection string fails immediately at startup; migrations log cleanly and respect
  `ApplicationStopping`.

### `P2-7` — Encapsulate Infrastructure Internals & Standardize DI Conventions

- [ ] **Severity:** Medium | **Layer:** `Infrastructure`
- **Files:** `Infrastructure/DependencyInjection.cs`, `DnsProviders/Route53/DependencyInjection.cs`,
  `PublicIpProviders/Ipify/DependencyInjection.cs`, `Persistence/ServiceCollectionExtensions.cs`,
  `Persistence/Repositories/ServiceCollectionExtensions.cs`, all provider clients/endpoints/models,
  `Mauren.DynamicDns.Infrastructure.csproj` (`L20-L22`)
- **Problem:** Concrete provider clients, `AwsSigV4Handler`, endpoints, XML/JSON models, `ICredentialProtector`, and
  `AddRepositories` are all `public`, leaking `Mauren.Api.Client` and transport DTOs outside Infrastructure. Three DI
  files live in `namespace Microsoft.Extensions.DependencyInjection` as `DependencyInjection.cs` while two Persistence
  files use folder-aligned namespaces as `ServiceCollectionExtensions.cs`. `.csproj` has a stale
  `<Folder Include="Persistence\Migrations\"/>` and lacks `<InternalsVisibleTo>`.
- **Design Direction:** Mark concrete clients, handlers, endpoints, wire models, and internal DI helpers
  `internal sealed`; add `<InternalsVisibleTo Include="Mauren.DynamicDns.Tests" />`; unify DI extension
  naming/namespaces across all projects (see [Appendix A](#appendix-a-namespace-filename--structure-audit)); remove the
  stale `<Folder>` element.
- **Done When:** Only public DI entrypoints and options types are exported from `Infrastructure`; `Tests` accesses
  internals via `InternalsVisibleTo`.

---

## Phase 3 — Multi-Account DNS Providers & Background Sync

### `P3-1` — Refactor DNS Providers from Single-Tenant Static `IOptions` to Multi-Account Strategy + Factory

- [ ] **Severity:** Critical | **Layer:** `Core` / `Application` / `Infrastructure` / `Host`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Core/IDnsProvider.cs`
    - `src/Mauren.DynamicDns.Infrastructure/DependencyInjection.cs` (`L22-L51`)
    - `src/Mauren.DynamicDns.Infrastructure/DynamicDnsInfrastructureOptions.cs` (`L6-L39`)
    -
  `src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/{Route53Options,AwsSigV4Options,AwsSigV4Handler,Route53DnsProvider,DependencyInjection}.cs`
    - `src/Mauren.DynamicDns.Host/Program.cs` (`L83-L93`)
- **Problem:**
    1. `Infrastructure` registers a single global `DnsProvider` (`options.DnsProvider = DnsProvider.Route53`) with
       static `Route53Options.ZoneId` and static `AwsSigV4Options` credentials, contradicting the multi-account /
       multi-domain database design.
    2. **Guaranteed startup crash:** `Route53Options.ZoneId` (`[Required]`) and `DynamicDnsOptions.DomainName`
       (`[Required]`) fail `ValidateOnStart()` under default `appsettings.json` / Docker env.
    3. **Duplicate enum + default-`0` bug:** `Infrastructure.DnsProvider` duplicates `Core.Entities.ProviderType`
       (already missing `Cloudflare`), and both `DnsProvider.Route53 = 0` and `PublicIpProvider.Ipify = 0` make unset
       options silently default instead of throwing in the `switch` `default:` branch.
    4. `AwsSigV4Options` has `[Required]` attributes that are never validated
       (`ValidateDataAnnotations().ValidateOnStart()` missing), and `Route53DnsProvider` uses `IOptions<T>` while
       `AwsSigV4Handler` uses `IOptionsMonitor<T>`.
- **Principle / Learning Goal:** *Strategy Pattern + Keyed Service Factory + Per-Request Credential Context via
  `HttpRequestMessage.Options`.*
- **Design Direction:**
    - Delete `Infrastructure.DnsProvider`; use `Core.Entities.ProviderType` everywhere.
    - Evolve `IDnsProvider` (or introduce `IDnsProviderClient` + `IDnsProviderFactory`) so calls take explicit
      domain/zone + decrypted `ProviderCredential` context (e.g.,
      `GetCurrentRecordIpAsync(DnsRecordContext context, DnsRecordType recordType, CancellationToken)` and
      `UpdateRecordIpAsync(DnsRecordContext context, IPAddress value, CancellationToken)`).
    - Register every supported provider unconditionally in DI keyed by `ProviderType`
      (`services.AddKeyedTransient<IDnsProvider, Route53DnsProvider>(ProviderType.Route53)`), resolved by a tiny
      `IDnsProviderFactory` (`GetProvider(ProviderType)`).
    - In Route 53, pass per-request `Route53Credential` into `AwsSigV4Handler` via `HttpRequestMessage.Options`
      (`HttpRequestOptionsKey<Route53Credential>`) instead of global `AwsSigV4Options` — preserving `IHttpClientFactory`
      connection pooling across all AWS accounts!
    - Remove `[Required]` from legacy single-domain startup options (or remove single-domain mode cleanly once DB sync
      is live).
- **Done When:** App boots cleanly with default `appsettings.json` (no legacy `DOMAIN_NAME`/`ROUTE53__ZONE_ID` env vars
  required); multiple Route 53 accounts with distinct IAM keys and zones can be queried/updated in the same process.

### `P3-2` — Implement Cloudflare DNS Provider (`Infrastructure/DnsProviders/Cloudflare`)

- [ ] **Severity:** Critical | **Layer:** `Infrastructure`
- **Files:** New `src/Mauren.DynamicDns.Infrastructure/DnsProviders/Cloudflare/` (`CloudflareClient`,
  `CloudflareDnsProvider`, `CloudflareOptions`, endpoints, JSON models, DI registration)
- **Problem:** `ProviderType.Cloudflare`, `CloudflareCredential`, persistence, and Blazor UI already let users configure
  Cloudflare accounts and domains, yet zero Cloudflare DNS implementation exists in `Infrastructure`.
- **Principle / Learning Goal:** *Open/Closed Principle via Strategy Implementation.*
- **Design Direction:**
    - Build `CloudflareClient` (using `Mauren.Api.Client` / `JsonApiClient`), authenticates via
      `Authorization: Bearer <ApiToken>` injected per-request from `CloudflareCredential`.
    - Support zone resolution (explicit `Domain.ZoneId` or optional lookup by zone name), reading existing `A`/`AAAA`
      record (`GET /zones/{zone_id}/dns_records?type=...&name=...`), and creating/updating (`POST` or
      `PATCH /zones/{zone_id}/dns_records/{id}`).
    - Handle Cloudflare-specific flags thoughtfully (preserve `proxied` status when updating an existing record;
      configurable TTL where `1` = Auto).
    - Register keyed under `ProviderType.Cloudflare`.
- **Done When:** Cloudflare accounts can read, create, and update `A`/`AAAA` records end-to-end with unit tests covering
  list/create/update/error responses.

### `P3-3` — Harden `AwsSigV4Handler` (Retries, Streams, Canonical Encoding & Response Handling)

- [ ] **Severity:** High | **Layer:** `Infrastructure.DnsProviders.Route53`
- **Files & Symbols:** `src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/AwsSigV4Handler.cs` (`L64-L120`,
  `L144-L193`)
- **Problem:**
    1. **Retry header duplication (`L80-L84`, `L112`):** `TryAddWithoutValidation` appends duplicate `x-amz-date`,
       `x-amz-content-sha256`, `x-amz-security-token`, and `Authorization` headers when a request is retried,
       guaranteeing AWS `403 InvalidSignatureException`.
    2. **Response body consumption (`L114-L120`):** Unconditionally calls `ReadAsStringAsync` on non-2xx responses even
       when warning logging is off, risking stream exhaustion before downstream callers read the body and logging
       unbounded raw bodies.
    3. **Non-rewindable request stream (`L66`):** Reads `request.Content` without `LoadIntoBufferAsync()`, which can
       exhaust non-seekable `StreamContent` before `base.SendAsync`.
    4. **SigV4 canonicalization gaps (`L87-L93`, `L150`, `L180-L185`):** Uses raw `uri.AbsolutePath` instead of
       per-segment RFC 3986 encoding; signs only hardcoded headers rather than all `x-amz-*` headers on the request;
       query unescape/re-escape can fail on literal `+` or `%`.
- **Principle / Learning Goal:** *Idempotent `DelegatingHandler` Design & Protocol Spec Compliance.*
- **Design Direction:** Remove previous auth headers before setting new ones; call
  `await httpContent.LoadIntoBufferAsync()` before hashing; guard warning logs with
  `_logger.IsEnabled(LogLevel.Warning)` and buffer/truncate safely (or let caller log error bodies); encode URI path
  segments per RFC 3986; collect all `x-amz-*` headers dynamically.
- **Done When:** Re-sending the same `HttpRequestMessage` produces valid non-duplicated headers; handler passes official
  AWS SigV4 golden test vectors (`P5-2`).

### `P3-4` — Fix Route 53 Provider, Endpoint & XML Model Bugs

- [ ] **Severity:** High | **Layer:** `Infrastructure.DnsProviders.Route53`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Route53DnsProvider.cs` (`L51-L149`)
    - `src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Endpoints/HostedZoneEndpoint.cs` (`L17-L20`)
    - `src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Endpoints/RecordSetEndpoint.cs` (`L27-L50`)
    - `src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Models/ListResourceRecordSetsResponse.cs` (`L33-L65`)
    - `src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Models/ChangeResourceRecordSetsResponse.cs` (`L34-L40`)
    - `src/Mauren.DynamicDns.Infrastructure/DnsProviders/Route53/Route53Client.cs` (`L17`)
- **Problem:**
    1. **Destructive Alias overwrite:** Route 53 Alias `A`/`AAAA` records have `<AliasTarget>` and no
       `<ResourceRecords>`; `GetRecordIpAsync` returns `null`, causing `UPSERT` to **destroy** the Alias record!
    2. **`IPAddress.Parse` crash (`L116`):** Malformed record values throw unhandled `FormatException` instead of
       `IPAddress.TryParse` with context.
    3. **Wildcard & multi-record gaps:** Route 53 returns wildcards octal-escaped (`\052.example.com.`), causing
       mismatch & repeated upserts; `MaxItems(1)` misses routing-policy sets and overwrites multi-IP record sets
       silently; null responses from `_client.SendAsync` are ignored.
    4. **Endpoint bugs:** `HostedZoneEndpoint` doesn't strip optional `/hostedzone/` prefix or guard null/whitespace;
       `RecordSetEndpoint.MaxItems` uses current culture `count.ToString()` and lacks `count > 0` check.
    5. **DateTime bug:** `ChangeInfo.SubmittedAtUtc` calls `default(DateTime).ToUniversalTime()`, which shifts/throws in
       UTC+ time zones.
    6. **Hygiene:** Unused non-`readonly` `_logger` in `Route53Client.cs:17`; `ResourceRecordSet`/`ResourceRecord`
       buried in `ListResourceRecordSetsResponse.cs`; stringly-typed `"A"`, `"AAAA"`, `"UPSERT"`.
- **Design Direction:** Model `AliasTarget` on `ResourceRecordSet` and refuse to overwrite Alias records (throw/return
  explicit error); use `IPAddress.TryParse`; unescape Route 53 octal sequences; normalize `zoneId` (strip
  `/hostedzone/`); use `CultureInfo.InvariantCulture` + parameter guards; guard `SubmittedAt == default` (or use
  `DateTimeOffset`); split shared XML models into their own files; remove unused logger.
- **Done When:** Alias records are never overwritten; `/hostedzone/` prefix, `SubmittedAt == default`, and invalid IPs
  are handled safely and unit-tested.

### `P3-5` — Clean Up Ipify Public IP Provider & Options

- [ ] **Severity:** Medium | **Layer:** `Infrastructure.PublicIpProviders.Ipify`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Infrastructure/PublicIpProviders/Ipify/IpifyPublicIpProvider.cs` (`L24`, `L40`, `L47-L56`)
    - `src/Mauren.DynamicDns.Infrastructure/PublicIpProviders/Ipify/IpifyOptions.cs` (`L6-L17`)
    - `src/Mauren.DynamicDns.Infrastructure/PublicIpProviders/Ipify/IpifyClient.cs` (`L17-L19`)
    - `src/Mauren.DynamicDns.Infrastructure/PublicIpProviders/Ipify/Endpoints/IpifyEndpoint.cs` (`L16-L19`)
- **Problem:**
    1. `IpifyPublicIpProvider.cs:55` throws bare `new Exception("No IP address received")` (`CA2201`), conflating null
       response with unparseable IP.
    2. `IpifyOptions` runs `ValidateDataAnnotations().ValidateOnStart()` with **zero** attributes, and exposes
       configurable `Format` even though `IpifyClient : JsonApiClient` can only deserialize `"json"`.
    3. Unused loggers in `IpifyClient` and `IpifyPublicIpProvider`.
- **Design Direction:** Throw `InvalidOperationException` / `FormatException` with distinct messages; either remove
  configurable `Format` (hardcode `"json"`) or add `[Required, AllowedValues("json")]` + `[Required, Url]` on
  `BaseAddress`; remove unused logger from `IpifyClient` and log IP lookup diagnostics via `[LoggerMessage]` in
  `IpifyPublicIpProvider`.
- **Done When:** Specific exceptions thrown; options validation actually enforces invariants; loggers are clean.

### `P3-6` — Add Outbound HTTP Resilience & Eliminate Magic Config Strings

- [ ] **Severity:** Medium | **Layer:** `Infrastructure`
- **Files:** `Route53/DependencyInjection.cs`, `Route53/Route53Client.cs:11`, `Ipify/DependencyInjection.cs`,
  `Ipify/IpifyClient.cs:9`
- **Problem:** Outbound `HttpClient`s have default 100s timeout and zero retry/circuit-breaker resilience for transient
  DNS/network/429/5xx failures; `[ConfigurationSection("...")]` duplicates magic strings instead of referencing
  `*Options.SectionName`.
- **Principle / Learning Goal:** *Resilient Outbound I/O & Handler Pipeline Ordering.*
- **Design Direction:** Add `Microsoft.Extensions.Http.Resilience`, configure bounded timeouts + standard retry policy
  (placing `AwsSigV4Handler` **inside** the retry handler — after `P3-3` fixes header duplication — so retries re-sign
  cleanly with fresh timestamps), and reference `Route53Options.SectionName` / `IpifyOptions.SectionName`.
- **Done When:** Transient 5xx/429 responses retry safely with fresh SigV4 signatures and bounded timeouts.

### `P3-7` — Re-Enable Quartz Scheduling & Wire `UpdateDnsRecordJob` to Application + Persistence

- [ ] **Severity:** Critical | **Layer:** `Application` / `Host`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Host/Program.cs` (`L95-L115`, early `return;` at `L98`)
    - `src/Mauren.DynamicDns.Host/Jobs/UpdateDnsRecordJob.cs` (`L12-L125`)
    - `src/Mauren.DynamicDns.Host/Jobs/DynamicDnsOptions.cs` (`L8-L27`)
- **Problem:**
    1. `Program.cs:98` unconditionally `return;`s inside `AddQuartz`, disabling all background syncing (`CS0162`).
    2. `UpdateDnsRecordJob` only syncs one static `DynamicDnsOptions.DomainName` via one global `IDnsProvider`,
       completely ignoring SQLite `Domains` and `ProviderAccounts`.
    3. Swallows `OperationCanceledException` in 3 `catch (Exception)` blocks (logging shutdown cancellations as
       `Error`).
    4. `DynamicDnsOptions.Schedule` has no `[Required]` or `CronExpression.IsValidExpression` validation.
    5. Mismatch log (`L106`) omits `existingAddress`, and manual `IsEnabled` checks duplicate `[LoggerMessage]` source
       generation.
- **Principle / Learning Goal:** *Thin Host Adapters (Quartz Job as a Thin Trigger Calling an Application Use Case) &
  Fault Isolation Per Domain.*
- **Design Direction:**
    - Implement `SyncDnsRecordsCommand` + handler in `Application` that:
        1. Resolves public IP once via `IPublicIpProvider`.
        2. Loads all persisted domains with their accounts in one query (`P2-2`).
        3. Iterates each domain inside an isolated per-domain `try/catch` (rethrowing `OperationCanceledException`),
           resolves the keyed `IDnsProvider` for `account.ProviderType`, compares current IP vs public IP, and updates
           only when changed.
        4. Optionally records `LastCheckedAtUtc` / `LastSyncedIp` / `LastSyncError` for UI status visibility!
    - Make `UpdateDnsRecordJob` a thin wrapper that dispatches `SyncDnsRecordsCommand` with `context.CancellationToken`.
    - Remove `return;` in `Program.cs:98`, validate `Schedule` with `CronExpression.IsValidExpression`, and adopt
      `[LoggerMessage]`.
- **Done When:** Background job runs on schedule, syncs all DB-configured Route 53 & Cloudflare domains with per-domain
  failure isolation, respects cancellation, and `CS0162` is gone.

---

## Phase 4 — Host Blazor UI, UX, Accessibility & Security

### `P4-1` — Implement Missing Pages & Fix 404 Routes (`Providers/Delete`, `Providers/Edit`, `Settings`, `<NotFound>`)

- [ ] **Severity:** Critical | **Layer:** `Host`
- **Files & Symbols:**
    - Missing: `Features/Providers/Delete.razor` (linked at `Features/Providers/Index.razor:68-69`, `Routes.cs:38,59`)
    - Stub: `src/Mauren.DynamicDns.Host/Features/Providers/Edit.razor` (`L1-L52`)
    - Missing: `Features/Settings/Index.razor` (linked at `Features/Shared/Layout.razor:20`, `Routes.cs:130`,
      `Host.csproj:31`)
    - `src/Mauren.DynamicDns.Host/Components/Routes.razor` (`L1-L13`)
- **Problem:**
    1. Clicking "Delete" on any provider account hits a dead 404 route (and renders blank because `<NotFound>` is
       missing).
    2. Clicking "Settings" in the sidebar hits a dead 404 route.
    3. `Providers/Edit.razor` is an under-construction stub that ignores `_errorMessage`, throws `ArgumentNullException`
       when an account isn't found, shows `"Edit Route53 Account"` before loading (`_providerType` defaults to `0`), and
       has unused `Navigation`.
- **Design Direction:**
    - Add `<NotFound>` template in `Components/Routes.razor`.
    - Build `Providers/Delete.razor` backed by `DeleteProviderAccountCommand` (displaying a clear conflict message if
      domains still reference the account).
    - Finish `Providers/Edit.razor` backed by `UpdateProviderAccountCommand` (allow renaming + optional credential
      rotation without ever displaying existing secrets).
    - Either implement `Features/Settings/Index.razor` (e.g., sync schedule, IP provider status, manual "Sync Now"
      trigger, diagnostics) or temporarily hide the Settings sidebar link until scheduled.
- **Done When:** Zero broken links exist anywhere in the UI, and unknown URLs render a clean 404 page.

### `P4-2` — Fix `Providers/Create.razor` Slug Crash, Wire Shared Form Fields & Reduce Provider UI Coupling

- [ ] **Severity:** High | **Layer:** `Host`
- **Files & Symbols:**
    - `src/Mauren.DynamicDns.Host/Features/Providers/Create.razor` (`L23-L28`, `L50-L116`)
    - `src/Mauren.DynamicDns.Host/Features/Providers/Components/ProviderAccountFormFields.razor` (`L17-L42`)
    - `src/Mauren.DynamicDns.Host/Routes.cs` (`L66-L73`)
- **Problem:**
    1. `Enum.TryParse(Provider, ignoreCase: true, out _providerType)` succeeds for arbitrary numbers like
       `/providers/999/create`, crashing with `InvalidOperationException` when rendering `Model`.
    2. Adding a 3rd provider currently requires editing 5+ scattered `switch` statements across `Create.razor`,
       `ProviderAccountFormFields.razor`, `Index.razor`, and `Routes.cs`.
    3. `Routes.cs:66` XML doc says `<exception cref="NotImplementedException">` while code throws
       `NotSupportedException`.
- **Design Direction:** Centralize bidirectional `Slug(ProviderType)` / `TryParseSlug(String, out ProviderType)` with
  `Enum.IsDefined` in `Routes.Providers`; make `Model` nullable and guard `<EditForm>` with `@if (Model is not null)`;
  wire `ProviderAccountFormFields.razor` cleanly into both `Create.razor` and `Edit.razor`; consider a lightweight
  provider metadata dictionary (`ProviderType -> DisplayName, Slug, FormComponent`) to improve Open/Closed
  extensibility.
- **Done When:** `/providers/999/create` renders a graceful error instead of crashing; `ProviderAccountFormFields.razor`
  is shared across Create & Edit.

### `P4-3` — Fix Broken Bootstrap 5 Floating Labels, Form Validation & Secret-Echo Security

- [ ] **Severity:** High | **Layer:** `Host` / Security / UX
- **Files & Symbols:**
    - `Features/Domains/Components/DomainFormFields.razor` (`L7`, `L17`, `L38`, `L53`, `L60`)
    - `Features/Providers/Components/ProviderAccountFormFields.razor` (`L9`)
    - `Features/Providers/Cloudflare/{CloudflareCredentialFields.razor,CloudflareEntryFormModel.cs}`
    - `Features/Providers/Route53/{Route53CredentialFields.razor,Route53EntryFormModel.cs}`
    - `Features/Domains/{DomainFormModel.cs,Create.razor,Edit.razor}`
- **Problem:**
    1. **Broken Bootstrap `.form-floating`:** Every `<InputText>` inside `.form-floating` omits `placeholder`,
       preventing Bootstrap's `:placeholder-shown` CSS selector from animating labels properly (and all 4 files have
       unnecessary `.input-group` wrappers).
    2. **Secret echoing in SSR HTML:** On POST validation/server errors, Blazor static SSR re-renders submitted
       `SecretAccessKey`/`ApiToken` back into `<input type="password" value="...">` in the HTML response; credential
       inputs also lack `autocomplete="off"` / `autocomplete="new-password"`, `[MaxLength]`, and `[SecretData]`.
    3. **Domain UX & nullability:** `Domains/Create.razor` renders an active form even with 0 provider accounts;
       `Create.razor` & `Edit.razor` wipe `_errorMessage` on POST; `DomainFormModel.Name` lacks FQDN regex/trimming;
       `DomainFormFields.razor` omits `required` on `[EditorRequired]` parameters (`CS8618`) and uses `Model!`.
- **Design Direction:** Add `placeholder=" "` (or helpful placeholders) to every `.form-floating` input; clear secret
  properties on failed POST before re-render and add `autocomplete="off"` + `[MaxLength]` + `[SecretData]`; hide/disable
  domain creation with a link to create a provider when `_accounts.Count == 0`; add FQDN validation + trimming; add
  `required` to `[EditorRequired]` properties in `DomainFormFields.razor`.
- **Done When:** Floating labels animate smoothly, failed form submissions never echo secrets into HTML, and zero
  `CS8618` warnings occur.

### `P4-4` — Fix `Domains/Delete.razor`, Table Accessibility & Index Page Polish

- [ ] **Severity:** High | **Layer:** `Host`
- **Files & Symbols:**
    - `Features/Domains/Delete.razor` (`L15-L32`, `L62-L123`)
    - `Features/Shared/TableColumn.razor` (`L1-L8`, `L32`, `L38`)
    - `Features/Domains/Index.razor` (`L40-L60`, `L75`)
    - `Features/Providers/Index.razor` (`L53-L75`, `L90`)
- **Problem:**
    1. `Domains/Delete.razor` abuses dismissible `_errorMessage` as the delete confirmation banner, redundantly queries
       all provider accounts (`GetProviderAccountSummariesQuery`) just for a disabled `<select>`, names the submit
       handler `HandleValidSubmitAsync` on `OnSubmit`, and has commented-out code (`L62`).
    2. `TableColumn.razor` silently drops `Scope="Row"` and renders `<td>` unless `IsHeader="true"` is also set
       (affecting both Index pages).
    3. Neither Index page renders an empty-state message when 0 items exist; `Domains/Index.razor` omits the `Account`
       column, shows blank cells for null `ZoneId`, and lacks `d-flex gap-2` around action buttons; navigational `<a>`
       tags carry invalid ARIA `role="button"`; unused `_successMessage` fields trigger `CS0649`.
- **Design Direction:** Separate non-dismissible confirmation UI from `_errorMessage` in `Domains/Delete.razor` and
  render read-only summary details directly from `DomainSummary`; render `<th>` whenever `IsHeader || Scope is not null`
  in `TableColumn.razor`; add empty states, `Account` column, button spacing, and remove `role="button"` on `<a>`;
  either wire `_successMessage` via PRG query/temp-data banner or remove it.
- **Done When:** Confirmation & errors are separate, `<th scope="row">` renders properly, tables have clean empty
  states, and `CS0649` warnings are gone.

### `P4-5` — Consolidate Layout Architecture, Fix `App.razor` Viewport/SRI & Shared Component Hygiene

- [ ] **Severity:** Medium | **Layer:** `Host`
- **Files:** `Components/App.razor` (`L5`, `L8-L27`), `Components/MainLayout.razor`, `Components/Routes.razor`,
  `Features/Shared/{Layout,Alert,Card,Sidebar,SidebarLink}.razor`, `Features/*/_Imports.razor`, `Routes.cs` (`L8`)
- **Problem:**
    1. `App.razor:5` has invalid HTML `<meta name="viewport" content="width=device-width" initial-scale="1.0"/>` (should
       be inside `content="..."`), missing SRI hash on `bootstrap-icons`, CDN-only assets (breaks offline/LAN
       self-hosting), no fallback `<title>`, and empty `@code { }`.
    2. Split layouts (`MainLayout.razor` isn't a `LayoutComponentBase`) + duplicated per-feature `_Imports.razor` +
       class/component collision hazard between `Mauren.DynamicDns.Host.Routes` and `Components.Routes`.
    3. Dead `Card.razor` (with unconditional empty header/footer divs); stringly-typed `Alert.Variant`; `Sidebar.razor`
       missing `<nav aria-label>` and renders literal `"No Title Provided"`; redundant `title` on `SidebarLink.razor`;
       redundant `@using` directives across 6 `.razor` files.
- **Design Direction:** Fix viewport meta tag, vendor Bootstrap + Bootstrap Icons locally under `wwwroot/lib/` (or add
  SRI), merge into a single `LayoutComponentBase` set as `DefaultLayout` on `<RouteView>`, rename `Routes.cs` ->
  `AppRoutes.cs`, delete unused `Card.razor`, type `Alert.Variant` as an `AlertVariant` enum, and prune redundant
  `@using`s.
- **Done When:** HTML validates cleanly, UI works offline, layout wiring has one single source of truth, and dead UI
  code is gone.

### `P4-6` — Add Security Controls (Authentication / Access Control & `AllowedHosts`)

- [ ] **Severity:** High (Security) | **Layer:** `Host`
- **Files:** `src/Mauren.DynamicDns.Host/Program.cs` (`L60-L151`), `appsettings.json` (`L11`), `Dockerfile` (`L11`)
- **Problem:** The Blazor UI manages DNS records and ingests cloud IAM credentials with zero
  authentication/authorization, `"AllowedHosts": "*"`, and exposed HTTP port `8080`.
- **Principle / Learning Goal:** *Defense in Depth for Self-Hosted Admin Control Planes.*
- **Design Direction:** Decide on the deployment security model and implement it explicitly:
    - **Recommended for self-hosted utility:** Built-in single-admin cookie auth (hashed password / bootstrap token via
      env var) OR explicit reverse-proxy forward-auth + loopback binding guidance, paired with configurable
      `AllowedHosts` and CSRF protection (antiforgery is already wired).
- **Done When:** Unauthenticated network neighbors cannot view, create, edit, or delete DNS domains or provider
  accounts.

### `P4-7` — Harden `Program.cs` Pipeline (Error Handling, HSTS, Reverse Proxy, Health Check & Redaction)

- [ ] **Severity:** High | **Layer:** `Host`
- **Files:** `src/Mauren.DynamicDns.Host/Program.cs` (`L28-L43`, `L69-L77`, `L127-L151`)
- **Problem:**
    1. `IWebHostEnvironment environment` parameter in `Configure(...)` is unused — missing
       `UseExceptionHandler("/error")`, `UseHsts()`, and `UseStatusCodePagesWithReExecute(...)`.
    2. Unconditional `UseHttpsRedirection()` breaks/warns on HTTP-only container port `8080` and `http` launch profile;
       missing `UseForwardedHeaders()` breaks reverse-proxy TLS termination.
    3. Redaction setup sits in `Main` outside `ConfigureServices`; uses legacy `UseRouting()` + `UseEndpoints(...)`; no
       `/health` endpoint (needed for Docker `HEALTHCHECK`); `MapGet("/")` returns 405 on `HEAD /`.
- **Design Direction:** Add `/error` page + conditional `UseExceptionHandler`/`UseHsts` outside Development; gate
  `UseHttpsRedirection()` on HTTPS config; add `UseForwardedHeaders()`; add `AddHealthChecks()` +
  `MapHealthChecks("/health")` (checking SQLite DB connectivity); consolidate redaction inside `ConfigureServices`;
  modernize to `WebApplication` endpoint mapping.
- **Done When:** Unhandled exceptions show a safe `/error` page in Production, `/health` returns `200 OK`, and HTTP-only
  Docker + reverse-proxy setups work cleanly without warnings.

### `P4-8` — Clean Up `Dockerfile`, `appsettings*.json`, `ShortEnvironmentVariables` & `Host.csproj`

- [ ] **Severity:** Medium | **Layer:** `Host` / Docker
- **Files:**
    - `src/Mauren.DynamicDns.Host/Dockerfile` (`L6-L15`, `L30-L35`, `L41`)
    - `src/Mauren.DynamicDns.Host/appsettings*.json`
    - `src/Mauren.DynamicDns.Host/Shims/ShortEnvironmentVariables.cs` (`L18-L76`)
    - `src/Mauren.DynamicDns.Host/Mauren.DynamicDns.Host.csproj` (`L13`, `L20`, `L31`, `L35-L36`)
- **Problem:**
    1. `Dockerfile` exposes `8081` without TLS certs, lacks `HEALTHCHECK`, doesn't map `TARGETARCH=386`, and publishes
       `appsettings.example.json` + `appsettings.Development.json` into the image.
    2. `appsettings.example.json` is stale (missing `ConnectionStrings` & `DataProtection`);
       `appsettings.Development.json` duplicates `appsettings.json` verbatim.
    3. `ShortEnvironmentVariables` is appended *last* in `IConfigurationBuilder`, overriding CLI arguments and canonical
       env vars (`DnsProviders__Route53__ZoneId`), and doesn't map newer keys (`DATA_PROTECTION__KEY_RING_PATH` / DB
       path) — decide whether to insert earlier or deprecate after `P3-1`.
    4. `Host.csproj` has unused `Microsoft.EntityFrameworkCore.Abstractions`, prerelease `Containers.Tools.Targets`,
       empty `Features\Settings\` folder, and stale `<_ContentIncludedByDefault Remove="Features\Providers\Dns\..." />`.
- **Design Direction:** Remove `EXPOSE 8081` (unless TLS is configured), add `HEALTHCHECK` against `/health`, exclude
  `appsettings.example.json` from publish output, update `appsettings.example.json`, clean `Host.csproj`, and fix or
  deprecate `ShortEnvironmentVariables` precedence.
- **Done When:** Container health check works, published output contains no example/dev configs, and `.csproj` has zero
  dead items.

### `P4-9` — Rename Mismatched Host Source Files to Match Type Names

- [ ] **Severity:** Medium | **Layer:** `Host`
- **Files:**
    - `Features/Providers/Cloudflare/CloudflareEntryFormModel.cs` -> `CloudflareAccountFormModel.cs`
    - `Features/Providers/Route53/Route53EntryFormModel.cs` -> `Route53AccountFormModel.cs`
    - `Shims/ShortEnvironmentVariables.cs` -> `ShortEnvironmentVariablesExtensions.cs` (if retained)
- **Done When:** Every `.cs` file in `Host` matches its primary declared type name.

---

## Phase 5 — Test Pyramid, Repo Engineering, CI/CD & Documentation

### `P5-1` — Build Missing Test Coverage Across `Core`, `Application`, `Persistence`, and `Host`

- [ ] **Severity:** Critical | **Layer:** `Tests`
- **Files:** `test/Mauren.DynamicDns.Tests/` (currently 0 tests for 4 of 5 architectural areas)
- **Principle / Learning Goal:** *The Test Pyramid — fast, isolated unit tests for domain/application logic, real SQLite
  in-memory tests for EF Core + encryption, and thin `WebApplicationFactory` smoke tests for DI/startup.*
- **Design Direction:**
    1. **`Core` Unit Tests:** `Domain` & `ProviderAccount` invariants, normalization, `RotateCredential` type
       enforcement, `ProviderCredential` `PrintMembers` secret redaction (`[REDACTED]`), `DataTaxonomy`.
    2. **`Application` Unit Tests:** `Result`/`Result<T>` invariants, `Dispatcher` pipeline ordering & cancellation,
       `ValidationBehavior` & all command validators, `ExceptionHandlingBehavior`, and all command/query handlers (happy
       paths, not-found, conflicts, cancellation propagation).
    3. **`Infrastructure.Persistence` Integration Tests (SQLite `:memory:`):** `AppDbContext` migrations & unique
       constraints (including `NOCASE`), `CredentialProtector` round-trip & tamper detection, `DomainRepository` &
       `ProviderAccountRepository` full CRUD + `IUnitOfWork` + `GetAllWithAccountsAsync` + FK restrict behavior.
    4. **`Host` Composition & Smoke Tests:** `WebApplicationFactory<Program>` verifying DI graph (`ValidateScopes` +
       `ValidateOnBuild`), `/health` endpoint, startup with default `appsettings.json`, and Quartz job registration
       (catches regressions like `Program.cs:98` immediately!).
- **Done When:** Every architectural layer has meaningful automated tests verifying contracts and edge cases.

### `P5-2` — Fix Existing Test Suite Flaws & Eliminate Duplication

- [ ] **Severity:** High | **Layer:** `Tests`
- **Files & Symbols:**
    - `test/Mauren.DynamicDns.Tests/Route53DnsProviderTests.cs` (`L58-L59`, `L109-L147`, `L160-L165`)
    - `test/Mauren.DynamicDns.Tests/AwsSigV4HandlerTests.cs` (`L88-L101`, `L179-L240`)
    - `test/Mauren.DynamicDns.Tests/ShortEnvironmentVariablesTests.cs` (`L7`, `L10-L21`, `L88-L94`)
    - `test/Mauren.DynamicDns.Tests/InfrastructureRegistrationTests.cs` (`L13-L88`)
    - `test/Mauren.DynamicDns.Tests/UpdateDnsRecordJobTests.cs` (`L24-L27`, `L41-L101`, `L136-L137`)
    - `test/Mauren.DynamicDns.Tests/IpifyPublicIpProviderTests.cs` (`L12-L18`, `L41-L74`)
    - `test/Mauren.DynamicDns.Tests/Route53XmlModelTests.cs` (`L66-L99`)
- **Problem:**
    1. **Duplicate test:** `Route53DnsProviderTests` lines 119–127 and 129–137 are character-for-character identical;
       `StringAssert.Contains(query, "type=A")` false-passes for `type=AAAA`; `StubHandler` overwrites prior requests;
       raw XML string checks instead of `XDocument`.
    2. **Tautological SigV4 tests:** `ComputeSignature` re-implements production code, hardcodes empty payload (zero
       POST-with-body signature validation), and misses retry, non-2xx, IPv6, default-port, and dynamic credential
       tests.
    3. **Flaky env tests:** `ShortEnvironmentVariablesTests` omits 4 of 12 mappings (`ROUTE53__BASE_ADDRESS`,
       `ROUTE53__SESSION_TOKEN`, `ROUTE53__SERVICE`, `IPIFY__FORMAT`), mutates process-global env vars, and requires
       `[DoNotParallelize]`.
    4. **Weak DI registration tests:** Stale `AddDynamicDnsInfrastructure_*` names, omits
       `ConnectionStrings:DefaultConnection`, omits `ValidateScopes`/`ValidateOnBuild`, tautological
       `Assert.IsNotNull(GetRequiredService<...>())`.
    5. **False-positive job failure test:** `Execute_UpdateFails_DoesNotThrow` passes even if `UpdateRecordIpAsync` is
       never called; passes `null!` for `IJobExecutionContext`; ignores cancellation and logging.
    6. **Broad assertions:** `IpifyPublicIpProviderTests` uses `Assert.ThrowsAsync<Exception>`; `Route53XmlModelTests`
       `Assert.AreEqual` ignores `DateTimeKind.Utc`.
    7. **Duplicated stubs & leaks:** Three nearly identical private `HttpMessageHandler` stubs across test files;
       undisposed `HttpClient`/`HttpResponseMessage`.
- **Design Direction:** Extract a single reusable `TestHttpMessageHandler` (capturing request history), organize tests
  into mirrored layer folders/namespaces (or per-layer test projects), replace tautological SigV4 helper with official
  AWS golden test vectors, inject an environment reader into `ShortEnvironmentVariablesProvider` so tests run in
  parallel without touching OS env, standardize on MSTest 4 assertions (`Assert.HasCount`, `Assert.IsEmpty`,
  `Assert.ThrowsExactlyAsync`), and dispose HTTP resources cleanly.
- **Done When:** Zero duplicate/tautological/env-flaky tests remain, and all 7 existing test files enforce strong
  behavioral assertions.

### `P5-3` — Fix `MSTest.Sdk` Version Conflict & Pin .NET SDK in `global.json`

- [ ] **Severity:** High | **Layer:** Build / Config
- **Files:** `global.json` (`L1-L8`), `test/Mauren.DynamicDns.Tests/Mauren.DynamicDns.Tests.csproj` (`L1`, `L14-L19`),
  `.github/workflows/ci.yml` (`L23`)
- **Problem:** `Tests.csproj:1` hardcodes `Sdk="MSTest.Sdk/4.2.3"`, silently overriding `global.json`'s `4.5.3` while
  manually pinning `MSTest.TestAdapter`/`TestFramework` to `4.5.3`; `global.json` has no `"sdk"` pin.
- **Design Direction:** Change `Tests.csproj:1` to `<Project Sdk="MSTest.Sdk">` so `global.json` is the single source of
  truth; remove redundant `<PackageReference Update=...>` overrides; add
  `"sdk": { "version": "11.0.100", "rollForward": "latestFeature" }` to `global.json` and point `setup-dotnet` at
  `global-json-file: global.json`.
- **Done When:** SDK and MSTest versions are managed in one place (`global.json`).

### `P5-4` — Introduce `Directory.Build.props` & Central Package Management (`Directory.Packages.props`)

- [ ] **Severity:** Medium | **Layer:** Build / Solution Structure
- **Files:** New `Directory.Build.props`, new `Directory.Packages.props`, all 5 `*.csproj` files,
  `src/Mauren.DynamicDns.Host/Dockerfile` (`L25`)
- **Problem:** `<TargetFramework>`, `<Nullable>`, and `<ImplicitUsings>` are duplicated across all 5 `.csproj` files;
  package versions drift (`11.0.0` vs `11.0.1`); Roslyn analyzers (`AnalysisLevel=latest-recommended`,
  `EnforceCodeStyleInBuild`, `NuGetAudit`, `Deterministic`, `ContinuousIntegrationBuild`) are not enabled repo-wide.
- **Design Direction:** Create root `Directory.Build.props` and `Directory.Packages.props`
  (`ManagePackageVersionsCentrally=true`), strip repeated properties and version attributes from `.csproj` files, and
  update `Dockerfile` `COPY` layer to include both files before `dotnet restore`.
- **Done When:** Solution builds cleanly with centralized package versions and Roslyn analyzers enabled across all 5
  projects.

### `P5-5` — Harden GitHub Actions CI Pipeline

- [ ] **Severity:** Medium | **Layer:** CI/CD
- **Files:** `.github/workflows/ci.yml` (`L1-L74`)
- **Problem:** Missing top-level `permissions: contents: read`, `concurrency` cancellation, `workflow_dispatch`, job
  `timeout-minutes`, NuGet caching (`cache: true`), TRX/coverage report generation & upload (despite `TrxReport` &
  `CodeCoverage` packages being installed), and `-warnaserror` gate. PR Docker builds run full multi-arch and write
  `cache-to: type=gha,mode=max` even though `push: false` discards the image. Actions use mutable `@v4`/`@v6` tags
  instead of pinned SHAs.
- **Design Direction:** Add least-privilege permissions, concurrency group, timeouts, NuGet cache,
  `--report-trx --coverage` + artifact upload, `-warnaserror` (once warnings are resolved), single-arch no-`cache-to`
  Docker validation on PRs, and SHA-pinned actions.
- **Done When:** CI catches warnings/vulnerabilities, publishes test & coverage artifacts, caches restores, and runs
  fast PR checks.

### `P5-6` — Clean Up Solution Layout (`.slnx`), `.gitignore` & `.dockerignore`

- [ ] **Severity:** Low | **Layer:** Repo Hygiene
- **Files:** `Mauren.DynamicDns.slnx`, `.gitignore`, `.dockerignore`
- **Problem:** `Mauren.DynamicDns.slnx` lists all 5 projects flat and omits `.gitignore`, `.dockerignore`, `ci.yml`, and
  `ROADMAP.md` from `/Solution Items/`; `.gitignore` has ~6 duplicate rules and hundreds of lines of legacy
  VC6/Silverlight/LightSwitch bloat while missing `*.cobertura.xml`/`*.dmp`/`*.gcdump`; `.dockerignore` has duplicate
  `TestResults` and unrelated Eclipse/Node/Helm patterns.
- **Design Direction:** Group projects under `/src/` and `/test/` solution folders in `.slnx`, replace `TODO.md` with
  `ROADMAP.md` in `/Solution Items/` (and delete/archive `TODO.md`), and trim `.gitignore`/`.dockerignore` to clean
  modern .NET + Rider + Docker rules.
- **Done When:** Solution tree and ignore files are minimal, clean, and accurate.

### `P5-7` — Rewrite `README.md` to Reflect Current Architecture

- [ ] **Severity:** Low | **Layer:** Documentation
- **Files:** `README.md` (`L1-L257`)
- **Problem:** `README.md` still documents the legacy single-domain "Clean Lite" architecture (`Core` +
  `Infrastructure` + `Host` only, no `Application` project, no Blazor UI, no SQLite/EF Core, no Data Protection key ring
  volume, no Cloudflare, old `AddDynamicDnsInfrastructure` method, and claims "the app serves no endpoints").
- **Design Direction:** Rewrite `README.md` after Phases 1–4 land to document the 4-layer Clean Architecture (`Core`,
  `Application`, `Infrastructure`, `Host`), Blazor UI, SQLite + Data Protection persistence (`/data` volume), supported
  DNS providers (Route 53 & Cloudflare), security/auth setup, and updated Docker/development commands.
- **Done When:** A new contributor can clone, run, test, and deploy via Docker following `README.md` alone without
  hitting a single discrepancy.

---

## Appendix A — Namespace, Filename & Project-Structure Audit

Use this quick-reference table when refactoring structure and naming so every project follows one cohesive convention.

| Project / File                                                                 | Current State                                                                                                                                                                        | Recommended Target                                                                                                                     | Ref                    |
|:-------------------------------------------------------------------------------|:-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|:---------------------------------------------------------------------------------------------------------------------------------------|:-----------------------|
| `Application/ServiceCollectionExtensions.cs`                                   | `namespace Microsoft.Extensions.DependencyInjection`                                                                                                                                 | Unify into `Mauren.DynamicDns.Application` (or pick ONE convention repo-wide)                                                          | `P1-8`                 |
| `Application/Extensions/ServiceCollectionExtensions.cs`                        | Duplicate class name `ServiceCollectionExtensions`, public `AddCqrsPipeline`                                                                                                         | Merge into root DI class; make `AddCqrsPipeline` `private`                                                                             | `P1-8`                 |
| `Infrastructure/DependencyInjection.cs`                                        | `class InfrastructureExtensions` in `Microsoft.Extensions.DependencyInjection`                                                                                                       | Align filename, class name, and namespace with Persistence (`ServiceCollectionExtensions.cs` or `DependencyInjection.cs` consistently) | `P2-7`                 |
| `Infrastructure/DnsProviders/Route53/DependencyInjection.cs`                   | `class Route53InfrastructureExtensions` in `Microsoft.Extensions.DependencyInjection`                                                                                                | Make `internal` + folder-aligned namespace                                                                                             | `P2-7`                 |
| `Infrastructure/PublicIpProviders/Ipify/DependencyInjection.cs`                | `class IpifyInfrastructureExtensions` in `Microsoft.Extensions.DependencyInjection`                                                                                                  | Make `internal` + folder-aligned namespace                                                                                             | `P2-7`                 |
| `Infrastructure/Persistence/ICredentialProtector.cs`                           | Contains both `ICredentialProtector` and `CredentialProtector` (`public`)                                                                                                            | Split into two `internal` files                                                                                                        | `P2-3`                 |
| `Infrastructure/DnsProviders/Route53/Models/ListResourceRecordSetsResponse.cs` | Also defines shared `ResourceRecordSet` & `ResourceRecord`                                                                                                                           | Extract `ResourceRecordSet.cs` and `ResourceRecord.cs`                                                                                 | `P3-4`                 |
| `Core/Compliance/DataTaxonomy.cs`                                              | Also defines `SecretDataAttribute`; non-static `DataTaxonomy`                                                                                                                        | Make `DataTaxonomy` `static`; extract `SecretDataAttribute.cs`                                                                         | `P1-1`                 |
| `Core/IDnsProvider.cs` & `IPublicIpProvider.cs`                                | External ports in `Core` root while persistence ports live in `Application.Abstractions`                                                                                             | Consolidate all external/persistence ports in one consistent layer                                                                     | `P1-9`                 |
| `Host/Routes.cs` vs `Host/Components/Routes.razor`                             | Name collision hazard (`Routes`)                                                                                                                                                     | Rename `Routes.cs` -> `AppRoutes.cs`                                                                                                   | `P4-5`                 |
| `Host/Features/Providers/Cloudflare/CloudflareEntryFormModel.cs`               | Declares `CloudflareAccountFormModel`                                                                                                                                                | Rename file to `CloudflareAccountFormModel.cs`                                                                                         | `P4-9`                 |
| `Host/Features/Providers/Route53/Route53EntryFormModel.cs`                     | Declares `Route53AccountFormModel`                                                                                                                                                   | Rename file to `Route53AccountFormModel.cs`                                                                                            | `P4-9`                 |
| `Host/Shims/ShortEnvironmentVariables.cs`                                      | Declares `ShortEnvironmentVariablesExtensions`                                                                                                                                       | Rename to `ShortEnvironmentVariablesExtensions.cs` (or retire)                                                                         | `P4-9`                 |
| `Application.csproj` / `Host.csproj` / `Infrastructure.csproj`                 | Empty `<Folder Include="Features\Settings\"/>`, `<Folder Include="Persistence\Migrations\"/>`, stale `<_ContentIncludedByDefault Remove="..."/>`, unused `EF.Abstractions` in `Host` | Prune dead MSBuild items & unused direct packages                                                                                      | `P1-9`, `P2-7`, `P4-8` |
| `Mauren.DynamicDns.sln.DotSettings`                                            | Orphaned `.sln.` name after `.slnx` migration                                                                                                                                        | Rename to `Mauren.DynamicDns.slnx.DotSettings` (Rider-only items)                                                                      | `P0-5`                 |
| `test/Mauren.DynamicDns.Tests/`                                                | Flat directory & single namespace for all layers                                                                                                                                     | Mirror `Core/`, `Application/`, `Infrastructure/`, `Host/` folders & namespaces (or split per-layer test projects)                     | `P5-2`                 |

---

## Appendix B — Codebase Conventions & Strengths to Preserve

Keep these intentional conventions intact across all refactors and AI-assisted code samples:

1. **C# Type & Declaration Style (`.editorconfig`):**
    - Explicit local variable types (`Domain domain = ...;`, never `var`).
    - Explicit lambda parameter types (`(DomainEntity domain) => ...`).
    - CLR type names (`String`, `Boolean`, `Int32`, `Object`) over keywords (`string`, `bool`, `int`, `object`).
    - File-scoped namespaces, `<Nullable>enable</Nullable>`, and 4-space indented XML doc comments.
2. **Security-First Secret Handling:**
    - Keep `[SecretData]` / `DataTaxonomy.Secret` redaction active and maintain `PrintMembers` overrides redacting
      secrets on credential records.
    - Never expose decrypted credentials in read projections (`ProviderAccountSummary`, `DomainSummary`), logs, or
      re-rendered HTML inputs.
3. **Architecture Patterns Already Working Well:**
    - Vertical-slice feature organization in `Application/Features/*` and `Host/Features/*`.
    - Separate EF Core persistence entities (`DomainEntity`, `ProviderAccountEntity`) decoupled from Core aggregates
      (`Domain`, `ProviderAccount`).
    - Lightweight zero-dependency CQRS pipeline (`IDispatcher` + `IPipelineBehavior<,>`).
    - `TimeProvider` injection in `AwsSigV4Handler` + `FakeTimeProvider` in tests.
