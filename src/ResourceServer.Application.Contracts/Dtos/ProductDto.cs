using System;

namespace ResourceServer.Dtos;

public class ProductDto
{
    public Guid Id { get; set; }
    public required string ItemCode { get; set; }
    public required string ItemName { get; set; }
    public int Qty { get; set; }
}
