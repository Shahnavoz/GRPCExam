using Grpc.Core;
using Microsoft.Extensions.Logging;
using ProductCatalog.Grpc;   // ← очень важно!

namespace ProductCatalogGrpcSystemService.Services
{
    public class ProductGrpcService : ProductCatalog.Grpc.ProductService.ProductServiceBase
    {
        private readonly ILogger<ProductGrpcService> _logger;

        public ProductGrpcService(ILogger<ProductGrpcService> logger)
        {
            _logger = logger;
        }

        public override Task<GetByIdResponse> GetById(GetByIdRequest request, ServerCallContext context)
        {
            if (string.IsNullOrWhiteSpace(request.Id))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "ID is required"));

            
            var response = new GetByIdResponse
            {
                Id = request.Id,
                Name = "Test Product",
                Description = "This is a ..."
            };

            return Task.FromResult(response);
        }

        public override Task<CreateResponse> Create(CreateRequest request, ServerCallContext context)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Name is required"));

            if (request.Price < 0)
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Price cannot be negative"));


            var response = new CreateResponse
            {
                Name = request.Name
            };

            _logger.LogInformation("Product created: {Name} (ID: {Id})", request.Name);

            return Task.FromResult(response);
        }

        public override Task<UpdateResponse> Update(UpdateRequest request, ServerCallContext context)
        {
            if (string.IsNullOrWhiteSpace(request.Id))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "ID is required"));

            if (string.IsNullOrWhiteSpace(request.Name))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Name is required"));

            var response = new UpdateResponse
            {
                Name = request.Name,
                Description = request.Description
            };

            _logger.LogInformation("Product updated: {Id}", request.Id);

            return Task.FromResult(response);
        }

        public override Task<DeleteResponse> Delete(GetByIdRequest request, ServerCallContext context)
        {
            if (string.IsNullOrWhiteSpace(request.Id))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "ID is required"));

            var response = new DeleteResponse
            {
                Message = $"Product with ID {request.Id} deleted successfully"
            };

            _logger.LogInformation("Product deleted: {Id}", request.Id);

            return Task.FromResult(response);
        }
    }
}