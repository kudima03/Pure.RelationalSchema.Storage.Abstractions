# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

All `dotnet` commands must be run from the `./src` directory.

```bash
dotnet restore
dotnet build --no-restore -warnaserror
dotnet format --verify-no-changes             # check code style (CI enforces this)
dotnet format                                  # auto-fix code style
dotnet test --no-build --verbosity normal      # run xUnit tests
dotnet pack --configuration Release -p:Version=<version> --output .
```

CI additionally passes `-p:AssemblyVersion` (pinned to the major) and `-p:FileVersion`; see `.github/workflows/publish-nuget.yml`.

CI (`.github/workflows/build-and-check.yml`) builds, checks formatting, runs the tests with
coverage (fails below 98% line coverage, warns below 99%) and runs Stryker
(`dotnet tool restore && dotnet stryker --mutation-level Complete --break-at 98`).

## Architecture

This is a **contracts NuGet library**: interfaces without implementations, one per file, plus one
static class of extension methods, `StoredTableDataSetQueryable`.

**Interface hierarchy:**

- `ICell` — wraps a single `IString` value representing one database cell
- `IRow` — maps `IColumn` → `ICell` for a single row via `IReadOnlyDictionary<IColumn, ICell>`
- `IStoredTableDataSet` — extends both `IQueryable<IRow>` and `IAsyncEnumerable<IRow>`; carries
  `ITable TableSchema` identifying which table the data belongs to
- `IStoredSchemaDataSet` — extends `IReadOnlyDictionary<ITable, IStoredTableDataSet>`; carries
  `ISchema Schema` for the full schema

**LINQ on `IStoredTableDataSet`:** since .NET 10 `System.Linq.AsyncEnumerable` declares operators
of the same names as `System.Linq.Queryable`, so `dataSet.Where(...)` is ambiguous (CS0121) for a
type that is both an `IQueryable<IRow>` and an `IAsyncEnumerable<IRow>`.
`StoredTableDataSetQueryable` (compiled for net10.0 and later only, `#if NET10_0_OR_GREATER`)
declares the ambiguous operators for `IStoredTableDataSet` itself, which overload resolution
prefers, and each method only returns the `Queryable` operator with the same arguments. Rules:

- It holds **exactly the ambiguous calls**: a `Queryable` operator over `IQueryable<T>` (or
  `IQueryable`) for which `AsyncEnumerable` declares an operator of the same name and number of
  parameters, with a delegate for each expression and an `IAsyncEnumerable<T>` for each
  `IEnumerable<T>`. Where `AsyncEnumerable` only has an optional comparer more, the compiler
  already picks `Queryable` (`OrderBy(key)`, `Distinct()`, `Join` without a comparer), and such
  calls must keep binding to `Queryable`: do not add them.
- An operator with a second sequence is ambiguous only when that sequence is a dataset too, so
  the method takes `IStoredTableDataSet` there (and `IRow` for its element type).
- Signatures copy `Queryable`'s (parameter names, nullability, tuple element names, optional
  parameters, `notnull` constraints); operators that exist only from .NET 11 are under
  `#if NET11_0_OR_GREATER`.
- `StoredTableDataSetQueryableSurfaceTests` derives the expected set from the runtime by
  reflection and fails when a new .NET release adds an ambiguous operator; it is skipped when the
  tests roll forward to a later runtime than they are built for (`FactOnTargetRuntime`).
- Inside the lambda of another query the call is bound to these methods too, so the expression
  tree holds them; translating providers must read them as the `Queryable` operators.

`IColumn`, `ITable`, and `ISchema` are defined in `Pure.RelationalSchema.Abstractions` (the
schema-description layer). This package sits above it, adding the data-access layer on top of
those structural abstractions.

**Multi-targeting:** net7.0, net8.0, net9.0, net10.0, net11.0. All interfaces must remain AOT-compatible
(`IsAotCompatible=true`).

**Testing:** `Tests/Pure.RelationalSchema.Storage.Abstractions.Tests` (xUnit, net10.0 and net11.0;
`RollForward=Major`, so the net10.0 tests run on a later runtime when .NET 10 is not installed).
The tests are compile-level: `StoredTableDataSetQueryableTests` calls every `Queryable` operator
shared with `AsyncEnumerable` on a value typed `IStoredTableDataSet` and asserts the query is the
same `Queryable` call as on an `IQueryable<IRow>`; `StoredTableDataSetLinqTests` covers query
syntax, which calls bind where, and asynchronous enumeration. The fakes are hand-written; the
test project references no other Pure package.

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
