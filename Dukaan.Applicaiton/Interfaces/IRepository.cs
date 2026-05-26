using System.Linq.Expressions;
using Dukaan.Application.Common;

namespace Dukaan.Application.Interfaces;

public interface IRepository<T>
{
    Task<T> CreateAsync(T entity);
    Task<PagedResult<T>> PaginatedGetAll(
    int pageNumber, 
    int pageSize, 
    Expression<Func<T, bool>> predicate = null, 
    bool changeTracker = false, 
    params string[] includes);
    
}