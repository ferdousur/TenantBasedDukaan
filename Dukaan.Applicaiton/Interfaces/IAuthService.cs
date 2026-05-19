using Dukaan.Application.Dtos;

public interface IAuthService
{
    Task<string> MerchantLoginAsync(LoginAppUserDto request);
}