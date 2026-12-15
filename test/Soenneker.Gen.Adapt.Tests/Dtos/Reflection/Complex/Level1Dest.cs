namespace Soenneker.Gen.Adapt.Tests.Dtos.Reflection.Complex;

public class Level1Dest
{
    public int Id { get; set; }
    public Level2Dest Level2 { get; set; } = default!;
}

