using Dukaan.Application.Common;
using Dukaan.Application.Dtos;
using Dukaan.Application.Interfaces;
using Dukaan.Domain.Entities;

namespace Dukaan.Application.Services; 

public class CategoryService : ICategoryService
{
    private readonly IRepository<Category> _repo; 
    public CategoryService(IRepository<Category> repo)
    {
        _repo=repo; 
    }

    public async Task<CategoryResponseDto> CreateCategory(CreateCategoryDto dto)
    {
        var category= new Category
        {
            Name=dto.name, 
            Description=dto.description, 
            ParentCategoryId=null, 
            IsActive=true
        };

        await _repo.CreateAsync(category);
        
        var categorydto = new CategoryResponseDto(
            category.Id,
            category.Name,
            category.Description,
            category.ParentCategoryId
        );
        return categorydto; 
    }
    public async Task<PagedResult<CategoryResponseDto>> GetAllCategory(PaginationParams dto)
    {
        var PagedResult=await _repo.PaginatedGetAll(
            dto.PageNumber,
            dto.PageSize,
            predicate: null,
            changeTracker: false, 
            includes: [nameof(Category.ChildCategories)]); 

        var categoryDto=PagedResult.Items.Select(category => new CategoryResponseDto(
            category.Id, 
            category.Name, 
            category.Description, 
            category.ParentCategoryId, 
            category.ChildCategories?
                .Select(child=> new CategoryResponseDto(
                    child.Id,         
                    child.Name,       
                    child.Description,
                    child.ParentCategoryId,
                    new List<CategoryResponseDto>()
                )).ToList() ?? new List<CategoryResponseDto>()
        )).ToList(); 

        return new PagedResult<CategoryResponseDto>
        {
            Items = categoryDto,
            TotalCount = PagedResult.TotalCount,
            PageNumber = PagedResult.PageNumber,
            PageSize = PagedResult.PageSize
        };
    } 
}