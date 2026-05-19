using Npgsql;
using System.Text;
using Dukaan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Dukaan.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using Dukaan.Infrastructure.Services;
using Dukaan.Infrastructure.Identity;
using Microsoft.IdentityModel.Tokens;
using Dukaan.Infrastructure.Data.Seeders;
using Dukaan.Infrastructure.Data.Services;
using Dukaan.Infrastructure.Data.DbContext;
using Dukaan.Infrastructure.Data.Repository;
using Dukaan.Infrastructure.Data.Interceptors;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Dukaan.Host.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(new NpgsqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));
});

builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme=JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme=JwtBearerDefaults.AuthenticationScheme; 
}).AddJwtBearer(options=>
{
    options.TokenValidationParameters= new TokenValidationParameters
    {
         ValidateIssuerSigningKey=true, 
         ValidateIssuer= false, 
         ValidateAudience=false, 
         IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes("MySuperSecretKey-MySuperSecretKey-MySuperSecretKey-MySuperSecretKey-MySuperSecretKey-"))
    };
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IUserService, UserService>(); 
builder.Services.AddScoped<IAuthService, AuthService>(); 
builder.Services.AddScoped<IDataSeeder, DataSeeder>(); 
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<ICurrentTenantService, CurrentTenantService>();
builder.Services.AddScoped<IRepository<Tenant>, TenantRepository>();
builder.Services.AddScoped<IRepository<Product>, ProductRepository>();

builder.Services.AddScoped<ITenantService,TenantService>();
builder.Services.AddScoped<IProductService,ProductService>();
builder.Services.AddScoped<IdInterceptor>();

var app = builder.Build();

app.UseAuthentication();

app.UseAuthorization(); 

app.UseMiddleware<TenantResolutionMiddleware>(); 

using (var scope =app.Services.CreateAsyncScope())
{
    var seeder= scope.ServiceProvider.GetRequiredService<IDataSeeder>();
    await seeder.SeedAsync(); 
}


app.MapControllers(); 
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();

