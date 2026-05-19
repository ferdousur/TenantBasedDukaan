using Dukaan.Application.Dtos;

namespace Dukaan.Application.Interfaces;

public interface IUserService
{
    Task<string> MerchantRegisterAsync(RegisterAppUserDto dto); 
    Task<string> MerchantLoginAsync(LoginAppUserDto dto);
}