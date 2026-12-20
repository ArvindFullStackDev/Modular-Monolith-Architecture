using Microsoft.EntityFrameworkCore;
using ModularMonolith.Modules.Catalog.DbContexts;
using ModularMonolith.Modules.Catalog.Entities;
using System.Linq.Expressions;

namespace ModularMonolith.Modules.Catalog.Repositories;

public class CatalogRepository
{
    private readonly CatalogDbContext _context;

    public CatalogRepository(CatalogDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetProductByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken ct = default)
    {
        return await _context.Products.Include(p => p.Category).Where(p => p.IsActive).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Product>> FindProductsAsync(Expression<Func<Product, bool>> predicate, CancellationToken ct = default)
    {
        return await _context.Products.Include(p => p.Category).Where(predicate).ToListAsync(ct);
    }

    public async Task<Product> AddProductAsync(Product product, CancellationToken ct = default)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync(ct);
        return product;
    }

    public async Task UpdateProductAsync(Product product, CancellationToken ct = default)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteProductAsync(Product product, CancellationToken ct = default)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Category>> GetAllCategoriesAsync(CancellationToken ct = default)
    {
        return await _context.Categories.ToListAsync(ct);
    }

    public async Task<Category?> GetCategoryByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<Category> AddCategoryAsync(Category category, CancellationToken ct = default)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync(ct);
        return category;
    }

    public async Task UpdateCategoryAsync(Category category, CancellationToken ct = default)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteCategoryAsync(Category category, CancellationToken ct = default)
    {
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync(ct);
    }
}
