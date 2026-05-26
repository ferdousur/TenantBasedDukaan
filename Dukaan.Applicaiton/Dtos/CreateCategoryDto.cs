namespace Dukaan.Application.Dtos; 

public record CreateCategoryDto(string name, string? description, Guid? ParentCategoryId); 