using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ResourceServer.Dtos;
using Volo.Abp.Application.Services;

namespace ResourceServer.Products;

public class ProductAppService : ApplicationService, IProductAppService
{
    public async Task<List<ProductDto>> GetAllProductsAsync()
    {
        return await Task.FromResult<List<ProductDto>>(new List<ProductDto>
        {
            new() {
                Id = Guid.NewGuid(),
                ItemCode = "SKU00001",
                ItemName = "Apple iPhone 17 promax",
                Qty = 10
            },
            new() {
                Id = Guid.NewGuid(),
                ItemCode = "SKU00002",
                ItemName = "Samsung Galaxy S25",
                Qty = 10
            }
        });
    }
}
