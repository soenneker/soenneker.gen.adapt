namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Generics;

public class MultiGenericDest<TKey, TValue>
{
    public TKey Key { get; set; } = default!;
    public TValue Value { get; set; } = default!;
}

