using Dukaan.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace Dukaan.Infrastructure.Extensions; 

public static class QueryableExtension 
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query, int PageNumber, int PageSize )
    {
        var totalCount=await query.CountAsync(); 
        var items= await query
                    .Skip((PageNumber-1)*PageSize)
                    .Take(PageSize)
                    .ToListAsync();


        return new PagedResult<T>
        {
             Items=items, 
             PageNumber=PageNumber,
             PageSize=PageSize,
             TotalCount=totalCount
        };
    }
}