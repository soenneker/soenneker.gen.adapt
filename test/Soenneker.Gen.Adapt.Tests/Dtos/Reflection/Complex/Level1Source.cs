namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Complex;

public class Level1Source
{
    public int Id { get; set; }
    public Level2Source Level2 { get; set; } = default!;
}

