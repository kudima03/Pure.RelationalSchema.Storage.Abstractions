using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.ColumnType;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Storage.Abstractions.Tests.Fakes;

public sealed record FakeColumnType : IColumnType
{
    public IString Name => new String("text");
}
