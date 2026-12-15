namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Generics;

public class ConcreteKeyValueSource : MultiGenericSource<string, int>
{
    public string Description { get; set; } = default!;
}

