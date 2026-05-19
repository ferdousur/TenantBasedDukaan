
using Dukaan.Application.Dtos;

namespace Dukaan.Application.Interfaces;

public interface IProductService
{
    Task<PoductResponseDto> AddAsync(PoductCreateDto dto );
    Task<List<PoductResponseDto>> GetAllProductAsync(); 
    Task SaveChangesAsync();
}