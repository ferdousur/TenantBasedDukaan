
using Dukaan.Application.Dtos;
using Dukaan.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Dukaan.Host.Controllers;

[ApiController]
[Route("/api/auth")]
public class UserLoginController : ControllerBase
{
  
  private readonly IUserService _authenticaiton;

  public UserLoginController(IUserService authenticaiton)
  {
        _authenticaiton=authenticaiton;
  }
  [HttpPost("register")] 
  public async Task<IActionResult> UserRegistration(RegisterAppUserDto request)
    {
        var response= await _authenticaiton.MerchantRegisterAsync(request); 
        return Ok(response); 
    }
    
  [HttpPost("login")] 
  public async Task<IActionResult> UserLogin(LoginAppUserDto request)
    {
        var response= await _authenticaiton.MerchantLoginAsync(request); 
        return Ok(response); 
    }
}