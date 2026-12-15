namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Generics;

public class ConcreteIntWrapperSource : GenericWrapperSource<int>
{
    public string AdditionalInfo { get; set; } = default!;
}

