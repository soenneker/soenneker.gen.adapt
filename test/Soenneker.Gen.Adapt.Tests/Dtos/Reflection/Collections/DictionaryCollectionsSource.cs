using System.Collections.Generic;

namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Collections;

public class DictionaryCollectionsSource
{
    public Dictionary<string, int> StringIntDict { get; set; } = default!;
    public Dictionary<int, string> IntStringDict { get; set; } = default!;
    public Dictionary<string, List<int>> StringListDict { get; set; } = default!;
    public Dictionary<string, Dictionary<string, int>> NestedDict { get; set; } = default!;
}

