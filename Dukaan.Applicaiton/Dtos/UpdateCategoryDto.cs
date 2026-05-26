namespace Dukaan.Application.Dtos;

public record UpdateCategoryDto(string Name, string? Description, Guid? ParentCategoryId);
