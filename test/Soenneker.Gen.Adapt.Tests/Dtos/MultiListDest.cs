using System.Collections.Generic;

namespace Soenneker.Gen.Adapt.Tests.Dtos;

public class MultiListDest
{
    public List<int> Numbers { get; set; } = default!;
    public List<string> Tags { get; set; } = default!;
    public List<BasicDest> Items { get; set; } = default!;
}

