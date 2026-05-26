using Dukaan.Application.Common;
using Dukaan.Application.Dtos;
using Dukaan.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dukaan.Host.Controllers;

[ApiController]
[Route("/api/[controller]")]
[Authorize]
public class ProductController : ControllerBase
{
    private readonly IProductService _service; 
    public ProductController( IProductService service)
    {
        _service=service;
    }

    [HttpPost]
    public async Task<IActionResult> CreateProductAsync(ProductCreateDto dto)
    {
        var result= await _service.CreateProductAsync(dto);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetALlProductAsync([FromQuery]PaginationParams dto)
    {
        var result= await _service.GetAllProduct(dto);
        return Ok(result);
    }
}
