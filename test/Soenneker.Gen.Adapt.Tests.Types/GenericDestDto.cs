namespace Soenneker.Gen.Adapt.Tests.Types;

public class GenericDestDto<T>
{
    public T Value { get; set; } = default!;
    public string Id { get; set; } = default!;
    public List<T> Items { get; set; } = [];
}

