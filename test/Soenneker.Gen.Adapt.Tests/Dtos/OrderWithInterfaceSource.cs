using Soenneker.Gen.Adapt.Tests.Dtos.Abstract;

namespace Soenneker.Gen.Adapt.Tests.Dtos;

public class OrderWithInterfaceSource
{
    public string OrderId { get; set; } = default!;
    public IProductInterface Product { get; set; } = default!;
    public IPersonInterface Customer { get; set; } = default!;
}

