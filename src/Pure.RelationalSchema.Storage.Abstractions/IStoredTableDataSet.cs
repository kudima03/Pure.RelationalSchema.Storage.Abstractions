using Pure.RelationalSchema.Abstractions.Table;

namespace Pure.RelationalSchema.Storage.Abstractions;

/// <summary>
/// The rows of one stored table, readable as a query and as an async stream.
/// </summary>
/// <remarks>
/// <para>
/// On .NET 10 and later <see cref="Queryable"/> and
/// <c>System.Linq.AsyncEnumerable</c> define the same operators, so calling
/// <c>Where</c>, <c>Select</c> or query syntax directly on an
/// <see cref="IStoredTableDataSet"/> fails with CS0121 (the call is ambiguous).
/// The same happens on earlier targets when the <c>System.Linq.AsyncEnumerable</c>
/// package is referenced. Choose the interface first, then apply the operators.
/// </para>
/// <para>For a query that the data set's provider translates:</para>
/// <code>
/// IQueryable&lt;IRow&gt; query = rows;
/// IQueryable&lt;IRow&gt; filtered = query.Where(row =&gt; row.Cells.Count &gt; 0);
///
/// ((IQueryable&lt;IRow&gt;)rows).Where(row =&gt; row.Cells.Count &gt; 0);
/// rows.AsQueryable().Where(row =&gt; row.Cells.Count &gt; 0);
/// </code>
/// <para>
/// For async streaming (async LINQ operators need .NET 10 or later, or the
/// <c>System.Linq.AsyncEnumerable</c> package):
/// </para>
/// <code>
/// ((IAsyncEnumerable&lt;IRow&gt;)rows).Where(row =&gt; row.Cells.Count &gt; 0);
///
/// await foreach (IRow row in rows)
/// {
/// }
/// </code>
/// </remarks>
public interface IStoredTableDataSet : IQueryable<IRow>, IAsyncEnumerable<IRow>
{
    ITable TableSchema { get; }
}
