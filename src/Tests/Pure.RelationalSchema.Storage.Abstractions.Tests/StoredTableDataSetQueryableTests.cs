using System.Linq.Expressions;
using Pure.RelationalSchema.Storage.Abstractions.Tests.Fakes;

namespace Pure.RelationalSchema.Storage.Abstractions.Tests;

public sealed record StoredTableDataSetQueryableTests
{
    private static readonly IRow Row = new FakeRow(3);

    private static readonly IRow[] Others = [Row, new FakeRow(4)];

    private static readonly int[] Counts = [1, 2, 5];

    private readonly IStoredTableDataSet _rows;

    private readonly IStoredTableDataSet _others;

    private readonly IQueryable<IRow> _queryable;

    public StoredTableDataSetQueryableTests()
    {
        _rows = new FakeTableDataSet(new FakeRow(0), new FakeRow(1), new FakeRow(2));
        _others = new FakeTableDataSet(Others);
        _queryable = _rows;
    }

    [Fact]
    public void AggregateByIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.AggregateBy(x => x.Cells.Count, 0, (sum, x) => sum + 1),
            _queryable.AggregateBy(x => x.Cells.Count, 0, (sum, x) => sum + 1)
        );
        AssertSameOperator(
            _rows.AggregateBy(
                x => x.Cells.Count,
                0,
                (sum, x) => sum + 1,
                EqualityComparer<int>.Default
            ),
            _queryable.AggregateBy(
                x => x.Cells.Count,
                0,
                (sum, x) => sum + 1,
                EqualityComparer<int>.Default
            )
        );
        AssertSameOperator(
            _rows.AggregateBy(x => x.Cells.Count, key => key, (sum, x) => sum + 1),
            _queryable.AggregateBy(x => x.Cells.Count, key => key, (sum, x) => sum + 1)
        );
        AssertSameOperator(
            _rows.AggregateBy(
                x => x.Cells.Count,
                key => key,
                (sum, x) => sum + 1,
                EqualityComparer<int>.Default
            ),
            _queryable.AggregateBy(
                x => x.Cells.Count,
                key => key,
                (sum, x) => sum + 1,
                EqualityComparer<int>.Default
            )
        );
    }

    [Fact]
    public void AppendIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Append(Row), _queryable.Append(Row));
    }

    [Fact]
    public void CastIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Cast<object>(), _queryable.Cast<object>());
    }

    [Fact]
    public void ChunkIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Chunk(2), _queryable.Chunk(2));
    }

    [Fact]
    public void ConcatIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Concat(Others), _queryable.Concat(Others));
        AssertSameOperator(_rows.Concat(_others), _queryable.Concat(_others));
    }

    [Fact]
    public void CountByIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.CountBy(x => x.Cells.Count),
            _queryable.CountBy(x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.CountBy(x => x.Cells.Count, EqualityComparer<int>.Default),
            _queryable.CountBy(x => x.Cells.Count, EqualityComparer<int>.Default)
        );
    }

    [Fact]
    public void DefaultIfEmptyIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.DefaultIfEmpty(), _queryable.DefaultIfEmpty());
        AssertSameOperator(_rows.DefaultIfEmpty(Row), _queryable.DefaultIfEmpty(Row));
    }

    [Fact]
    public void DistinctIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Distinct(), _queryable.Distinct());
        AssertSameOperator(
            _rows.Distinct(EqualityComparer<IRow>.Default),
            _queryable.Distinct(EqualityComparer<IRow>.Default)
        );
    }

    [Fact]
    public void DistinctByIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.DistinctBy(x => x.Cells.Count),
            _queryable.DistinctBy(x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.DistinctBy(x => x.Cells.Count, EqualityComparer<int>.Default),
            _queryable.DistinctBy(x => x.Cells.Count, EqualityComparer<int>.Default)
        );
    }

    [Fact]
    public void ExceptIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Except(Others), _queryable.Except(Others));
        AssertSameOperator(
            _rows.Except(Others, EqualityComparer<IRow>.Default),
            _queryable.Except(Others, EqualityComparer<IRow>.Default)
        );
        AssertSameOperator(_rows.Except(_others), _queryable.Except(_others));
        AssertSameOperator(
            _rows.Except(_others, EqualityComparer<IRow>.Default),
            _queryable.Except(_others, EqualityComparer<IRow>.Default)
        );
    }

    [Fact]
    public void ExceptByIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.ExceptBy(Counts, x => x.Cells.Count),
            _queryable.ExceptBy(Counts, x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.ExceptBy(Counts, x => x.Cells.Count, EqualityComparer<int>.Default),
            _queryable.ExceptBy(Counts, x => x.Cells.Count, EqualityComparer<int>.Default)
        );
        AssertSameOperator(
            _rows.ExceptBy(_others, x => x),
            _queryable.ExceptBy(_others, x => x)
        );
        AssertSameOperator(
            _rows.ExceptBy(_others, x => x, EqualityComparer<IRow>.Default),
            _queryable.ExceptBy(_others, x => x, EqualityComparer<IRow>.Default)
        );
    }

    [Fact]
    public void IntersectIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Intersect(Others), _queryable.Intersect(Others));
        AssertSameOperator(
            _rows.Intersect(Others, EqualityComparer<IRow>.Default),
            _queryable.Intersect(Others, EqualityComparer<IRow>.Default)
        );
        AssertSameOperator(_rows.Intersect(_others), _queryable.Intersect(_others));
        AssertSameOperator(
            _rows.Intersect(_others, EqualityComparer<IRow>.Default),
            _queryable.Intersect(_others, EqualityComparer<IRow>.Default)
        );
    }

    [Fact]
    public void IntersectByIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.IntersectBy(Counts, x => x.Cells.Count),
            _queryable.IntersectBy(Counts, x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.IntersectBy(Counts, x => x.Cells.Count, EqualityComparer<int>.Default),
            _queryable.IntersectBy(
                Counts,
                x => x.Cells.Count,
                EqualityComparer<int>.Default
            )
        );
        AssertSameOperator(
            _rows.IntersectBy(_others, x => x),
            _queryable.IntersectBy(_others, x => x)
        );
        AssertSameOperator(
            _rows.IntersectBy(_others, x => x, EqualityComparer<IRow>.Default),
            _queryable.IntersectBy(_others, x => x, EqualityComparer<IRow>.Default)
        );
    }

    [Fact]
    public void UnionIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Union(Others), _queryable.Union(Others));
        AssertSameOperator(
            _rows.Union(Others, EqualityComparer<IRow>.Default),
            _queryable.Union(Others, EqualityComparer<IRow>.Default)
        );
        AssertSameOperator(_rows.Union(_others), _queryable.Union(_others));
        AssertSameOperator(
            _rows.Union(_others, EqualityComparer<IRow>.Default),
            _queryable.Union(_others, EqualityComparer<IRow>.Default)
        );
    }

    [Fact]
    public void UnionByIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.UnionBy(Others, x => x.Cells.Count),
            _queryable.UnionBy(Others, x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.UnionBy(Others, x => x.Cells.Count, EqualityComparer<int>.Default),
            _queryable.UnionBy(Others, x => x.Cells.Count, EqualityComparer<int>.Default)
        );
        AssertSameOperator(
            _rows.UnionBy(_others, x => x.Cells.Count),
            _queryable.UnionBy(_others, x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.UnionBy(_others, x => x.Cells.Count, EqualityComparer<int>.Default),
            _queryable.UnionBy(_others, x => x.Cells.Count, EqualityComparer<int>.Default)
        );
    }

    [Fact]
    public void GroupByKeyIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.GroupBy(x => x.Cells.Count),
            _queryable.GroupBy(x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.GroupBy(x => x.Cells.Count, EqualityComparer<int>.Default),
            _queryable.GroupBy(x => x.Cells.Count, EqualityComparer<int>.Default)
        );
    }

    [Fact]
    public void GroupByKeyAndElementIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.GroupBy(x => x.Cells.Count, x => x.Cells),
            _queryable.GroupBy(x => x.Cells.Count, x => x.Cells)
        );
        AssertSameOperator(
            _rows.GroupBy(
                x => x.Cells.Count,
                x => x.Cells,
                EqualityComparer<int>.Default
            ),
            _queryable.GroupBy(
                x => x.Cells.Count,
                x => x.Cells,
                EqualityComparer<int>.Default
            )
        );
    }

    [Fact]
    public void GroupByKeyAndResultIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.GroupBy(x => x.Cells.Count, (key, rows) => key),
            _queryable.GroupBy(x => x.Cells.Count, (key, rows) => key)
        );
        AssertSameOperator(
            _rows.GroupBy(
                x => x.Cells.Count,
                (key, rows) => key,
                EqualityComparer<int>.Default
            ),
            _queryable.GroupBy(
                x => x.Cells.Count,
                (key, rows) => key,
                EqualityComparer<int>.Default
            )
        );
    }

    [Fact]
    public void GroupByKeyElementAndResultIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.GroupBy(x => x.Cells.Count, x => x.Cells, (key, cells) => key),
            _queryable.GroupBy(x => x.Cells.Count, x => x.Cells, (key, cells) => key)
        );
        AssertSameOperator(
            _rows.GroupBy(
                x => x.Cells.Count,
                x => x.Cells,
                (key, cells) => key,
                EqualityComparer<int>.Default
            ),
            _queryable.GroupBy(
                x => x.Cells.Count,
                x => x.Cells,
                (key, cells) => key,
                EqualityComparer<int>.Default
            )
        );
    }

    [Fact]
    public void GroupJoinIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.GroupJoin(Counts, x => x.Cells.Count, x => x, (row, counts) => row),
            _queryable.GroupJoin(Counts, x => x.Cells.Count, x => x, (row, counts) => row)
        );
        AssertSameOperator(
            _rows.GroupJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                (row, counts) => row,
                EqualityComparer<int>.Default
            ),
            _queryable.GroupJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                (row, counts) => row,
                EqualityComparer<int>.Default
            )
        );
        AssertSameOperator(
            _rows.GroupJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, others) => row
            ),
            _queryable.GroupJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, others) => row
            )
        );
        AssertSameOperator(
            _rows.GroupJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, others) => row,
                EqualityComparer<int>.Default
            ),
            _queryable.GroupJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, others) => row,
                EqualityComparer<int>.Default
            )
        );
    }

#if NET11_0_OR_GREATER
    [Fact]
    public void GroupJoinWithoutResultIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.GroupJoin(Counts, x => x.Cells.Count, x => x),
            _queryable.GroupJoin(Counts, x => x.Cells.Count, x => x)
        );
        AssertSameOperator(
            _rows.GroupJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                EqualityComparer<int>.Default
            ),
            _queryable.GroupJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                EqualityComparer<int>.Default
            )
        );
        AssertSameOperator(
            _rows.GroupJoin(_others, x => x.Cells.Count, x => x.Cells.Count),
            _queryable.GroupJoin(_others, x => x.Cells.Count, x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.GroupJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                EqualityComparer<int>.Default
            ),
            _queryable.GroupJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                EqualityComparer<int>.Default
            )
        );
    }
#endif

    [Fact]
    public void IndexIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Index(), _queryable.Index());
    }

    [Fact]
    public void JoinIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.Join(Counts, x => x.Cells.Count, x => x, (row, count) => count),
            _queryable.Join(Counts, x => x.Cells.Count, x => x, (row, count) => count)
        );
        AssertSameOperator(
            _rows.Join(
                Counts,
                x => x.Cells.Count,
                x => x,
                (row, count) => count,
                EqualityComparer<int>.Default
            ),
            _queryable.Join(
                Counts,
                x => x.Cells.Count,
                x => x,
                (row, count) => count,
                EqualityComparer<int>.Default
            )
        );
        AssertSameOperator(
            _rows.Join(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other
            ),
            _queryable.Join(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other
            )
        );
        AssertSameOperator(
            _rows.Join(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other,
                EqualityComparer<int>.Default
            ),
            _queryable.Join(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other,
                EqualityComparer<int>.Default
            )
        );
    }

#if NET11_0_OR_GREATER
    [Fact]
    public void JoinWithoutResultIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.Join(Counts, x => x.Cells.Count, x => x),
            _queryable.Join(Counts, x => x.Cells.Count, x => x)
        );
        AssertSameOperator(
            _rows.Join(Counts, x => x.Cells.Count, x => x, EqualityComparer<int>.Default),
            _queryable.Join(
                Counts,
                x => x.Cells.Count,
                x => x,
                EqualityComparer<int>.Default
            )
        );
        AssertSameOperator(
            _rows.Join(_others, x => x.Cells.Count, x => x.Cells.Count),
            _queryable.Join(_others, x => x.Cells.Count, x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.Join(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                EqualityComparer<int>.Default
            ),
            _queryable.Join(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                EqualityComparer<int>.Default
            )
        );
    }
#endif

    [Fact]
    public void LeftJoinIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.LeftJoin(Counts, x => x.Cells.Count, x => x, (row, count) => count),
            _queryable.LeftJoin(Counts, x => x.Cells.Count, x => x, (row, count) => count)
        );
        AssertSameOperator(
            _rows.LeftJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                (row, count) => count,
                EqualityComparer<int>.Default
            ),
            _queryable.LeftJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                (row, count) => count,
                EqualityComparer<int>.Default
            )
        );
        AssertSameOperator(
            _rows.LeftJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other
            ),
            _queryable.LeftJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other
            )
        );
        AssertSameOperator(
            _rows.LeftJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other,
                EqualityComparer<int>.Default
            ),
            _queryable.LeftJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other,
                EqualityComparer<int>.Default
            )
        );
    }

#if NET11_0_OR_GREATER
    [Fact]
    public void LeftJoinWithoutResultIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.LeftJoin(Counts, x => x.Cells.Count, x => x),
            _queryable.LeftJoin(Counts, x => x.Cells.Count, x => x)
        );
        AssertSameOperator(
            _rows.LeftJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                EqualityComparer<int>.Default
            ),
            _queryable.LeftJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                EqualityComparer<int>.Default
            )
        );
        AssertSameOperator(
            _rows.LeftJoin(_others, x => x.Cells.Count, x => x.Cells.Count),
            _queryable.LeftJoin(_others, x => x.Cells.Count, x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.LeftJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                EqualityComparer<int>.Default
            ),
            _queryable.LeftJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                EqualityComparer<int>.Default
            )
        );
    }
#endif

    [Fact]
    public void RightJoinIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.RightJoin(Counts, x => x.Cells.Count, x => x, (row, count) => count),
            _queryable.RightJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                (row, count) => count
            )
        );
        AssertSameOperator(
            _rows.RightJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                (row, count) => count,
                EqualityComparer<int>.Default
            ),
            _queryable.RightJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                (row, count) => count,
                EqualityComparer<int>.Default
            )
        );
        AssertSameOperator(
            _rows.RightJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other
            ),
            _queryable.RightJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other
            )
        );
        AssertSameOperator(
            _rows.RightJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other,
                EqualityComparer<int>.Default
            ),
            _queryable.RightJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other,
                EqualityComparer<int>.Default
            )
        );
    }

#if NET11_0_OR_GREATER
    [Fact]
    public void RightJoinWithoutResultIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.RightJoin(Counts, x => x.Cells.Count, x => x),
            _queryable.RightJoin(Counts, x => x.Cells.Count, x => x)
        );
        AssertSameOperator(
            _rows.RightJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                EqualityComparer<int>.Default
            ),
            _queryable.RightJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                EqualityComparer<int>.Default
            )
        );
        AssertSameOperator(
            _rows.RightJoin(_others, x => x.Cells.Count, x => x.Cells.Count),
            _queryable.RightJoin(_others, x => x.Cells.Count, x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.RightJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                EqualityComparer<int>.Default
            ),
            _queryable.RightJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                EqualityComparer<int>.Default
            )
        );
    }
#endif

#if NET11_0_OR_GREATER
    [Fact]
    public void FullJoinIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.FullJoin(Counts, x => x.Cells.Count, x => x, (row, count) => count),
            _queryable.FullJoin(Counts, x => x.Cells.Count, x => x, (row, count) => count)
        );
        AssertSameOperator(
            _rows.FullJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                (row, count) => count,
                EqualityComparer<int>.Default
            ),
            _queryable.FullJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                (row, count) => count,
                EqualityComparer<int>.Default
            )
        );
        AssertSameOperator(
            _rows.FullJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other
            ),
            _queryable.FullJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other
            )
        );
        AssertSameOperator(
            _rows.FullJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other,
                EqualityComparer<int>.Default
            ),
            _queryable.FullJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                (row, other) => other,
                EqualityComparer<int>.Default
            )
        );
    }
#endif

#if NET11_0_OR_GREATER
    [Fact]
    public void FullJoinWithoutResultIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.FullJoin(Counts, x => x.Cells.Count, x => x),
            _queryable.FullJoin(Counts, x => x.Cells.Count, x => x)
        );
        AssertSameOperator(
            _rows.FullJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                EqualityComparer<int>.Default
            ),
            _queryable.FullJoin(
                Counts,
                x => x.Cells.Count,
                x => x,
                EqualityComparer<int>.Default
            )
        );
        AssertSameOperator(
            _rows.FullJoin(_others, x => x.Cells.Count, x => x.Cells.Count),
            _queryable.FullJoin(_others, x => x.Cells.Count, x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.FullJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                EqualityComparer<int>.Default
            ),
            _queryable.FullJoin(
                _others,
                x => x.Cells.Count,
                x => x.Cells.Count,
                EqualityComparer<int>.Default
            )
        );
    }
#endif

    [Fact]
    public void OfTypeIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.OfType<FakeRow>(), _queryable.OfType<FakeRow>());
    }

    [Fact]
    public void OrderIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Order(), _queryable.Order());
        AssertSameOperator(
            _rows.Order(Comparer<IRow>.Default),
            _queryable.Order(Comparer<IRow>.Default)
        );
    }

    [Fact]
    public void OrderByIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.OrderBy(x => x.Cells.Count),
            _queryable.OrderBy(x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.OrderBy(x => x.Cells.Count, Comparer<int>.Default),
            _queryable.OrderBy(x => x.Cells.Count, Comparer<int>.Default)
        );
    }

    [Fact]
    public void OrderByDescendingIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.OrderByDescending(x => x.Cells.Count),
            _queryable.OrderByDescending(x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.OrderByDescending(x => x.Cells.Count, Comparer<int>.Default),
            _queryable.OrderByDescending(x => x.Cells.Count, Comparer<int>.Default)
        );
    }

    [Fact]
    public void OrderDescendingIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.OrderDescending(), _queryable.OrderDescending());
        AssertSameOperator(
            _rows.OrderDescending(Comparer<IRow>.Default),
            _queryable.OrderDescending(Comparer<IRow>.Default)
        );
    }

    [Fact]
    public void PrependIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Prepend(Row), _queryable.Prepend(Row));
    }

    [Fact]
    public void ReverseIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Reverse(), _queryable.Reverse());
    }

    [Fact]
    public void SelectIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.Select(x => x.Cells.Count),
            _queryable.Select(x => x.Cells.Count)
        );
        AssertSameOperator(
            _rows.Select((x, index) => x.Cells.Count + index),
            _queryable.Select((x, index) => x.Cells.Count + index)
        );
    }

    [Fact]
    public void SelectManyIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.SelectMany(x => x.Cells.Values),
            _queryable.SelectMany(x => x.Cells.Values)
        );
        AssertSameOperator(
            _rows.SelectMany((x, index) => x.Cells.Values),
            _queryable.SelectMany((x, index) => x.Cells.Values)
        );
    }

    [Fact]
    public void SelectManyWithResultIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.SelectMany(x => x.Cells.Values, (row, cell) => cell),
            _queryable.SelectMany(x => x.Cells.Values, (row, cell) => cell)
        );
        AssertSameOperator(
            _rows.SelectMany((x, index) => x.Cells.Values, (row, cell) => cell),
            _queryable.SelectMany((x, index) => x.Cells.Values, (row, cell) => cell)
        );
    }

    [Fact]
    public void ShuffleIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Shuffle(), _queryable.Shuffle());
    }

    [Fact]
    public void SkipIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Skip(1), _queryable.Skip(1));
    }

    [Fact]
    public void SkipLastIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.SkipLast(1), _queryable.SkipLast(1));
    }

    [Fact]
    public void SkipWhileIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.SkipWhile(x => x.Cells.Count < 1),
            _queryable.SkipWhile(x => x.Cells.Count < 1)
        );
        AssertSameOperator(
            _rows.SkipWhile((x, index) => index < 1),
            _queryable.SkipWhile((x, index) => index < 1)
        );
    }

    [Fact]
    public void TakeIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Take(2), _queryable.Take(2));
        AssertSameOperator(_rows.Take(1..2), _queryable.Take(1..2));
    }

    [Fact]
    public void TakeLastIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.TakeLast(1), _queryable.TakeLast(1));
    }

    [Fact]
    public void TakeWhileIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.TakeWhile(x => x.Cells.Count < 1),
            _queryable.TakeWhile(x => x.Cells.Count < 1)
        );
        AssertSameOperator(
            _rows.TakeWhile((x, index) => index < 1),
            _queryable.TakeWhile((x, index) => index < 1)
        );
    }

    [Fact]
    public void WhereIsTheOperatorOfQueryable()
    {
        AssertSameOperator(
            _rows.Where(x => x.Cells.Count > 0),
            _queryable.Where(x => x.Cells.Count > 0)
        );
        AssertSameOperator(
            _rows.Where((x, index) => index > 0),
            _queryable.Where((x, index) => index > 0)
        );
    }

    [Fact]
    public void ZipIsTheOperatorOfQueryable()
    {
        AssertSameOperator(_rows.Zip(Counts), _queryable.Zip(Counts));
        AssertSameOperator(_rows.Zip(_others), _queryable.Zip(_others));
        AssertSameOperator(_rows.Zip(Counts, Others), _queryable.Zip(Counts, Others));
        AssertSameOperator(_rows.Zip(_others, _others), _queryable.Zip(_others, _others));
        AssertSameOperator(
            _rows.Zip(Counts, (row, count) => count),
            _queryable.Zip(Counts, (row, count) => count)
        );
        AssertSameOperator(
            _rows.Zip(_others, (row, other) => other),
            _queryable.Zip(_others, (row, other) => other)
        );
    }

    /// <summary>
    /// Asserts that a query over the data set is the call of the operator of
    /// <see cref="Queryable"/> that the same call over the data set typed as an
    /// <see cref="IQueryable{T}"/> is, with the tree of the data set as its source.
    /// </summary>
    private void AssertSameOperator(IQueryable actual, IQueryable expected)
    {
        MethodCallExpression call = Assert.IsType<MethodCallExpression>(
            actual.Expression,
            exactMatch: false
        );
        Assert.Equal(typeof(Queryable), call.Method.DeclaringType);
        Assert.Equal(((MethodCallExpression)expected.Expression).Method, call.Method);
        Assert.Same(_rows.Expression, call.Arguments[0]);
    }
}
