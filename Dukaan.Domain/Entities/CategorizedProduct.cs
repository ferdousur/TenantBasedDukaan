using Dukaan.Domain.Interfaces;

namespace Dukaan.Domain.Entities;

public class ProductCategory : ITenantOwnedEntity
{
    public Guid ProductId {get;set;}
    public Guid CategoryId {get;set;}
    public Guid? TenantId { get;set; }
    public Category Category {get;set;}
    public Product Product {get;set;}
}