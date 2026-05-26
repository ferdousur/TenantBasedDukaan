using Dukaan.Domain.Interfaces;

namespace Dukaan.Domain.Entities;

public class Category : ITenantOwnedEntity
{
    public Guid Id {get;set;}
    public Guid? TenantId { get; set;}
    public string Name {get;set;}=string.Empty;
    public string? Description {get;set;}
    public bool IsActive {get;set;}= true;

    //[fk]amar kono parent ache ? thakle id koto
    public Guid? ParentCategoryId {get;set;}

    //navigation property ami ki karo child ? 
    public Category? ParentCategory {get;set;}

    //navigation property amr child ache ? Multiple 
    public ICollection<Category> ChildCategories {get;set;}=[]; 


    public ICollection<ProductCategory> ProductCategories {get;set;}=[]; 
}