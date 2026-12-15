namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Generics;

public class ConcreteKeyValueDest : MultiGenericDest<string, int>
{
    public string Description { get; set; } = default!;
}

