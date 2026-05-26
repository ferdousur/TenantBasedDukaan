using Dukaan.Application.Common;
using Dukaan.Application.Dtos;
using Dukaan.Application.Interfaces;
using Dukaan.Domain.Entities;

namespace Dukaan.Application.Services;

public class ProductService : IProductService
{
    private readonly IRepository<Product> _repo; 
    public ProductService(IRepository<Product> repo)
    {
        _repo=repo; 
    }
    public async Task<ProductResponseDto> CreateProductAsync(ProductCreateDto dto)
    {
        var Product= new Product
        {
            Name=dto.name, 
            Price=dto.price, 
            IsActive=true, 
            ProductCategories=new List<ProductCategory>
            {
                new ProductCategory
                {
                    CategoryId=dto.CategoryId
                }
            }
        };

        var saveProduct= await _repo.CreateAsync(Product); 
        var categoryIds=saveProduct.ProductCategories?.Any()==true ? 
        saveProduct.ProductCategories.Select(pc=> pc.CategoryId).ToList()
        : new List<Guid> {dto.CategoryId}; 

        return new ProductResponseDto
        (
            saveProduct.Id, 
            saveProduct.Name, 
            saveProduct.Price, 
            categoryIds
        );
    }

    public async Task<PagedResult<ProductResponseDto>> GetAllProduct(PaginationParams dto)
    {
        var PagedResult= await _repo.PaginatedGetAll(
            dto.PageNumber, 
            dto.PageSize,
            predicate: null!,
            changeTracker:false,
            includes:[nameof(Product.ProductCategories)]);

        var productdto=PagedResult.Items.Select(product=> new ProductResponseDto 
        (
            product.Id,
            product.Name,
            product.Price, 
            product.ProductCategories
                .Select(c=> c.CategoryId)
                .ToList()
        )).ToList();


       return new PagedResult<ProductResponseDto>
       {
           Items=productdto, 
           PageNumber=PagedResult.PageNumber, 
           PageSize=PagedResult.PageSize, 
           TotalCount=PagedResult.TotalCount
       };
    }
}