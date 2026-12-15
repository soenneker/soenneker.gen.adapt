namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Generics;

public class GenericWrapperSource<T>
{
    public T Value { get; set; } = default!;
    public string Name { get; set; } = default!;
}

