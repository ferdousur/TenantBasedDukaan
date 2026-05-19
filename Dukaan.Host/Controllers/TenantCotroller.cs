
using Dukaan.Application.Dtos;
using Dukaan.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dukaan.Host.Controllers;

[ApiController]
[Route("/api/auth")]
[Authorize]
public class TenantController : ControllerBase
{
  
    private readonly ITenantService _tenantService;

    public TenantController(ITenantService tenantService)
    {
            _tenantService=tenantService;
    }

    [HttpPost("tenant")] 
    public async Task<IActionResult> RegisterTenant(CreateTenantDto request)
    {
        var result= await _tenantService.AddAsync(request); 

        return Ok(result); 
    }
    
}
