using Dukaan.Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Dukaan.Infrastructure.Data.Seeders;

public class DataSeeder : IDataSeeder
{
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public DataSeeder(RoleManager<IdentityRole<Guid>> roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task SeedAsync()
    {
        var roles = new[] { "SuperAdmin", "MerchantAdmin", "MerchantUser", "Customer" };

        foreach (var role in roles)
        {
            var exists = await _roleManager.RoleExistsAsync(role);

            if (!exists)
                // ✅ IdentityRole<Guid> — Guid Id automatically set হবে
                await _roleManager.CreateAsync(new IdentityRole<Guid> { Name = role });
        }
    }
}