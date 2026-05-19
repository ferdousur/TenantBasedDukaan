using System.Collections.ObjectModel;
using Dukaan.Application.Interfaces;
using Dukaan.Domain.Entities;
using Dukaan.Infrastructure.Data.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Dukaan.Infrastructure.Data.Repository;

public class TenantRepository : IRepository<Tenant>
{
    private readonly ApplicationDbContext _context; 

    public TenantRepository(ApplicationDbContext context)
    {
        _context=context;
    }

    public async Task AddAsync(Tenant entity)
    {
       await _context.AddAsync(entity); 
    }

    public async Task<IEnumerable<Tenant?>> GetAllTanetAsync()
    {
        return await _context.Tenants.ToListAsync(); 
    }

    public async Task<Tenant?> GetByIdAsync(Guid id)
    {
        return await _context.Tenants.FindAsync(id); 
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}