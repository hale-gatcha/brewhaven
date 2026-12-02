namespace BrewHaven.WinForms.Services;

/// <summary>The Archive page (view and restore archived records), on top of <see cref="ArchiveRepository"/>.</summary>
public sealed class ArchiveService
{
    private readonly ArchiveRepository archive = new();

    public ArchiveListResult GetArchived(ArchiveFilter filter) => archive.GetArchived(filter);
    public int CountVisible() => archive.CountVisible();
    public ArchiveDetails? GetDetails(string entityType, int entityId, int tenantId) => archive.GetDetails(entityType, entityId, tenantId);
    public string Restore(string entityType, int entityId, int tenantId) => archive.Restore(entityType, entityId, tenantId);
}
