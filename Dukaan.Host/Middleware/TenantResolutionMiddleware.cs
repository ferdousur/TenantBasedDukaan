using Dukaan.Infrastructure.Data.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Dukaan.Host.Middleware;

public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, ApplicationDbContext db)
    {
        var merchantIdStr = context.User?.FindFirst("MerchantProfileId")?.Value;

        if (Guid.TryParse(merchantIdStr, out var merchantId))
        {
            var tenantId = await db.Tenants
                .AsNoTracking()
                .IgnoreQueryFilters() // Global filter এ TenantId চেক থাকলে bypass করুন
                .Where(t => t.MerchantProfileId == merchantId)
                .Select(t => t.Id)
                .FirstOrDefaultAsync();

            if (tenantId != Guid.Empty)
                context.Items["TenantId"] = tenantId;
        }

        await _next(context);
    }
}
