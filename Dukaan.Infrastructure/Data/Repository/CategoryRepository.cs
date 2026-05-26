// using System.Linq.Expressions;
// using Dukaan.Application.Interfaces;
// using Dukaan.Domain.Entities;
// using Dukaan.Infrastructure.Data.DbContext;

// namespace Dukaan.Infrastructure.Data.Repository;

// public class CategoryRepository : IRepository<Category>
// {
//     private ApplicationDbContext _context;

//     public CategoryRepository(ApplicationDbContext context)
//     {
//         _context=context; 
//     }

//     public Task AddAsync(Category entity)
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

//     public Task<IEnumerable<Category>> FindAsync(Expression<Func<Category, bool>> predicate, 
//         bool trackChanges = false)
//     {
//         throw new NotImplementedException();
//     }

//     public Task<Category?> GetByIdAsync(Guid id, bool trackChanges = false)
//     {
//         throw new NotImplementedException();
//     }

//     public Task<(IEnumerable<Category> Items, int TotalCount)> GetPagedAsync(int pageNumber, 
//         int pageSize, bool trackChanges = false)
//     {
//         throw new NotImplementedException();
//     }

//     public Task<(IEnumerable<Category> Items, int TotalCount)> GetPagedAsync(Expression<Func<Category, 
//         bool>> predicate, int pageNumber, int pageSize, bool trackChanges = false)
//     {
//         throw new NotImplementedException();
//     }

//     public Task<(IEnumerable<Category> Items, int TotalCount)> GetPagedAsync(Expression<Func<Category, 
//         bool>> predicate, int pageNumber, int pageSize, bool trackChanges, params Expression<Func<Category, object>>[] includes)
//     {
//         throw new NotImplementedException();
//     }

//     public void Remove(Category entity)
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

//     public void Update(Category entity)
//     {
//         throw new NotImplementedException();
//     }
// }