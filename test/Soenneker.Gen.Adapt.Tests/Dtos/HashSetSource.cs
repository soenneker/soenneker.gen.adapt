using System.Collections.Generic;
using Soenneker.Gen.Adapt.Tests.Dtos.Abstract;

namespace Soenneker.Gen.Adapt.Tests.Dtos;

public class HashSetSource
{
    public HashSet<string> Tags { get; set; } = default!;
    public ISet<int> Numbers { get; set; } = default!;
    public HashSet<IPersonInterface> People { get; set; } = default!;
}

