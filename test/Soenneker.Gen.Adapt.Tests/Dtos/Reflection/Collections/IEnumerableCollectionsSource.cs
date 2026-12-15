using System.Collections.Generic;

namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Collections;

public class IEnumerableCollectionsSource
{
    public IEnumerable<int> IntEnumerable { get; set; } = default!;
    public ICollection<string> StringCollection { get; set; } = default!;
    public IList<double> DoubleList { get; set; } = default!;
    public IReadOnlyList<int> ReadOnlyIntList { get; set; } = default!;
    public IReadOnlyCollection<string> ReadOnlyStringCollection { get; set; } = default!;
}

