using Dukaan.Application.Common;
using Dukaan.Application.Dtos;

namespace Dukaan.Application.Interfaces;

public interface IProductService
{
    Task<ProductResponseDto> CreateProductAsync(ProductCreateDto dto);
    Task<PagedResult<ProductResponseDto>> GetAllProduct(PaginationParams dto);
}