using System.Linq.Expressions;
using Pure.RelationalSchema.Storage.Abstractions.Tests.Fakes;

namespace Pure.RelationalSchema.Storage.Abstractions.Tests;

public sealed record StoredTableDataSetLinqTests
{
    private static readonly IRow[] Others = [new FakeRow(1), new FakeRow(4)];

    private readonly IStoredTableDataSet _rows = new FakeTableDataSet(
        new FakeRow(0),
        new FakeRow(1),
        new FakeRow(2)
    );

    [Fact]
    public void FiltersRows()
    {
        Assert.Equal(2, _rows.Where(x => x.Cells.Count > 0).Count());
    }

    [Fact]
    public void FiltersOrdersAndProjectsRowsInQuerySyntax()
    {
        IQueryable<int> counts =
            from row in _rows
            where row.Cells.Count > 0
            orderby row.Cells.Count descending
            select row.Cells.Count;

        Assert.Equal([2, 1], counts);
    }

    [Fact]
    public void JoinsDataSetsInQuerySyntax()
    {
        IStoredTableDataSet others = new FakeTableDataSet(Others);
        IQueryable<int> counts =
            from row in _rows
            join other in others on row.Cells.Count equals other.Cells.Count
            from cell in other.Cells.Values
            group cell by row.Cells.Count into cells
            select cells.Count();

        Assert.Equal([1], counts);
    }

    [Fact]
    public void AmbiguousCallsBindToTheOperatorsOfTheDataSet()
    {
        Assert.All(
            [
                Owner((rows, others) => rows.Where(x => x.Cells.Count > 0)),
                Owner((rows, others) => rows.Select(x => x.Cells.Count)),
                Owner((rows, others) => rows.Take(1)),
                Owner((rows, others) => rows.Cast<object>()),
                Owner((rows, others) => rows.Distinct(EqualityComparer<IRow>.Default)),
                Owner(
                    (rows, others) =>
                        rows.OrderBy(x => x.Cells.Count, Comparer<int>.Default)
                ),
                Owner((rows, others) => rows.Concat(others)),
                Owner((rows, others) => rows.Zip(others)),
                Owner(
                    (rows, others) =>
                        rows.Join(
                            others,
                            x => x.Cells.Count,
                            x => x.Cells.Count,
                            (row, other) => other,
                            EqualityComparer<int>.Default
                        )
                ),
            ],
            owner => Assert.Equal(typeof(StoredTableDataSetQueryable), owner)
        );
    }

    [Fact]
    public void UnambiguousCallsStillBindToTheOperatorsOfQueryable()
    {
        Assert.All(
            [
                Owner((rows, others) => rows.Count()),
                Owner((rows, others) => rows.First()),
                Owner((rows, others) => rows.Any(x => x.Cells.Count > 0)),
                Owner((rows, others) => rows.Distinct()),
                Owner((rows, others) => rows.OrderBy(x => x.Cells.Count)),
                Owner((rows, others) => rows.GroupBy(x => x.Cells.Count)),
                Owner((rows, others) => rows.Concat(Others)),
                Owner((rows, others) => rows.Union(others)),
                Owner(
                    (rows, others) =>
                        rows.Join(
                            others,
                            x => x.Cells.Count,
                            x => x.Cells.Count,
                            (row, other) => other
                        )
                ),
            ],
            owner => Assert.Equal(typeof(Queryable), owner)
        );
    }

    [Fact]
    public void QueriesDataSetNestedInQuery()
    {
        IStoredTableDataSet others = new FakeTableDataSet(Others);

        Assert.Equal(
            [1],
            _rows
                .Where(row =>
                    others.Where(other => other.Cells.Count == row.Cells.Count).Any()
                )
                .Select(x => x.Cells.Count)
        );
    }

    [Fact]
    public async Task EnumeratesRowsAsynchronously()
    {
        List<IRow> rows = [];

        await foreach (IRow row in _rows)
        {
            rows.Add(row);
        }

        Assert.Equal(_rows.AsEnumerable(), rows);
    }

    [Fact]
    public async Task AggregatesRowsAsynchronously()
    {
        Assert.Equal(3, await _rows.CountAsync());
    }

    private static Type? Owner<T>(
        Expression<Func<IStoredTableDataSet, IStoredTableDataSet, T>> call
    )
    {
        return ((MethodCallExpression)call.Body).Method.DeclaringType;
    }
}
