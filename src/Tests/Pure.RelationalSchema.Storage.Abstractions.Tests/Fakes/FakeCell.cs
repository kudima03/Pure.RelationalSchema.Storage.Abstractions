using Pure.Primitives.Abstractions.String;

namespace Pure.RelationalSchema.Storage.Abstractions.Tests.Fakes;

public sealed record FakeCell : ICell
{
    public FakeCell(IString value)
    {
        Value = value;
    }

    public IString Value { get; }
}
