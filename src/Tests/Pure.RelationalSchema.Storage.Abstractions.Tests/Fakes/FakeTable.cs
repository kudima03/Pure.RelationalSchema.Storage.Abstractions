using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Table;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Storage.Abstractions.Tests.Fakes;

public sealed record FakeTable : ITable
{
    public IString Name => new String("users");

    public IEnumerable<IColumn> Columns => [new FakeColumn()];

    public IEnumerable<IIndex> Indexes => [];
}
