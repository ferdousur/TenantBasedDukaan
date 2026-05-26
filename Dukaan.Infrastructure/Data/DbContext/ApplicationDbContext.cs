using System.Reflection;
using Dukaan.Application.Interfaces;
using Dukaan.Domain.Entities;
using Dukaan.Domain.Interfaces;
using Dukaan.Infrastructure.Data.Interceptors;
using Dukaan.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Dukaan.Infrastructure.Data.DbContext;


public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    private readonly IdInterceptor _merchantIdInterceptor;
    private readonly ICurrentTenantService _currentTenantId;
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,  
        IdInterceptor merchantIdInterceptor, ICurrentTenantService CurrentTenant) : base(options)
    {
        _merchantIdInterceptor = merchantIdInterceptor;
        _currentTenantId=CurrentTenant;
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Interceptor register
        optionsBuilder.AddInterceptors(_merchantIdInterceptor);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
 
        builder.Entity<ApplicationUser>()
            .ToTable("DukaanUser");
            

        builder.Entity<MerchantProfile>()
                .HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<MerchantProfile>(m => m.ApplicationUserId);

        
        builder.Entity<Tenant>()
            .HasOne<MerchantProfile>()
            .WithMany(m => m.Tenants)
            .HasForeignKey(f=> f.MerchantProfileId)
            .OnDelete(DeleteBehavior.Restrict); 


        builder.Entity<Tenant>()
            .HasOne(t => t.MerchantProfile)
            .WithMany(m => m.Tenants)         
            .HasForeignKey(f => f.MerchantProfileId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.Entity<Tenant>()
        .HasIndex(n=> n.StoreName).IsUnique(); 

        //composite key 
        builder.Entity<ProductCategory>()
            .HasKey(cp=> new {cp.CategoryId, cp.ProductId}); 

        //Many ProductCategory to One Category
        builder.Entity<ProductCategory>()
            .HasOne(cp=> cp.Category)
            .WithMany(c=> c.ProductCategories)
            .HasForeignKey(cp=>cp.CategoryId)
            .OnDelete(DeleteBehavior.Restrict); 

        //Many ProductCategory to One Product
        builder.Entity<ProductCategory>()
            .HasOne(cp=> cp.Product)
            .WithMany(p=> p.ProductCategories)
            .HasForeignKey(cp=> cp.ProductId)
            .OnDelete(DeleteBehavior.Restrict); 


        //Global Query for TenantIdBasedCategory
        builder.Entity<Category>()
            .HasQueryFilter(c=> c.TenantId==_currentTenantId.GetCurrentTenantId()); 

        // ১. গ্লোবাল মেথড রিফ্লেকশন দিয়ে বের করা
        var method = typeof(ApplicationDbContext)
            .GetMethod(nameof(SetQueryFilter), BindingFlags.NonPublic | BindingFlags.Instance);

        // ২. ডেটাবেজের সব এনটিটি লুপ করা
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            // ভুল সংশোধন: ICurrentTenantService এর বদলে ITenantOwnedEntity চেক হবে
            if (!typeof(ITenantOwnedEntity).IsAssignableFrom(entityType.ClrType)) continue;

            // ৩. স্পেশাল কেস: MerchantProfile (যার হয়তো মেনি-টু-মেনি রিলেশন আছে)
            if (entityType.ClrType == typeof(MerchantProfile))
            {
                builder.Entity<MerchantProfile>()
                    .HasQueryFilter(u => _currentTenantId.GetCurrentTenantId() == null || 
                                        u.Tenants.Any(t => t.Id == _currentTenantId.GetCurrentTenantId()));                       
            }
            else
            {
                // ৪. বাকি সব সাধারণ টিন্যান্ট এনটিটির জন্য জেনেরিক ফিল্টার অটো-অ্যাসাইন হবে
                method!.MakeGenericMethod(entityType.ClrType).Invoke(this, new object[] { builder });
            }
        }

    }

    
     //Generic Global Query 
    private void SetQueryFilter<T>(ModelBuilder builder) where T: class, ITenantOwnedEntity
    {
        builder.Entity<T>().HasQueryFilter(e=> e.TenantId==_currentTenantId.GetCurrentTenantId());
    }
    
    public DbSet<MerchantProfile> MerchantProfiles { get; set; }
    public DbSet<ApplicationUser> ApplicationUsers { get; set; }
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductCategory> ProductCategories { get; set; }
}