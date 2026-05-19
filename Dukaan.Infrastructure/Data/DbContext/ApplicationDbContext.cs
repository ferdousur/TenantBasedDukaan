using Dukaan.Domain.Entities;
using Dukaan.Infrastructure.Data.Interceptors;
using Dukaan.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Dukaan.Infrastructure.Data.DbContext;


public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    private readonly IdInterceptor _merchantIdInterceptor;
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,  IdInterceptor merchantIdInterceptor) : base(options)
    {
        _merchantIdInterceptor = merchantIdInterceptor;
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Interceptor register করা হচ্ছে
        optionsBuilder.AddInterceptors(_merchantIdInterceptor);
    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
 
        builder.Entity<IdentityUser>()
            .ToTable("DukaanUser");
            
        builder.Entity<IdentityRole>()
            .ToTable("DukaanRole");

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
        
        builder.Entity<Product>()
            .HasOne(p=> p.Tenant)
            .WithMany(P=> P.Products)
            .HasForeignKey(p=> p.TenantId);
        
    }
    

    public DbSet<MerchantProfile> MerchantProfiles { get; set; }
    public DbSet<ApplicationUser> ApplicationUsers { get; set; }
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Product> Products { get; set; }
    


}