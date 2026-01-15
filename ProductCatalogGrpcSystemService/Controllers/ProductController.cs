using Microsoft.AspNetCore.Mvc;
using ProductCatalogGrpcSystemService.Data.Models;

namespace ProductCatalogGrpcSystemService.Controllers;
[ApiController]
[Route("[controller]")]
public class ProductController(IProductService service):ControllerBase
{
    [HttpGet]
    public async Task<Response<Product?>> GetProductByIdAsync(int id)
    {
        return await service.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<String>> CreateProductAsync(Product product)
    {
        return await service.CreateAsync(product);
    }

    [HttpPut]
    public async Task<Response<String>> UpdateProductAsync(Product product)
    {
        return await service.UpdateAsync(product);
    }
    
    [HttpDelete]
    public async Task<Response<String>> DeleteProductAsync(int id)
    {
        return await service.DeleteAsync(id);
    }
}