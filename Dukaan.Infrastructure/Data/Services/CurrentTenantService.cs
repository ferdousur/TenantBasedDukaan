using Dukaan.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Dukaan.Infrastructure.Services;

public class CurrentTenantService : ICurrentTenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentTenantService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? TenantId
    {
        get
        {
            if (_httpContextAccessor.HttpContext == null)
                return null;

            return _httpContextAccessor.HttpContext.Items["TenantId"] as Guid?;
        }
    }
    public Guid? GetCurrentTenantId()
    {
        return TenantId;
    }
}