using System.Collections.Generic;

namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Complex;

public class ComplexWithCollectionsDest
{
    public string Name { get; set; } = default!;
    public List<string> Tags { get; set; } = default!;
    public Dictionary<string, int> Counts { get; set; } = default!;
    public List<ChildItemDest> Children { get; set; } = default!;
}

