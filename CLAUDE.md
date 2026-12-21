# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

All `dotnet` commands must be run from the `./src` directory.

```bash
dotnet restore
dotnet build --no-restore -warnaserror
dotnet format --verify-no-changes             # check code style (CI enforces this)
dotnet format                                  # auto-fix code style
dotnet test --no-build                        # run xUnit tests (requires prior build)
dotnet pack --configuration Release -p:Version=<version> --output .
```

CI additionally passes `-p:AssemblyVersion` (pinned to the major) and `-p:FileVersion`; see `.github/workflows/publish-nuget.yml`.

The test project (`Tests/Pure.RelationalSchema.Storage.Abstractions.Tests`) targets `net11.0`
only. It pins the documented ways of applying LINQ operators to an `IStoredTableDataSet`
(see the `<remarks>` on that interface): each documented form is compiled and run against a
fake data set. There is no coverage gate or mutation testing, since the library has no
executable code.

## Architecture

This is an **interfaces-only NuGet library** — no implementations. Every file defines exactly
one interface.

**Interface hierarchy:**

- `ICell` — wraps a single `IString` value representing one database cell
- `IRow` — maps `IColumn` → `ICell` for a single row via `IReadOnlyDictionary<IColumn, ICell>`
- `IStoredTableDataSet` — extends both `IQueryable<IRow>` and `IAsyncEnumerable<IRow>`; carries
  `ITable TableSchema` identifying which table the data belongs to. On .NET 10+ LINQ operators
  applied directly to it are ambiguous (CS0121); callers cast or assign it to one of the two
  interfaces first. The interface stays as it is.
- `IStoredSchemaDataSet` — extends `IReadOnlyDictionary<ITable, IStoredTableDataSet>`; carries
  `ISchema Schema` for the full schema

`IColumn`, `ITable`, and `ISchema` are defined in `Pure.RelationalSchema.Abstractions` (the
schema-description layer). This package sits above it, adding the data-access layer on top of
those structural abstractions.

**Multi-targeting:** net7.0, net8.0, net9.0, net10.0, net11.0. All interfaces must remain AOT-compatible
(`IsAotCompatible=true`).

**Publishing:** triggered by pushing a semver tag (e.g. `1.0.0`). The tag name becomes the
`PackageVersion`. Packages are published to both GitHub Packages and NuGet.org.

## Code Style

Enforced via `.editorconfig` and `dotnet format --verify-no-changes` in CI:

- No `var` — always use explicit types
- File-scoped namespaces required (`csharp_style_namespace_declarations = file_scoped`)
- Expression-bodied members on properties, indexers, and accessors; block bodies on methods and
  constructors
- `using` directives must appear outside the namespace
- Braces required for all code blocks
- Implicit object creation disallowed — `new SomeType()` not `new()`
- Max line length: 90 characters

## Commit Messages

Do not mention Claude or AI assistance in commit messages.
