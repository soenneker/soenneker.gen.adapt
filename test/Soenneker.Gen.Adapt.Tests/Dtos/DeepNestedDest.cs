namespace Soenneker.Gen.Adapt.Tests.Dtos;

public class DeepNestedDest
{
    public string RootName { get; set; } = default!;
    public NestedDest Level1 { get; set; } = default!;
}

