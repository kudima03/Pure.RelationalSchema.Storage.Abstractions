using Pure.RelationalSchema.Abstractions.Column;

namespace Pure.RelationalSchema.Storage.Abstractions.Tests.Fakes;

internal sealed class FakeRow(int cells) : IRow
{
    public IReadOnlyDictionary<IColumn, ICell> Cells { get; } =
        Enumerable
            .Range(0, cells)
            .ToDictionary(IColumn (_) => new FakeColumn(), ICell (_) => new FakeCell());
}
