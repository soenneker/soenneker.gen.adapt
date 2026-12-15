using System.Collections.Generic;

namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Collections;

public class SetCollectionsSource
{
    public HashSet<int> IntHashSet { get; set; } = default!;
    public HashSet<string> StringHashSet { get; set; } = default!;
    public SortedSet<int> IntSortedSet { get; set; } = default!;
}

