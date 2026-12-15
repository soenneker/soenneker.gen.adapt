namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Generics;

public class ConcreteIntWrapperDest : GenericWrapperDest<int>
{
    public string AdditionalInfo { get; set; } = default!;
}

