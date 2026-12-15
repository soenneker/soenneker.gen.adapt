using System.Collections.Generic;

namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Complex;

public class ComplexWithCollectionsSource
{
    public string Name { get; set; } = default!;
    public List<string> Tags { get; set; } = default!;
    public Dictionary<string, int> Counts { get; set; } = default!;
    public List<ChildItemSource> Children { get; set; } = default!;
}

