#if NET10_0_OR_GREATER
using System.Linq.Expressions;

namespace Pure.RelationalSchema.Storage.Abstractions;

/// <summary>
/// The query operators of <see cref="Queryable"/> that the compiler cannot choose for
/// an <see cref="IStoredTableDataSet"/> on its own.
/// <para>
/// A data set is both an <see cref="IQueryable{T}"/> and an
/// <see cref="IAsyncEnumerable{T}"/>. Since .NET 10 <see cref="AsyncEnumerable"/>
/// declares operators of the same names as <see cref="Queryable"/>, so a call such as
/// <c>dataSet.Where(...)</c> is ambiguous between the two. Each method here takes the
/// data set itself, which overload resolution prefers over either interface, and
/// returns what the operator of <see cref="Queryable"/> returns for the same
/// arguments: the query over the provider of the data set.
/// </para>
/// <para>
/// There is a method for every call that is ambiguous, and for no other: an operator
/// of <see cref="Queryable"/> for which <see cref="AsyncEnumerable"/> declares one of
/// the same name and number of parameters, a delegate for each expression and an
/// asynchronous sequence for each sequence. Where the operator takes a second
/// sequence, only another data set makes the call ambiguous, so the method takes a
/// data set there. Every other call (<c>Count</c>, <c>First</c>, <c>OrderBy</c>
/// without a comparer, <c>Join</c> without a comparer, <c>Concat</c> with a list, ...)
/// binds to <see cref="Queryable"/> directly, as it does without this type.
/// </para>
/// <para>
/// A call written inside the lambda of another query is bound the same way, so the
/// expression tree of that query holds the method of this type, not the operator of
/// <see cref="Queryable"/>. A provider that translates expression trees reads it as
/// that operator, which has the same name and arguments.
/// </para>
/// </summary>
public static class StoredTableDataSetQueryable
{
    public static IQueryable<KeyValuePair<TKey, TAccumulate>> AggregateBy<
        TKey,
        TAccumulate
    >(
        this IStoredTableDataSet source,
        Expression<Func<IRow, TKey>> keySelector,
        TAccumulate seed,
        Expression<Func<TAccumulate, IRow, TAccumulate>> func,
        IEqualityComparer<TKey>? keyComparer = null
    )
        where TKey : notnull
    {
        return Queryable.AggregateBy(source, keySelector, seed, func, keyComparer);
    }

    public static IQueryable<KeyValuePair<TKey, TAccumulate>> AggregateBy<
        TKey,
        TAccumulate
    >(
        this IStoredTableDataSet source,
        Expression<Func<IRow, TKey>> keySelector,
        Expression<Func<TKey, TAccumulate>> seedSelector,
        Expression<Func<TAccumulate, IRow, TAccumulate>> func,
        IEqualityComparer<TKey>? keyComparer = null
    )
        where TKey : notnull
    {
        return Queryable.AggregateBy(
            source,
            keySelector,
            seedSelector,
            func,
            keyComparer
        );
    }

    public static IQueryable<IRow> Append(this IStoredTableDataSet source, IRow element)
    {
        return Queryable.Append(source, element);
    }

    public static IQueryable<TResult> Cast<TResult>(this IStoredTableDataSet source)
    {
        return Queryable.Cast<TResult>(source);
    }

    public static IQueryable<IRow[]> Chunk(this IStoredTableDataSet source, int size)
    {
        return Queryable.Chunk(source, size);
    }

    public static IQueryable<IRow> Concat(
        this IStoredTableDataSet source1,
        IStoredTableDataSet source2
    )
    {
        return Queryable.Concat(source1, source2);
    }

    public static IQueryable<KeyValuePair<TKey, int>> CountBy<TKey>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, TKey>> keySelector,
        IEqualityComparer<TKey>? comparer = null
    )
        where TKey : notnull
    {
        return Queryable.CountBy(source, keySelector, comparer);
    }

    public static IQueryable<IRow?> DefaultIfEmpty(this IStoredTableDataSet source)
    {
        return Queryable.DefaultIfEmpty(source);
    }

    public static IQueryable<IRow> DefaultIfEmpty(
        this IStoredTableDataSet source,
        IRow defaultValue
    )
    {
        return Queryable.DefaultIfEmpty(source, defaultValue);
    }

    public static IQueryable<IRow> Distinct(
        this IStoredTableDataSet source,
        IEqualityComparer<IRow>? comparer
    )
    {
        return Queryable.Distinct(source, comparer);
    }

    public static IQueryable<IRow> DistinctBy<TKey>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, TKey>> keySelector,
        IEqualityComparer<TKey>? comparer
    )
    {
        return Queryable.DistinctBy(source, keySelector, comparer);
    }

    public static IQueryable<IRow> Except(
        this IStoredTableDataSet source1,
        IStoredTableDataSet source2,
        IEqualityComparer<IRow>? comparer
    )
    {
        return Queryable.Except(source1, source2, comparer);
    }

    public static IQueryable<IRow> ExceptBy(
        this IStoredTableDataSet source1,
        IStoredTableDataSet source2,
        Expression<Func<IRow, IRow>> keySelector,
        IEqualityComparer<IRow>? comparer
    )
    {
        return Queryable.ExceptBy(source1, source2, keySelector, comparer);
    }

#if NET11_0_OR_GREATER
    public static IQueryable<(IRow? Outer, IRow? Inner)> FullJoin<TKey>(
        this IStoredTableDataSet outer,
        IStoredTableDataSet inner,
        Expression<Func<IRow, TKey>> outerKeySelector,
        Expression<Func<IRow, TKey>> innerKeySelector,
        IEqualityComparer<TKey>? comparer = null
    )
    {
        return Queryable.FullJoin(
            outer,
            inner,
            outerKeySelector,
            innerKeySelector,
            comparer
        );
    }

    public static IQueryable<TResult> FullJoin<TKey, TResult>(
        this IStoredTableDataSet outer,
        IStoredTableDataSet inner,
        Expression<Func<IRow, TKey>> outerKeySelector,
        Expression<Func<IRow, TKey>> innerKeySelector,
        Expression<Func<IRow?, IRow?, TResult>> resultSelector,
        IEqualityComparer<TKey>? comparer = null
    )
    {
        return Queryable.FullJoin(
            outer,
            inner,
            outerKeySelector,
            innerKeySelector,
            resultSelector,
            comparer
        );
    }
#endif

    public static IQueryable<IGrouping<TKey, IRow>> GroupBy<TKey>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, TKey>> keySelector,
        IEqualityComparer<TKey>? comparer
    )
    {
        return Queryable.GroupBy(source, keySelector, comparer);
    }

    public static IQueryable<IGrouping<TKey, TElement>> GroupBy<TKey, TElement>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, TKey>> keySelector,
        Expression<Func<IRow, TElement>> elementSelector,
        IEqualityComparer<TKey>? comparer
    )
    {
        return Queryable.GroupBy(source, keySelector, elementSelector, comparer);
    }

    public static IQueryable<TResult> GroupBy<TKey, TResult>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, TKey>> keySelector,
        Expression<Func<TKey, IEnumerable<IRow>, TResult>> resultSelector,
        IEqualityComparer<TKey>? comparer
    )
    {
        return Queryable.GroupBy(source, keySelector, resultSelector, comparer);
    }

    public static IQueryable<TResult> GroupBy<TKey, TElement, TResult>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, TKey>> keySelector,
        Expression<Func<IRow, TElement>> elementSelector,
        Expression<Func<TKey, IEnumerable<TElement>, TResult>> resultSelector,
        IEqualityComparer<TKey>? comparer
    )
    {
        return Queryable.GroupBy(
            source,
            keySelector,
            elementSelector,
            resultSelector,
            comparer
        );
    }

#if NET11_0_OR_GREATER
    public static IQueryable<IGrouping<IRow, IRow>> GroupJoin<TKey>(
        this IStoredTableDataSet outer,
        IStoredTableDataSet inner,
        Expression<Func<IRow, TKey>> outerKeySelector,
        Expression<Func<IRow, TKey>> innerKeySelector,
        IEqualityComparer<TKey>? comparer = null
    )
    {
        return Queryable.GroupJoin(
            outer,
            inner,
            outerKeySelector,
            innerKeySelector,
            comparer
        );
    }
#endif

    public static IQueryable<TResult> GroupJoin<TKey, TResult>(
        this IStoredTableDataSet outer,
        IStoredTableDataSet inner,
        Expression<Func<IRow, TKey>> outerKeySelector,
        Expression<Func<IRow, TKey>> innerKeySelector,
        Expression<Func<IRow, IEnumerable<IRow>, TResult>> resultSelector,
        IEqualityComparer<TKey>? comparer
    )
    {
        return Queryable.GroupJoin(
            outer,
            inner,
            outerKeySelector,
            innerKeySelector,
            resultSelector,
            comparer
        );
    }

    public static IQueryable<(int Index, IRow Item)> Index(
        this IStoredTableDataSet source
    )
    {
        return Queryable.Index(source);
    }

    public static IQueryable<IRow> Intersect(
        this IStoredTableDataSet source1,
        IStoredTableDataSet source2,
        IEqualityComparer<IRow>? comparer
    )
    {
        return Queryable.Intersect(source1, source2, comparer);
    }

    public static IQueryable<IRow> IntersectBy(
        this IStoredTableDataSet source1,
        IStoredTableDataSet source2,
        Expression<Func<IRow, IRow>> keySelector,
        IEqualityComparer<IRow>? comparer
    )
    {
        return Queryable.IntersectBy(source1, source2, keySelector, comparer);
    }

    public static IQueryable<TResult> Join<TKey, TResult>(
        this IStoredTableDataSet outer,
        IStoredTableDataSet inner,
        Expression<Func<IRow, TKey>> outerKeySelector,
        Expression<Func<IRow, TKey>> innerKeySelector,
        Expression<Func<IRow, IRow, TResult>> resultSelector,
        IEqualityComparer<TKey>? comparer
    )
    {
        return Queryable.Join(
            outer,
            inner,
            outerKeySelector,
            innerKeySelector,
            resultSelector,
            comparer
        );
    }

#if NET11_0_OR_GREATER
    public static IQueryable<(IRow Outer, IRow Inner)> Join<TKey>(
        this IStoredTableDataSet outer,
        IStoredTableDataSet inner,
        Expression<Func<IRow, TKey>> outerKeySelector,
        Expression<Func<IRow, TKey>> innerKeySelector,
        IEqualityComparer<TKey>? comparer = null
    )
    {
        return Queryable.Join(outer, inner, outerKeySelector, innerKeySelector, comparer);
    }
#endif

    public static IQueryable<TResult> LeftJoin<TKey, TResult>(
        this IStoredTableDataSet outer,
        IStoredTableDataSet inner,
        Expression<Func<IRow, TKey>> outerKeySelector,
        Expression<Func<IRow, TKey>> innerKeySelector,
        Expression<Func<IRow, IRow?, TResult>> resultSelector,
        IEqualityComparer<TKey>? comparer
    )
    {
        return Queryable.LeftJoin(
            outer,
            inner,
            outerKeySelector,
            innerKeySelector,
            resultSelector,
            comparer
        );
    }

#if NET11_0_OR_GREATER
    public static IQueryable<(IRow Outer, IRow? Inner)> LeftJoin<TKey>(
        this IStoredTableDataSet outer,
        IStoredTableDataSet inner,
        Expression<Func<IRow, TKey>> outerKeySelector,
        Expression<Func<IRow, TKey>> innerKeySelector,
        IEqualityComparer<TKey>? comparer = null
    )
    {
        return Queryable.LeftJoin(
            outer,
            inner,
            outerKeySelector,
            innerKeySelector,
            comparer
        );
    }
#endif

    public static IQueryable<TResult> OfType<TResult>(this IStoredTableDataSet source)
    {
        return Queryable.OfType<TResult>(source);
    }

    public static IOrderedQueryable<IRow> Order(
        this IStoredTableDataSet source,
        IComparer<IRow> comparer
    )
    {
        return Queryable.Order(source, comparer);
    }

    public static IOrderedQueryable<IRow> OrderBy<TKey>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, TKey>> keySelector,
        IComparer<TKey>? comparer
    )
    {
        return Queryable.OrderBy(source, keySelector, comparer);
    }

    public static IOrderedQueryable<IRow> OrderByDescending<TKey>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, TKey>> keySelector,
        IComparer<TKey>? comparer
    )
    {
        return Queryable.OrderByDescending(source, keySelector, comparer);
    }

    public static IOrderedQueryable<IRow> OrderDescending(
        this IStoredTableDataSet source,
        IComparer<IRow> comparer
    )
    {
        return Queryable.OrderDescending(source, comparer);
    }

    public static IQueryable<IRow> Prepend(this IStoredTableDataSet source, IRow element)
    {
        return Queryable.Prepend(source, element);
    }

    public static IQueryable<IRow> Reverse(this IStoredTableDataSet source)
    {
        return Queryable.Reverse(source);
    }

    public static IQueryable<TResult> RightJoin<TKey, TResult>(
        this IStoredTableDataSet outer,
        IStoredTableDataSet inner,
        Expression<Func<IRow, TKey>> outerKeySelector,
        Expression<Func<IRow, TKey>> innerKeySelector,
        Expression<Func<IRow?, IRow, TResult>> resultSelector,
        IEqualityComparer<TKey>? comparer
    )
    {
        return Queryable.RightJoin(
            outer,
            inner,
            outerKeySelector,
            innerKeySelector,
            resultSelector,
            comparer
        );
    }

#if NET11_0_OR_GREATER
    public static IQueryable<(IRow? Outer, IRow Inner)> RightJoin<TKey>(
        this IStoredTableDataSet outer,
        IStoredTableDataSet inner,
        Expression<Func<IRow, TKey>> outerKeySelector,
        Expression<Func<IRow, TKey>> innerKeySelector,
        IEqualityComparer<TKey>? comparer = null
    )
    {
        return Queryable.RightJoin(
            outer,
            inner,
            outerKeySelector,
            innerKeySelector,
            comparer
        );
    }
#endif

    public static IQueryable<TResult> Select<TResult>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, int, TResult>> selector
    )
    {
        return Queryable.Select(source, selector);
    }

    public static IQueryable<TResult> Select<TResult>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, TResult>> selector
    )
    {
        return Queryable.Select(source, selector);
    }

    public static IQueryable<TResult> SelectMany<TResult>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, IEnumerable<TResult>>> selector
    )
    {
        return Queryable.SelectMany(source, selector);
    }

    public static IQueryable<TResult> SelectMany<TResult>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, int, IEnumerable<TResult>>> selector
    )
    {
        return Queryable.SelectMany(source, selector);
    }

    public static IQueryable<TResult> SelectMany<TCollection, TResult>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, IEnumerable<TCollection>>> collectionSelector,
        Expression<Func<IRow, TCollection, TResult>> resultSelector
    )
    {
        return Queryable.SelectMany(source, collectionSelector, resultSelector);
    }

    public static IQueryable<TResult> SelectMany<TCollection, TResult>(
        this IStoredTableDataSet source,
        Expression<Func<IRow, int, IEnumerable<TCollection>>> collectionSelector,
        Expression<Func<IRow, TCollection, TResult>> resultSelector
    )
    {
        return Queryable.SelectMany(source, collectionSelector, resultSelector);
    }

    public static IQueryable<IRow> Shuffle(this IStoredTableDataSet source)
    {
        return Queryable.Shuffle(source);
    }

    public static IQueryable<IRow> Skip(this IStoredTableDataSet source, int count)
    {
        return Queryable.Skip(source, count);
    }

    public static IQueryable<IRow> SkipLast(this IStoredTableDataSet source, int count)
    {
        return Queryable.SkipLast(source, count);
    }

    public static IQueryable<IRow> SkipWhile(
        this IStoredTableDataSet source,
        Expression<Func<IRow, bool>> predicate
    )
    {
        return Queryable.SkipWhile(source, predicate);
    }

    public static IQueryable<IRow> SkipWhile(
        this IStoredTableDataSet source,
        Expression<Func<IRow, int, bool>> predicate
    )
    {
        return Queryable.SkipWhile(source, predicate);
    }

    public static IQueryable<IRow> Take(this IStoredTableDataSet source, int count)
    {
        return Queryable.Take(source, count);
    }

    public static IQueryable<IRow> Take(this IStoredTableDataSet source, Range range)
    {
        return Queryable.Take(source, range);
    }

    public static IQueryable<IRow> TakeLast(this IStoredTableDataSet source, int count)
    {
        return Queryable.TakeLast(source, count);
    }

    public static IQueryable<IRow> TakeWhile(
        this IStoredTableDataSet source,
        Expression<Func<IRow, bool>> predicate
    )
    {
        return Queryable.TakeWhile(source, predicate);
    }

    public static IQueryable<IRow> TakeWhile(
        this IStoredTableDataSet source,
        Expression<Func<IRow, int, bool>> predicate
    )
    {
        return Queryable.TakeWhile(source, predicate);
    }

    public static IQueryable<IRow> Union(
        this IStoredTableDataSet source1,
        IStoredTableDataSet source2,
        IEqualityComparer<IRow>? comparer
    )
    {
        return Queryable.Union(source1, source2, comparer);
    }

    public static IQueryable<IRow> UnionBy<TKey>(
        this IStoredTableDataSet source1,
        IStoredTableDataSet source2,
        Expression<Func<IRow, TKey>> keySelector,
        IEqualityComparer<TKey>? comparer
    )
    {
        return Queryable.UnionBy(source1, source2, keySelector, comparer);
    }

    public static IQueryable<IRow> Where(
        this IStoredTableDataSet source,
        Expression<Func<IRow, bool>> predicate
    )
    {
        return Queryable.Where(source, predicate);
    }

    public static IQueryable<IRow> Where(
        this IStoredTableDataSet source,
        Expression<Func<IRow, int, bool>> predicate
    )
    {
        return Queryable.Where(source, predicate);
    }

    public static IQueryable<(IRow First, IRow Second)> Zip(
        this IStoredTableDataSet source1,
        IStoredTableDataSet source2
    )
    {
        return Queryable.Zip(source1, source2);
    }

    public static IQueryable<(IRow First, IRow Second, IRow Third)> Zip(
        this IStoredTableDataSet source1,
        IStoredTableDataSet source2,
        IStoredTableDataSet source3
    )
    {
        return Queryable.Zip(source1, source2, source3);
    }

    public static IQueryable<TResult> Zip<TResult>(
        this IStoredTableDataSet source1,
        IStoredTableDataSet source2,
        Expression<Func<IRow, IRow, TResult>> resultSelector
    )
    {
        return Queryable.Zip(source1, source2, resultSelector);
    }
}
#endif
