using Dukaan.Application.Common;
using Dukaan.Application.Dtos;
using Dukaan.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Dukaan.Host.Controllers;

[ApiController]
[Route("/api/[controller]")]
[Authorize]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _service; 
    public CategoryController( ICategoryService service)
    {
        _service=service;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategory(CreateCategoryDto dto)
    {
        var result= await _service.CreateCategory(dto);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetALlCategory([FromQuery]PaginationParams dto)
    {
        var result= await _service.GetAllCategory(dto);
        return Ok(result);
    }
}
