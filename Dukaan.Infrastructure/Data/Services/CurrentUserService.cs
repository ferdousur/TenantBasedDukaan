using System.Security.Claims;
using Dukaan.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Dukaan.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? MerchantProfileId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?
                .User.FindFirstValue("MerchantProfileId");

            if (Guid.TryParse(claim, out var id))
                return id;

            return null;
        }
    }
}