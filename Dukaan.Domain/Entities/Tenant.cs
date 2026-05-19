using Dukaan.Domain.Interfaces;

namespace Dukaan.Domain.Entities; 

public class Tenant : IMerchantOwnedEntity 
{
    public Guid Id { get; set; }
    public Guid? MerchantProfileId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public MerchantProfile MerchantProfile { get; set; } = null!;
    public List<Product> Products {get;set;}
}