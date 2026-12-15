using System.Collections.Generic;

namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Collections;

public class ListCollectionsSource
{
    public List<int> IntList { get; set; } = default!;
    public List<string> StringList { get; set; } = default!;
    public List<double> DoubleList { get; set; } = default!;
    public List<List<int>> NestedIntList { get; set; } = default!;
}

