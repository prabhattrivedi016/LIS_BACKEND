namespace LisBackend.Models.DTOs.PickListMaster;

/// <summary>Row returned by dbo.usp_GetPickListMaster (columns: id, name, value).</summary>
public class PickListMasterDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public Guid UniqueId { get; set; }
}
