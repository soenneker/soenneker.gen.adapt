using System.Collections.Generic;

namespace Soenneker.Gen.Adapt.Tests.Dtos;

public class HashSetDest
{
    public List<string> Tags { get; set; } = default!;
    public HashSet<int> Numbers { get; set; } = default!;
    public List<PersonClass> People { get; set; } = default!;
}

