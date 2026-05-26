namespace Dukaan.Application.Dtos;

public record ProductCreateDto(string name, decimal price, bool IsActive, Guid CategoryId); 