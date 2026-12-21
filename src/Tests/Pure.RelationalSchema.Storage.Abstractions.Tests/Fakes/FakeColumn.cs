using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ColumnType;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Storage.Abstractions.Tests.Fakes;

public sealed record FakeColumn : IColumn
{
    public IString Name => new String("name");

    public IColumnType Type => new FakeColumnType();
}
