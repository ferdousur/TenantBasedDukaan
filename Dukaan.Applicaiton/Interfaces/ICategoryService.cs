using Dukaan.Application.Common;
using Dukaan.Application.Dtos;

namespace Dukaan.Application.Interfaces;

public interface ICategoryService
{
    Task<CategoryResponseDto> CreateCategory(CreateCategoryDto dto);
    Task<PagedResult<CategoryResponseDto>> GetAllCategory(PaginationParams dto);
}