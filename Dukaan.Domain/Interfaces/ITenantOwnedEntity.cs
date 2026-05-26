namespace Dukaan.Domain.Interfaces;

public interface ITenantOwnedEntity
{
    Guid? TenantId { get; set; }
}