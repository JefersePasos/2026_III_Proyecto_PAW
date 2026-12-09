using Microsoft.EntityFrameworkCore;
using PAW.DataAccess.MSSQL;
using PAW.Models;
using PAW.Repositories;

namespace PAW.DataAccess.Repositories;

public interface IProductRepository : IRepositoryBase<Product>
{
    /// <summary>
    /// Busca un producto junto con su categoria, inventario y supplier.
    /// </summary>
    Task<Product?> FindWithDetailsAsync(int id);
}

public class ProductRepository(ProductDbContext context) : RepositoryBase<Product>(context), IProductRepository
{
    public async Task<Product?> FindWithDetailsAsync(int id)
    {
        return await DbContext.Products
            .Include(p => p.Category)
            .Include(p => p.Inventory)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }
}
