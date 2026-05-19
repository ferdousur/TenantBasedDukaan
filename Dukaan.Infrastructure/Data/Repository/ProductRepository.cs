using Dukaan.Application.Interfaces;
using Dukaan.Domain.Entities;
using Dukaan.Infrastructure.Data.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Dukaan.Infrastructure.Data.Repository;

public class ProductRepository : IRepository<Product>
{
    private readonly ApplicationDbContext _context; 
    public ProductRepository(ApplicationDbContext context)
    {
        _context=context;
    }

    public async Task AddAsync(Product entity)
    {
        await _context.AddAsync(entity); 
    }

    public async Task<IEnumerable<Product>?> GetAllTanetAsync()
    {
        var result= await _context.Products.ToListAsync(); 
        return result; 
    }

    public Task<Product?> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task SaveChangesAsync()
    {
       await _context.SaveChangesAsync(); 
    }
}