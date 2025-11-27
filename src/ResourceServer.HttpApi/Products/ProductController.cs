using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResourceServer.Controllers;
using ResourceServer.Dtos;
using Volo.Abp;

namespace ResourceServer.Products
{
    [Route("api/product")]
    [ApiController]
    public class ProductController(IProductAppService service) : ResourceServerController
    {
        [HttpGet("get-all")]
        public async Task<List<ProductDto>> GetAllProductsAsync()
        {
            return await service.GetAllProductsAsync();
        }

        [Authorize]
        [HttpGet("get-all-protected")]
        public async Task<List<ProductDto>> GetAllProductsProtectedAsync()
        {
            return await service.GetAllProductsAsync();
        }
    }
}
