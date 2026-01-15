
using Moq;
using ProductCatalog.Grpc;
using ProductCatalogGrpcSystemService.Business;
using ProductCatalogGrpcSystemService.Data.Models;

namespace ProductServiceTests;

public class ProductBusinessServiceTests
{
    private readonly Mock<IProductService> _productServiceMock;
    private readonly ProductBusinessService _productBusinessService;

    public ProductBusinessServiceTests()
    {
        _productServiceMock = new Mock<IProductService>();
        _productBusinessService = new ProductBusinessService(_productServiceMock.Object);   
    }
    [Fact]
    public async Task CreateProductAsync_ValidRequest()
    {
        var request = new CreateRequest
        {
            Name = "Test",
            Price = 100
        };
        
        Product? capturedProduct = null;

        _productServiceMock
            .Setup(s => s.CreateAsync(It.IsAny<Product>()))
            .Callback<Product>(p => capturedProduct = p)
            .Returns((Task<Response<string>>)Task.CompletedTask);
        
        var response = await _productBusinessService.CreateProductAsync(request);
        Assert.NotNull(response);
        Assert.NotEmpty(response.Id);
        Assert.Equal("Test", response.Id);

        Assert.NotNull(capturedProduct);
        Assert.Equal(response.Name, capturedProduct.Name);
    }

    [Theory]
    [InlineData("Name is required", null)]
    [InlineData("Name is required", "")]
    [InlineData("Name is required", "  ")]

    public async Task CreateProductAsync_InvalidName(string name, string expectedMessage)
    {
        var request = new CreateRequest
        {
            Name = name,
        };
        
        var exception=await Assert.ThrowsAsync<ArgumentException>(() => _productBusinessService.CreateProductAsync(request));
        
        Assert.Equal(expectedMessage, exception.Message);
        Assert.Equal(nameof(request.Name), exception.ParamName);
    }

    [Fact]
    public async Task CreateProductAsync_InvalidPrice()
    {
        var request = new CreateRequest
        {
            Name = "Test",
            Price = -10
        };
        
        var exception=await Assert.ThrowsAsync<ArgumentException>(() => _productBusinessService.CreateProductAsync(request));
        
        Assert.Equal("Price cannot be negative", exception.Message);
        Assert.Equal(nameof(request.Price), exception.ParamName);
    }
    
    [Fact]
    
    public void Constructor_ThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new ProductBusinessService(null));
    }
    
}