using Soenneker.Gen.Adapt.Tests.Dtos.Abstract;

namespace Soenneker.Gen.Adapt.Tests.Dtos;

public class ArraySource
{
    public string[] Names { get; set; } = default!;
    public int[] Numbers { get; set; } = default!;
    public IPersonInterface[] People { get; set; } = default!;
}

