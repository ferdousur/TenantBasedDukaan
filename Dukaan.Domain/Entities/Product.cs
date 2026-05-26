using Dukaan.Domain.Interfaces;

namespace Dukaan.Domain.Entities;

public class Product : ITenantOwnedEntity
{
    public Guid Id {get;set;}
    public Guid? TenantId { get; set ; }
    public string Name {get;set;}=string.Empty; 
    public decimal Price {get;set;}
    public bool IsActive {get;set;}= true; 
    public ICollection<ProductCategory> ProductCategories {get;set;}=[];
}