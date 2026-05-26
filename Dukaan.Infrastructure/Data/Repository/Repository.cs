using System.Linq.Expressions;
using Dukaan.Application.Common;
using Dukaan.Application.Interfaces;
using Dukaan.Infrastructure.Data.DbContext;
using Dukaan.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Dukaan.Infrastructure.Repository;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly ApplicationDbContext _context; 
    private readonly DbSet<T> _dbset;

    public Repository(ApplicationDbContext context)
    {
        _context=context;
        _dbset=_context.Set<T>(); 
    }

    public async Task<T> CreateAsync(T entity)
    {
        var result= await _context.AddAsync(entity);
        await _context.SaveChangesAsync();
        return result.Entity; 
    }

    public async Task<T> GetByIdAsync(int Id, bool changeTracker=false)
    {
        IQueryable<T> query= _dbset;
        if (changeTracker == false)
        {
            query = query.AsNoTracking(); 
        }
        var result =await query.FirstOrDefaultAsync(ef=> EF.Property<int>(ef, "Id")==Id);
        return  result!;

    }

    public async Task<PagedResult<T>> PaginatedGetAll(
        int pageNumber, 
        int pageSize, 
        Expression<Func<T, bool>> predicate = null, 
        bool changeTracker = false, 
        params string[] includes) 
    {
        IQueryable<T> query = _dbset; 

        if (changeTracker == false)
        {
            query = query.AsNoTracking(); 
        }

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        if (includes != null && includes.Length > 0)
        {
            foreach (var include in includes)
            {
                query = query.Include(include); 
            }
        }

        return await query.ToPagedResultAsync(pageNumber, pageSize);
        }

    // //this one is simple plagination sob niye ashbe without any condition right ?
    // public async Task<PagedResult<T>> PaginatedGetAll(
    //     int pageNumber, 
    //     int Pagesize, bool changeTracker=false)
    // {
    //     IQueryable<T> query= _dbset;
      
    //     if(changeTracker==false)
    //     {
    //         query=query.AsNoTracking(); 
    //     } 
    //     return  await query.ToPagedResultAsync(pageNumber, Pagesize);
    // }

    // //pagination with condition like(ay Tenant er product gulo daw or Ay category er product gulo daw)
    // public async Task<PagedResult<T>> PaginatedGetAll(
    //     int pageNumber, int Pagesize, Expression<Func<T, bool>> predicate, bool changeTracker=false)
    // {
    //     IQueryable<T> query=_dbset; 
    //     if(changeTracker==false)
    //     {
    //         query=query.AsNoTracking(); 
    //     }

    //     if (predicate != null)
    //     {
    //         query = query.Where(predicate);
    //     }

    //     return  await query.ToPagedResultAsync(pageNumber, Pagesize);
    // }

    // //pagination with condition and Include (like many to many 
    // //              junction table theke kicu data niye ase jure dibo)
    // public async Task<PagedResult<T>> PaginatedGetAll(
    //     int pageNumber, int Pagesize, Expression<Func<T, bool>> predicate, 
    //     bool changeTracker=false, params string[] includes)
    // {
    //     IQueryable<T> query=_dbset; 
    //     if(changeTracker==false)
    //     {
    //         query=query.AsNoTracking(); 
    //     }
    //     if( predicate!=null)
    //     {
    //          query=query.Where(predicate);
    //     }
       

    //     if(includes!=null && includes.Length> 0)
    //     {
    //         foreach(var include in includes)
    //         {
    //             query=query.Include(include); 
    //         }
    //     }
    //     return  await query.ToPagedResultAsync(pageNumber, Pagesize);
    // }
}