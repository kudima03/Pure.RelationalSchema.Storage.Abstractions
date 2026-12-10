# Pure.RelationalSchema.Storage.Abstractions

Base interfaces for reading stored relational schema data in the **Pure** ecosystem.

[![.NET build & test](https://github.com/kudima03/Pure.RelationalSchema.Storage.Abstractions/actions/workflows/build-and-check.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.RelationalSchema.Storage.Abstractions/actions/workflows/build-and-check.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.RelationalSchema.Storage.Abstractions/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.RelationalSchema.Storage.Abstractions/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.RelationalSchema.Storage.Abstractions)](https://www.nuget.org/packages/Pure.RelationalSchema.Storage.Abstractions)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

`Pure.RelationalSchema.Storage.Abstractions` defines a set of minimal, read-only interfaces for
accessing data persisted in a relational schema store. Consumers code against
`IStoredSchemaDataSet` and `IStoredTableDataSet` without coupling to any particular database
technology.

## Interfaces

| Name | Namespace | Description |
|------|-----------|-------------|
| `ICell` | `Pure.RelationalSchema.Storage.Abstractions` | A single cell value in a row, exposed as `IString` |
| `IRow` | `Pure.RelationalSchema.Storage.Abstractions` | A row of cells keyed by column schema (`IReadOnlyDictionary<IColumn, ICell>`) |
| `IStoredTableDataSet` | `Pure.RelationalSchema.Storage.Abstractions` | Queryable and async-enumerable dataset for a single table; carries its `ITable` schema |
| `IStoredSchemaDataSet` | `Pure.RelationalSchema.Storage.Abstractions` | Read-only dictionary of table datasets keyed by `ITable`; carries its `ISchema` |

## Extensions

| Name | Namespace | Description |
|------|-----------|-------------|
| `StoredTableDataSetQueryable` | `Pure.RelationalSchema.Storage.Abstractions` | The operators of `System.Linq.Queryable` for `IStoredTableDataSet` whose call would otherwise be ambiguous with `System.Linq.AsyncEnumerable` (.NET 10 and later) |

## LINQ on a table dataset

`IStoredTableDataSet` is both an `IQueryable<IRow>` and an `IAsyncEnumerable<IRow>`. Since
.NET 10 `System.Linq` declares `Where`, `Select`, `Take` and other operators for both, under the
same names, so a call such as `dataSet.Where(...)` would be ambiguous (CS0121).
`StoredTableDataSetQueryable` (.NET 10 and later) resolves it in favour of the query: it declares
each ambiguous operator for the dataset itself and forwards it to `System.Linq.Queryable`, so the
call returns the same `IQueryable` it returns for an `IQueryable<IRow>`, built by the provider of
the dataset.

```csharp
IQueryable<IRow> filled = dataSet[table].Where(row => row.Cells.Count > 0);

IQueryable<int> counts =
    from row in dataSet[table]
    orderby row.Cells.Count
    select row.Cells.Count;
```

- The operators are extension methods of the namespace `Pure.RelationalSchema.Storage.Abstractions`,
  so the file needs `using Pure.RelationalSchema.Storage.Abstractions;` (or a global using).
- Only the ambiguous calls are declared. Every other call (`Count`, `First`, `OrderBy` without a
  comparer, `Join` without a comparer, `Concat` with a list, ...) binds to `System.Linq.Queryable`
  directly, as before.
- A delegate that is not a lambda (`Func<IRow, bool> filter; dataSet.Where(filter)`) is no query
  operator and stays ambiguous between `Enumerable` and `AsyncEnumerable`: call `AsEnumerable()` or
  cast to `IAsyncEnumerable<IRow>` first.
- The asynchronous operators that return a sequence are reached through
  `IAsyncEnumerable<IRow>`: `((IAsyncEnumerable<IRow>)dataSet).Where(...)`. `await foreach` and the
  operators that return a task (`CountAsync`, `ToArrayAsync`, ...) work on the dataset as it is.
- For providers: a call written inside the lambda of another query
  (`parents.Where(parent => children.Where(...).Any())`, `children` a dataset) puts the method of
  `StoredTableDataSetQueryable` into the expression tree. It stands for the operator of
  `System.Linq.Queryable` with the same name and arguments.

## Design Principles

- **Contracts only** — interfaces without implementations or business logic, one per file; the
  only code is `StoredTableDataSetQueryable`, whose methods forward to `System.Linq.Queryable`
- **AOT-compatible** — all interfaces are safe for ahead-of-time compilation
- **Schema-driven** — data access is always scoped to a typed schema; raw string column names
  are never used

## Dependencies

- [`Pure.RelationalSchema.Abstractions`](https://github.com/kudima03/Pure.RelationalSchema.Abstractions/tree/1.2.0) —
  interfaces describing the relational schema structure: tables, columns, indices, and foreign keys

## Target Frameworks

- .NET 7
- .NET 8
- .NET 9
- .NET 10
- .NET 11

## Installation

```
dotnet add package Pure.RelationalSchema.Storage.Abstractions
```

## Usage

```csharp
async Task ReadAll(IStoredSchemaDataSet dataSet)
{
    foreach (ITable table in dataSet.Schema.Tables)
    {
        IStoredTableDataSet tableData = dataSet[table];

        await foreach (IRow row in tableData)
        {
            foreach ((IColumn column, ICell cell) in row.Cells)
            {
                Console.WriteLine($"{column.Name}: {cell.Value}");
            }
        }
    }
}
```
