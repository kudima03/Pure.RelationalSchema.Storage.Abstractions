using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ColumnType;

namespace Pure.RelationalSchema.Storage.Abstractions.Tests.Fakes;

internal sealed class FakeColumn : IColumn
{
    public IString Name => throw new NotSupportedException();

    public IColumnType Type => throw new NotSupportedException();
}
