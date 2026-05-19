using Dukaan.Application.Dtos;

namespace Dukaan.Application.Interfaces; 

public interface ITenantService
{
    public Task<TenantResponseDto> GetByIdAsync(Guid id);
    public Task<IEnumerable<TenantResponseDto>?> GetAllTanetAsync();
    public Task<Guid> AddAsync(CreateTenantDto dto);
    public Task SaveChangesAsync();
}