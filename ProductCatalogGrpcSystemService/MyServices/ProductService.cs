// Services/ProductService.cs

using System.Net;
using Microsoft.EntityFrameworkCore;
using ProductCatalogGrpcSystemService.Data;
using ProductCatalogGrpcSystemService.Data.Models;
using ProductCatalogGrpcSystemService.Services;

public class ProductService(ApplicationDbContext context):IProductService
{
    public async Task<List<Product>> GetAllAsync()
    {
        var products= context.Products;
        return products.ToListAsync().Result;
    }

    public async Task<Response<Product?>> GetByIdAsync(int id)
    {
        var product = context.Products.FindAsync(id);
        return product==null ? new Response<Product?>(HttpStatusCode.InternalServerError,product.ToString())
            : new Response<Product?>(HttpStatusCode.OK,product.ToString());
    }

    public async Task<Response<String>> CreateAsync(Product product)
    {
        var p = context.Products.Add(product);
        await context.SaveChangesAsync();
        return p!=null ? new Response<String>(HttpStatusCode.Created, product.ToString())
            : new Response<String>(HttpStatusCode.InternalServerError,product.ToString());
    }

    public async Task<Response<String>> UpdateAsync(Product product)
    {
        var p = context.Products.Update(product);
        await context.SaveChangesAsync();
        return p != null
            ? new Response<String>(HttpStatusCode.OK, "Updated!!!")
            : new Response<String>(HttpStatusCode.InternalServerError, "Some thing went wrong");
    }

    public async Task<Response<String>> DeleteAsync(int id)
    {
        var product = context.Products.Find(id);
         context.Remove(product);
         await context.SaveChangesAsync();
         return product!=null ? new Response<String>(HttpStatusCode.OK, "Deleted!!!")
             : new Response<String>(HttpStatusCode.InternalServerError, "Some thing went wrong");
    }
}