namespace SigningDoc.Domain.Common
{
    public interface ITenantProvider
    {
        string? GetTenantId();
    }
}
