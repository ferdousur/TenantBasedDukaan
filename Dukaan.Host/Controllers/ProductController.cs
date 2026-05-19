
using Dukaan.Application.Dtos;
using Dukaan.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dukaan.Host.Controllers;

[ApiController]
[Route("/api/controller")]
[Authorize]
public class ProductController : ControllerBase
{
  
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
            _productService=productService;
    }

    [HttpPost("product")] 
    public async Task<IActionResult> ProductRegister( PoductCreateDto request)
    {
        var result= await _productService.AddAsync(request); 

        return Ok(result); 
    }
    
}
