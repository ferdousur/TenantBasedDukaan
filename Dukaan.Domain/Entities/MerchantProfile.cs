namespace Dukaan.Domain.Entities;

public class MerchantProfile
{
    public Guid Id { get; set; }
    public Guid ApplicationUserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public ICollection<Tenant> Tenants { get; set; } = [];
}