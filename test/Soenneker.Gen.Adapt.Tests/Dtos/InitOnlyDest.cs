namespace Soenneker.Gen.Adapt.Tests.Dtos;

public class InitOnlyDest
{
    public string Id { get; init; } = default!;
    public string Name { get; init; } = default!;
    public int Count { get; set; }
}

