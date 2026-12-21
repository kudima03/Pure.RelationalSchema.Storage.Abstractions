using System.Linq.Expressions;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Storage.Abstractions.Tests.Fakes;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Storage.Abstractions.Tests;

public sealed record StoredTableDataSetQueryingTests
{
    [Fact]
    public void FilterAfterAssignmentToQueryable()
    {
        IStoredTableDataSet rows = DataSet();
        IQueryable<IRow> query = rows;
        IQueryable<IRow> filtered = query.Where(row => row.Cells.Count > 0);
        AssertQueryableWhere(rows, filtered);
    }

    [Fact]
    public void FilterAfterCastToQueryable()
    {
        IStoredTableDataSet rows = DataSet();
        IQueryable<IRow> filtered = ((IQueryable<IRow>)rows).Where(row =>
            row.Cells.Count > 0
        );
        AssertQueryableWhere(rows, filtered);
    }

    [Fact]
    public void FilterAfterAsQueryable()
    {
        IStoredTableDataSet rows = DataSet();
        IQueryable<IRow> filtered = rows.AsQueryable().Where(row => row.Cells.Count > 0);
        AssertQueryableWhere(rows, filtered);
    }

    [Fact]
    public void ReturnSameDataSetFromAsQueryable()
    {
        IStoredTableDataSet rows = DataSet();
        Assert.Same(rows, rows.AsQueryable());
    }

    [Fact]
    public void FilterWithQuerySyntaxAfterCastToQueryable()
    {
        IStoredTableDataSet rows = DataSet();
        IQueryable<IRow> filtered =
            from row in (IQueryable<IRow>)rows
            where row.Cells.Count > 0
            select row;
        AssertQueryableWhere(rows, filtered);
    }

    [Fact]
    public async Task FilterAfterCastToAsyncEnumerable()
    {
        IStoredTableDataSet rows = DataSet();
        IAsyncEnumerable<IRow> filtered = ((IAsyncEnumerable<IRow>)rows).Where(row =>
            row.Cells.Count > 0
        );
        Assert.Equal(1, await filtered.CountAsync());
    }

    [Fact]
    public async Task StreamWithAwaitForeach()
    {
        IStoredTableDataSet rows = DataSet();
        int count = 0;
        await foreach (IRow row in rows)
        {
            count += row.Cells.Count;
        }
        Assert.Equal(1, count);
    }

    private static FakeStoredTableDataSet DataSet()
    {
        return new FakeStoredTableDataSet(
            new FakeTable(),
            new FakeRow(new Dictionary<IColumn, ICell>()),
            new FakeRow(
                new Dictionary<IColumn, ICell>
                {
                    [new FakeColumn()] = new FakeCell(new String("Alice")),
                }
            )
        );
    }

    private static void AssertQueryableWhere(
        IStoredTableDataSet rows,
        IQueryable<IRow> filtered
    )
    {
        MethodCallExpression call = Assert.IsType<MethodCallExpression>(
            filtered.Expression,
            exactMatch: false
        );
        Assert.Equal(typeof(Queryable), call.Method.DeclaringType);
        Assert.Equal(nameof(Queryable.Where), call.Method.Name);
        Assert.Same(rows.Expression, call.Arguments[0]);
        _ = Assert.Single(filtered);
    }
}
