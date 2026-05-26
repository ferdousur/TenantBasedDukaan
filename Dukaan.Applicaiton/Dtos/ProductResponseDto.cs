namespace Dukaan.Application.Dtos;

public record ProductResponseDto(Guid Id, string name, decimal price, List<Guid> CategoryIds); 