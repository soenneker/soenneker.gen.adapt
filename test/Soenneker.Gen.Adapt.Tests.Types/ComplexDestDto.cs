namespace Soenneker.Gen.Adapt.Tests.Types;

public class ComplexDestDto
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public int Value { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
    public NestedDestObjectDto NestedObject { get; set; } = default!;
    public List<string> Tags { get; set; } = [];
}
