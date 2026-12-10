using System.Linq.Expressions;
using System.Reflection;

namespace Pure.RelationalSchema.Storage.Abstractions.Tests;

public sealed record StoredTableDataSetQueryableSurfaceTests
{
    private const BindingFlags Declared =
        BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;

    /// <summary>
    /// A call on a data set is ambiguous where <see cref="AsyncEnumerable"/> declares
    /// an operator of the same name and number of parameters as the one of
    /// <see cref="Queryable"/>, taking a delegate for each expression and an
    /// asynchronous sequence for each sequence. A release of .NET that adds such an
    /// operator fails this test until the data set declares it. The operators are
    /// read from the runtime, so the test runs only on the runtime of the framework
    /// the package is built for.
    /// </summary>
    [FactOnTargetRuntime]
    public void DeclaresEveryAmbiguousOperatorOfQueryableAndNoOther()
    {
        Assert.Equal(
            typeof(Queryable)
                .GetMethods(Declared)
                .Where(IsOverQuery)
                .Where(operation =>
                    typeof(AsyncEnumerable)
                        .GetMethods(Declared)
                        .Any(counterpart => AreAmbiguous(operation, counterpart))
                )
                .Select(operation => Signature(operation, typeof(IEnumerable<>)))
                .Order(StringComparer.Ordinal),
            typeof(StoredTableDataSetQueryable)
                .GetMethods(Declared)
                .Select(operation => Signature(operation, typeof(IStoredTableDataSet)))
                .Order(StringComparer.Ordinal)
        );
    }

    private static bool IsOverQuery(MethodInfo operation)
    {
        Type source = operation.GetParameters()[0].ParameterType;
        return source == typeof(IQueryable)
            || (
                IsOf(source, typeof(IQueryable<>))
                && source.GetGenericArguments()[0].IsGenericParameter
            );
    }

    private static bool AreAmbiguous(MethodInfo operation, MethodInfo counterpart)
    {
        return operation.Name == counterpart.Name
            && IsOf(
                counterpart.GetParameters()[0].ParameterType,
                typeof(IAsyncEnumerable<>)
            )
            && Parameters(operation, typeof(IEnumerable<>))
                .SequenceEqual(Parameters(counterpart, typeof(IAsyncEnumerable<>)));
    }

    private static string Signature(MethodInfo operation, Type sequence)
    {
        return $"{operation.Name}({string.Join(", ", Parameters(operation, sequence))})";
    }

    /// <summary>
    /// The parameters after the source, each as the text of its type: a sequence as
    /// such, whatever its elements, and an expression as its delegate.
    /// </summary>
    private static IEnumerable<string> Parameters(MethodInfo operation, Type sequence)
    {
        return operation
            .GetParameters()
            .Skip(1)
            .Select(x => x.ParameterType)
            .Select(x =>
                x == sequence || IsOf(x, sequence) ? "sequence"
                : IsOf(x, typeof(Expression<>)) ? Shape(x.GetGenericArguments()[0])
                : Shape(x)
            );
    }

    /// <summary>
    /// The text of a type where a type parameter and a row are one, as a row stands
    /// for the type parameters of the operator that the data set fixes.
    /// </summary>
    private static string Shape(Type type)
    {
        return type switch
        {
            _ when type.IsGenericParameter || type == typeof(IRow) => "T",
            _ when type.IsArray => $"{Shape(type.GetElementType()!)}[]",
            _ when type.IsGenericType =>
                $"{type.Name}<{string.Join(", ", type.GetGenericArguments().Select(Shape))}>",
            _ => type.Name,
        };
    }

    private static bool IsOf(Type type, Type definition)
    {
        return type.IsGenericType && type.GetGenericTypeDefinition() == definition;
    }
}
