using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Dukaan.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Dukaan.Application.Interfaces;
using System.Security.Claims;
using System.Text;
using Dukaan.Application.Dtos;
using Dukaan.Domain.Entities;
using Dukaan.Infrastructure.Data.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Dukaan.Infrastructure.Data.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager; 
    private readonly SignInManager<ApplicationUser> _signInManager; 

    public UserService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager ,ApplicationDbContext context )
    {
        _userManager=userManager;
        _signInManager=signInManager;
        _context=context;
    }


    public async Task<string> MerchantLoginAsync(LoginAppUserDto dto)
    {
        var user=await _userManager.FindByEmailAsync(dto.Email); 
        if(user==null)
        {
             throw new Exception ("User Not Found");
        }
        var IsValidUser= await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
        if(!IsValidUser.Succeeded)
        {
            throw new Exception("Invalid Credential");
        }
        var roles= await _userManager.GetRolesAsync(user); 
        var role=roles.FirstOrDefault() ?? "user"; 

        var token= await JwtGenerator(user, role); 

        return token; 
    }

    public async Task<string> MerchantRegisterAsync(RegisterAppUserDto dto)
    {

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var appUser = new ApplicationUser
            {
                UserName = dto.Email,
                FirstName = dto.FirstName, 
                LastName = dto.LastName, 
                Email = dto.Email, 
                Address = dto.Address, 
                PhoneNumber = dto.Phone
            }; 


            var result = await _userManager.CreateAsync(appUser, dto.Password);
            if (!result.Succeeded)
            {
                var error = result.Errors.FirstOrDefault()?.Description ?? "Registration Failed";
                throw new Exception(error);
            }

            var roleResult = await _userManager.AddToRoleAsync(appUser, "MerchantAdmin");
            if (!roleResult.Succeeded)
            {
                throw new Exception("Failed to assign role to the merchant.");
            }

 
            var merchantProfile = new MerchantProfile
            {
                Id = Guid.NewGuid(), 
                FirstName = appUser.FirstName, 
                LastName = appUser.LastName, 
                ApplicationUserId = appUser.Id, 
                Address = appUser.Address, 
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            
            await _context.MerchantProfiles.AddAsync(merchantProfile); 
            await _context.SaveChangesAsync(); 

     
            await transaction.CommitAsync();

    
            var token = await JwtGenerator(appUser, "MerchantAdmin");
            return token;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<string>  JwtGenerator(ApplicationUser user, string role)
    {

        var secretkey="MySuperSecretKey-MySuperSecretKey-MySuperSecretKey-MySuperSecretKey-MySuperSecretKey-";
        var byteKey= Encoding.UTF8.GetBytes(secretkey); 
        var key= new SymmetricSecurityKey(byteKey);
        var credential= new SigningCredentials(key, SecurityAlgorithms.HmacSha256); 

        var merchantProfile =await _context.MerchantProfiles.FirstOrDefaultAsync(m => m.ApplicationUserId == user.Id);
        var claims= new Claim[]
        {
            new Claim("UserId", user.Id.ToString()),
            new Claim("Email", user.Email), 
            new Claim("UserRole", role),
            new Claim("MerchantProfileId", merchantProfile!.Id.ToString())
        };

        var descriptor= new SecurityTokenDescriptor
        {
            SigningCredentials= credential, 
            Expires=DateTime.UtcNow.AddHours(1), 
            Subject= new ClaimsIdentity(claims)
        };

        var handler= new JwtSecurityTokenHandler(); 
        var token=  handler.CreateToken(descriptor); 
        return  handler.WriteToken(token); 
    }
}