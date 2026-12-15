namespace Soenneker.Gen.Adapt.Tests.Dtos;

public class OrderWithInterfaceDest
{
    public string OrderId { get; set; } = default!;
    public ProductClass Product { get; set; } = default!;
    public PersonClass Customer { get; set; } = default!;
}

