// using System.Linq.Expressions;
// using Dukaan.Application.Interfaces;
// using Dukaan.Domain.Entities;
// using Dukaan.Infrastructure.Data.DbContext;
// using Microsoft.EntityFrameworkCore;

// namespace Dukaan.Infrastructure.Data.Repository;

// public class ProductRepository : IRepository<Product>
// {
//     private readonly ApplicationDbContext _context; 
//     public ProductRepository(ApplicationDbContext context)
//     {
//         _context=context;
//     }

//     // public async Task AddAsync(Product entity)
//     // {
//     //     await _context.AddAsync(entity); 
//     // }

//     // public async Task<IEnumerable<Product>?> GetAllTanetAsync()
//     // {
//     //     var result= await _context.Products.ToListAsync(); 
//     //     return result; 
//     // }

//     // public Task<Product?> GetByIdAsync(Guid id)
//     // {
//     //     throw new NotImplementedException();
//     // }

//     // public async Task SaveChangesAsync()
//     // {
//     //    await _context.SaveChangesAsync(); 
//     // }
//     public async Task AddAsync(Product entity)
//     {
//        await _context.AddAsync(entity);
//     }

//     public async Task SaveChangesAsync()
//     {
//         await _context.SaveChangesAsync();
//     }

//     public void Remove(Product entity)
//     {
//         throw new NotImplementedException();
//     }
 
//     public Task<IEnumerable<Product>> FindAsync(Expression<Func<Product, 
//         bool>> predicate, bool trackChanges = false)
//     {
//         throw new NotImplementedException();
//     }

//     public Task<IEnumerable<Product>?> GetAllTanetAsync()
//     {
//         throw new NotImplementedException();
//     }

//     public Task<Product?> GetByIdAsync(Guid id, bool trackChanges = false)
//     {
//         throw new NotImplementedException();
//     }

//     public Task<(IEnumerable<Product> Items, int TotalCount)> GetPagedAsync(int pageNumber, 
//         int pageSize, bool trackChanges = false)
//     {
//         throw new NotImplementedException();
//     }

//     public Task<(IEnumerable<Product> Items, int TotalCount)> GetPagedAsync(Expression<Func<Product, 
//         bool>> predicate, int pageNumber, int pageSize, bool trackChanges = false)
//     {
//         throw new NotImplementedException();
//     }

//     public Task<(IEnumerable<Product> Items, int TotalCount)> GetPagedAsync(Expression<Func<Product, 
//         bool>> predicate, int pageNumber, int pageSize, bool trackChanges, params Expression<Func<Product, object>>[] includes)
//     {
//         throw new NotImplementedException();
//     }

//     public Task CommitTransactionAsync()
//     {
//         throw new NotImplementedException();
//     }

//     public Task BeginTransactionAsync()
//     {
//         throw new NotImplementedException();
//     }
//     public Task RollbackTransactionAsync()
//     {
//         throw new NotImplementedException();
//     }

//     public void Update(Product entity)
//     {
//         throw new NotImplementedException();
//     }
// }