namespace LisBackend.Models.DTOs.RateListMaster;

/// <summary>
/// One option of the rate list dropdown (result of dbo.usp_GetRateListDropdown):
/// an active rate list of the logged-in branch.
/// </summary>
public class RateListDropdownDto
{
    public int RateListId { get; set; }
    public string? RateListName { get; set; }
}
