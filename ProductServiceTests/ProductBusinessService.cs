using ProductCatalog.Grpc;
using System;
using System.Threading.Tasks;
using ProductCatalogGrpcSystemService.Data.Models;

namespace ProductCatalogGrpcSystemService.Business
{
    public class ProductBusinessService
    {
        private readonly IProductService _productService;

        public ProductBusinessService(IProductService productService)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
        }

        public async Task<CreateResponse> CreateProductAsync(CreateRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);
        
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                throw new ArgumentException("Product name is required", nameof(request.Name));
            }

            if (request.Price < 0)
            {
                throw new ArgumentException("Price cannot be negative", nameof(request.Price));
            }

            var product = new Product
            {
                Name = request.Name.Trim(),
                Description = request.Description?.Trim() ?? string.Empty
            };
            await _productService.CreateAsync(product);

            return new CreateResponse
            {
                Name = product.Name
            };
            
                
        }

        public async Task<Response<Product?>> GetProductByIdAsync(int id)
        {
            if (string.IsNullOrWhiteSpace(id.ToString()))
                throw new ArgumentException("ID is required", nameof(id));

            return await _productService.GetByIdAsync(id);
        }
    }

  

   
}