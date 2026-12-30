# Koi Club Visits -Agent Instructions

## Project Overview

Build a website for koi clubs in the United Kingdom to arrange visits to other clubs. A host club can plan a visit day and create an itinerary that helps visitors coordinate transport between members' ponds. Members can maintain profiles for their ponds and koi, including the address and postcode needed for visit planning.

Detailed requirements will arrive in a user stories document. Treat accepted user stories as the source of truth for product behavior. Do not invent workflows or business rules where the stories are silent; keep implementation choices small and record assumptions when they affect behavior.

## Target Framework & Language

- **Framework**: .NET 10.0 (`net10.0`)
- **Language Version**: Latest C# features enabled
- **Nullable Reference Types**: Enabled project-wide
- **Implicit Usings**: Enabled
- **Treat Warnings as Errors**: Enabled globally

## Project Structure

```
├── src/                        # Source code projects
├── tests/                      # Test projects
├── Directory.Build.props       # Shared properties for all projects
├── Directory.Packages.props    # Central Package Management (CPM) configuration
└── KoiClubVisits.slnx          # Solution file (XML format)
```

## Build Configuration

### Central Package Management

- Uses **MSBuild Central Package Management** (`ManagePackageVersionsCentrally=true`)
- All package versions are managed in [Directory.Packages.props](Directory.Packages.props)
- Individual projects reference packages WITHOUT version numbers in their `.csproj` files
- When adding a new package: Add `<PackageVersion Include="PackageName" Version="x.y.z" />` to [Directory.Packages.props](Directory.Packages.props)

### Compiler Settings

- **Treat Warnings As Errors**: Enabled (`TreatWarningsAsErrors=true`)
- **XML Documentation**: Warning 1591 (missing XML comments) is suppressed via `NoWarn`
- All projects automatically inherit settings from [Directory.Build.props](Directory.Build.props)

## Code Style Conventions

Follow `.editorconfig` for coding style. Use Windows line endings (CRLF) when creating or editing text files in the working tree. Keep LF for shell scripts (`*.sh`) as specified in `.editorconfig`.


## Technology and architecture

- Use C# and Blazor on ASP.NET Core. Support both Interactive Server and Interactive WebAssembly render modes. Design shared UI components to work in either mode; keep server-only services and operations behind server-side application/API boundaries, and do not assume a component always runs on the server.
- Use .NET Aspire for local orchestration and service defaults where appropriate. Keep application logic independent of Aspire so it can also run in its intended deployment environment.
- Keep all solution and application code under `src/`. Put automated tests under `src/` as well, unless the repository later establishes a different convention.
- Use Clean Architecture boundaries. The domain owns business concepts and invariants; application code owns use cases; infrastructure implements persistence and external integrations; the web project is an entry point and UI. Keep dependencies pointing inward.
- Use CQRS for application use cases: commands change state and queries read state. Keep handlers focused and avoid adding a mediator library unless the solution or user stories call for one.
- Use dependency injection and asynchronous I/O. Pass cancellation tokens through application and infrastructure operations when practical.
- Keep persistence and provider choices consistent with existing solution configuration. Do not add a database provider or schema assumptions before requirements call for them.

## Suggested solution layout

Adapt names to the actual solution and established conventions; keep projects under `src/`.

```text
src/
  KoiClubVisits.AppHost/          # Aspire app orchestration
  KoiClubVisits.ServiceDefaults/  # Shared Aspire service configuration
  KoiClubVisits.Web/              # Blazor UI and application entry point
  KoiClubVisits.Domain/           # Entities, value objects, domain rules
  KoiClubVisits.Application/      # CQRS use cases, contracts, validation
  KoiClubVisits.Infrastructure/   # Persistence and external integrations
  KoiClubVisits.Tests/            # xUnit unit tests (or split by layer)
```

Do not create empty projects or folders until they are needed. Keep project references aligned with the architecture: Web and Infrastructure may depend on Application; Application may depend on Domain; Domain should have no project dependency on outer layers.

## Validation, testing, and observability

- Use FluentValidation for use-case and cross-field rules. Use DataAnnotations where they are useful for UI model binding and immediate form feedback. Avoid maintaining conflicting copies of the same rule; share or compose rules where practical.
- Use xUnit for automated tests and Moq for test doubles. Prefer testing domain rules and application behavior without infrastructure. Add integration tests when a story depends on persistence, hosting, or an external boundary.
- Use Serilog for structured application logging. Do not log secrets, credentials, or full personal addresses/postcodes unless there is a clear operational need and appropriate safeguards.
- Support OpenTelemetry for traces, metrics, and logs through the Aspire service defaults and app instrumentation. Keep telemetry configuration consistent across services.
- Caching may use `IMemoryCache`, Redis, or SQL Server distributed cache as requirements and deployment needs become clear. Start with the simplest justified option, define expiry/invalidation behavior, and never treat cached data as authoritative.

## Reactive, JSON-driven forms

- Build data-entry UI as reactive Blazor forms: bind controls to a form state/model, reflect edits immediately, and update validation and dependent fields as values change. Use Blazor `EditForm` and binding primitives or a small reusable form component system; do not assume Angular's Reactive Forms APIs exist in Blazor.
- Keep the form's data definition separate from its presentation definition. Store each in its own JSON file/resource: the data definition describes field keys, value types, defaults, and applicable validation identifiers; the presentation definition describes labels, help text, grouping, ordering, and control types. Associate the two explicitly by a stable form identifier.
- Treat JSON definitions as configuration, not executable code. Map only supported field types, controls, and validation identifiers through an allow-listed registry. Reject malformed or unsupported definitions with a clear configuration error; never evaluate arbitrary expressions or load arbitrary component/type names from JSON.
- Parse and validate form definitions at a clear boundary, then render them through reusable Blazor components. Keep form state and domain/application models distinct where the form needs display-only values or partial input.
- Keep business validation in Application using FluentValidation. Use DataAnnotations and Blazor validation for immediate form feedback where suitable, but ensure server-side use-case validation remains authoritative. JSON may select approved validation rules; it must not redefine domain invariants.
- Keep JSON definitions versionable and include examples or documentation when a new supported field/control type is added. Do not put user-entered records in these definition files; persisted user data belongs in the application's data store.

## Product data and privacy

- Treat member contact details, home addresses, and postcodes as personal data. Collect and expose only what a feature needs; restrict pond location details to authorized visit planning and club membership contexts as the user stories define.
- Do not put real member data, secrets, or production connection strings in source control, test fixtures, logs, or sample configuration. Use clearly fictional test data.
- Model a club, member, pond, koi, visit, and itinerary only as requirements become clear. Preserve the distinction between a member's profile, pond location, and visit-day schedule where the domain requires it.
- Transport planning should use the address/postcode information supplied for the purpose of arranging a visit. Do not assume a routing provider, geocoding service, or automatic optimization behavior until a story specifies it.

## Implementation conventions

- Follow the repository's existing formatting and naming conventions. Use standard C# naming: PascalCase for public types and members, camelCase for locals and private fields, and descriptive names for commands, queries, handlers, and validators.
- Keep Razor components focused on presentation and interaction. Put use-case logic in Application and persistence/integration code in Infrastructure.
- Use explicit result and error handling that the UI can present safely. Avoid exposing exception details to users.
- Prefer configuration via the .NET configuration system and environment variables for deployment-specific values. Do not commit secrets.
- Make the smallest change that fulfills a user story, and update relevant documentation when behavior or setup changes.

## Working with user stories

When the user stories document is added, read it before implementing features. Link each change to the story's acceptance criteria, clarify only blocking ambiguities, and keep tests focused on those criteria. Do not infer additional roles, permissions, notifications, route optimization, booking approval rules, or koi data fields without story support.

## Build and verification

Use the solution's actual SDK and project files once they exist. Typical commands, adjusted to the solution name, are:

```powershell
dotnet restore
dotnet build
dotnet test
dotnet run --project src/KoiClubVisits.AppHost
```

Do not claim a build or test passed unless it was run and completed successfully. For code changes, run the narrowest relevant verification available, then report the commands and outcomes.
