using Microsoft.EntityFrameworkCore;
using ProductCatalogGrpcSystemService.Data.Models;

namespace ProductCatalogGrpcSystemService.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):DbContext(options)
{
    public DbSet<Product>  Products { get; set; }
    
}