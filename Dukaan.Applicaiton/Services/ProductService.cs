using Dukaan.Application.Dtos;
using Dukaan.Application.Interfaces;
using Dukaan.Domain.Entities;

namespace Dukaan.Application.Interfaces; 

public class ProductService : IProductService 
{
    private readonly IRepository<Product> _repo; 
    public ProductService(IRepository<Product> repo)
    {
        _repo=repo; 
    }

    public async Task<PoductResponseDto> AddAsync(PoductCreateDto dto )
    {
        var Product= new Product
        {
             Name=dto.Name, 
             Description= dto.Description, 
             Price=dto.Price, 
             StockQuantity=dto.StockQuantity, 
             ImageUrl=dto.ImageUrl
           
             //interceptor auto id input kore dibo thats why id no need here 
        };
        await _repo.AddAsync(Product);

        await _repo.SaveChangesAsync();

        var response= new PoductResponseDto
        {
            ProductId=Product.Id, 
            Name=Product.Name, 
            Price=Product.Price, 
            ImageUrl=Product.ImageUrl, 
            StockQuantity=Product.StockQuantity
        }; 

        return response; 
    }

    public Task<List<PoductResponseDto>> GetAllProductAsync()
    {
        throw new NotImplementedException();
    }

    public Task SaveChangesAsync()
    {
        throw new NotImplementedException();
    }
}