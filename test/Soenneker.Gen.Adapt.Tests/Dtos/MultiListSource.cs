using System.Collections.Generic;

namespace Soenneker.Gen.Adapt.Tests.Dtos;

public class MultiListSource
{
    public List<int> Numbers { get; set; } = default!;
    public List<string> Tags { get; set; } = default!;
    public List<BasicSource> Items { get; set; } = default!;
}

