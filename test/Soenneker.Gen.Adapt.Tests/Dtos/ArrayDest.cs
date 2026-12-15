using System.Collections.Generic;

namespace Soenneker.Gen.Adapt.Tests.Dtos;

public class ArrayDest
{
    public string[] Names { get; set; } = default!;
    public List<int> Numbers { get; set; } = default!;
    public PersonClass[] People { get; set; } = default!;
}

