using Dukaan.Application.Interfaces;
using Dukaan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Dukaan.Infrastructure.Data.Interceptors;

public class IdInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUserService;
    private readonly ICurrentTenantService _currentTenantService; 

    public IdInterceptor(
        ICurrentUserService currentUserService,
        ICurrentTenantService currentTenantService)
    {
        _currentUserService = currentUserService;
        _currentTenantService = currentTenantService;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context == null)
            return base.SavingChangesAsync(eventData, result, cancellationToken);

        // ChangeTracker থেকে শুধু 'Added' স্টেটের এন্ট্রিগুলো ফিল্টার করুন
        var entries = context.ChangeTracker
            .Entries()
            .Where(e => e.State == EntityState.Added)
            .ToList();

        foreach (var entry in entries)
        {
            // ১. Merchant Owned Entity হ্যান্ডেলিং
            if (entry.Entity is IMerchantOwnedEntity merchantEntity)
            {
                var merchantId = _currentUserService.MerchantProfileId;

                if (merchantId == null || merchantId == Guid.Empty)
                {
                    throw new UnauthorizedAccessException(
                        "[Security] MerchantProfileId claim missing or invalid.");
                }

                merchantEntity.MerchantProfileId = merchantId.Value;
            }

            // ২. Tenant Owned Entity হ্যান্ডেলিং
            if (entry.Entity is ITenantOwnedEntity tenantEntity)
            {
                var tenantId = _currentTenantService.TenantId;

                if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
                {
                    throw new UnauthorizedAccessException(
                        "[Security] TenantId not resolved. Ensure middleware ran correctly.");
                }

                tenantEntity.TenantId = tenantId.Value;
            }
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}