
namespace Dukaan.Application.Dtos;

public class TenantResponseDto
{
    public Guid MerchantProfileId {get;set;}
    public Guid? Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } 
}