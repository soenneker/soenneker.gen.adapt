using System.Collections.Generic;

namespace Soenneker.Gen.Adapt.Tests.Dtos;

public class ComplexListDest
{
    public List<NestedDest> NestedItems { get; set; } = default!;
}

