namespace Soenneker.Gen.Adapt.Tests.Dtos;

public class DeepNestedSource
{
    public string RootName { get; set; } = default!;
    public NestedSource Level1 { get; set; } = default!;
}

