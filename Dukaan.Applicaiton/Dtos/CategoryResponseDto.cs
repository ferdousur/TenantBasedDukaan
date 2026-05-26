namespace Dukaan.Application.Dtos; 

public record CategoryResponseDto(Guid Id, string name, string? description, Guid? ParentCategoryId, 
    ICollection<CategoryResponseDto> SubCategories=null); 
