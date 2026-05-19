
namespace Dukaan.Application.Dtos;

public class CreateTenantDto
{
    public string StoreName {get;set;}=string.Empty;
    public string Slug {get;set;}=string.Empty;
    public string Category {get;set;}=string.Empty;
    public string Country {get;set;}=string.Empty;
}
