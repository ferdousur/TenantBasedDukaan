namespace Dukaan.Application.Interfaces;

public interface ICurrentTenantService
{
    Guid? TenantId { get; }
    public Guid? GetCurrentTenantId();
}