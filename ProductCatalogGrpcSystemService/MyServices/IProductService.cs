

using ProductCatalogGrpcSystemService.Data.Models;

public interface IProductService
{
    Task<Response<Product?>> GetByIdAsync(int id);
    Task<Response<String>> CreateAsync(Product product);
    Task<Response<String>> UpdateAsync(Product product);
    Task<Response<String>> DeleteAsync(int id);
}