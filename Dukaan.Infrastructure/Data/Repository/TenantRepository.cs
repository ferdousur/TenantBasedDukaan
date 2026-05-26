// using System.Collections.ObjectModel;
// using System.Linq.Expressions;
// using Dukaan.Application.Interfaces;
// using Dukaan.Domain.Entities;
// using Dukaan.Infrastructure.Data.DbContext;
// using Microsoft.EntityFrameworkCore;

// namespace Dukaan.Infrastructure.Data.Repository;

// public class TenantRepository : IRepository<Tenant>
// {
//     private readonly ApplicationDbContext _context; 

//     public TenantRepository(ApplicationDbContext context)
//     {
//         _context=context;
//     }

//     public Task AddAsync(Tenant entity)
//     {
//         throw new NotImplementedException();
//     }

//     public Task BeginTransactionAsync()
//     {
//         throw new NotImplementedException();
//     }

//     public Task CommitTransactionAsync()
//     {
//         throw new NotImplementedException();
//     }

//     public Task<IEnumerable<Tenant>> FindAsync(Expression<Func<Tenant, bool>> predicate, bool trackChanges = false)
//     {
//         throw new NotImplementedException();
//     }

//     public Task<Tenant?> GetByIdAsync(Guid id, bool trackChanges = false)
//     {
//         throw new NotImplementedException();
//     }

//     public Task<(IEnumerable<Tenant> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, bool trackChanges = false)
//     {
//         throw new NotImplementedException();
//     }

//     public Task<(IEnumerable<Tenant> Items, int TotalCount)> GetPagedAsync(Expression<Func<Tenant, bool>> predicate, int pageNumber, int pageSize, bool trackChanges = false)
//     {
//         throw new NotImplementedException();
//     }

//     public Task<(IEnumerable<Tenant> Items, int TotalCount)> GetPagedAsync(Expression<Func<Tenant, bool>> predicate, int pageNumber, int pageSize, bool trackChanges, params Expression<Func<Tenant, object>>[] includes)
//     {
//         throw new NotImplementedException();
//     }

//     public void Remove(Tenant entity)
//     {
//         throw new NotImplementedException();
//     }

//     public Task RollbackTransactionAsync()
//     {
//         throw new NotImplementedException();
//     }

//     public Task SaveChangesAsync()
//     {
//         throw new NotImplementedException();
//     }

//     public void Update(Tenant entity)
//     {
//         throw new NotImplementedException();
//     }

//     // public async Task AddAsync(Tenant entity)
//     // {
//     //    await _context.AddAsync(entity); 
//     // }

//     // public async Task<IEnumerable<Tenant?>> GetAllTanetAsync()
//     // {
//     //     return await _context.Tenants.ToListAsync(); 
//     // }

//     // public async Task<Tenant?> GetByIdAsync(Guid id)
//     // {
//     //     return await _context.Tenants.FindAsync(id); 
//     // }

//     // public async Task SaveChangesAsync()
//     // {
//     //     await _context.SaveChangesAsync();
//     // }

// }