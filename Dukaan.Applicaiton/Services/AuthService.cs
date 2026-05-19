using Dukaan.Application.Interfaces;
using System.Security.Claims;
using Dukaan.Application.Dtos;

namespace Dukaan.Infrastructure.Data.Services;

public class AuthService : IAuthService
{
   private readonly IUserService _userService;

   public AuthService(IUserService userService)
   {
        _userService=userService;
   }

    public async Task<string> MerchantLoginAsync(LoginAppUserDto dto)
    {
        var result= await _userService.MerchantLoginAsync(dto);

        return result; 

    } 
}