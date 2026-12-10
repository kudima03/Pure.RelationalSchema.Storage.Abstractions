using Pure.Primitives.Abstractions.String;

namespace Pure.RelationalSchema.Storage.Abstractions.Tests.Fakes;

internal sealed class FakeCell : ICell
{
    public IString Value => throw new NotSupportedException();
}
