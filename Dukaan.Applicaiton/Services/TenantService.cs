
using Dukaan.Application.Dtos;
using Dukaan.Domain.Entities;

namespace Dukaan.Application.Interfaces; 

public class TenantService : ITenantService
{
    private readonly IRepository<Tenant> _repo;
    public TenantService(IRepository<Tenant> repo)
    {
        _repo=repo;
    }

    public async Task<Guid> AddAsync(CreateTenantDto dto)
    {
        var Tenant= new Tenant
        {
             StoreName=dto.StoreName, 
             Slug=dto.Slug, 
             Category=dto.Category, 
             Country= dto.Country, 
             CreatedAt= DateTime.UtcNow
             //interceptor auto id input kore dibo thats why id no need here 

        };
        await _repo.AddAsync(Tenant);

        await _repo.SaveChangesAsync();

        return Tenant.Id; 
    }

    public Task<IEnumerable<TenantResponseDto>?> GetAllTanetAsync()
    {
        throw new NotImplementedException();
    }

    public Task<TenantResponseDto> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task SaveChangesAsync()
    {
        throw new NotImplementedException();
    }
}