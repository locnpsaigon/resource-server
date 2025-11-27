using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ResourceServer.Dtos;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace ResourceServer.Products;


[RemoteService(false)]
public interface IProductAppService : IApplicationService
{
    Task<List<ProductDto>> GetAllProductsAsync();
}
