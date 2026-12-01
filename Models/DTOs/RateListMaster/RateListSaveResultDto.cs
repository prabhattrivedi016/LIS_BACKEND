namespace LisBackend.Models.DTOs.RateListMaster;

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateRateListMaster (column "Result").</summary>
public enum RateListSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    InvalidCenter = -3
}

/// <summary>Row returned by dbo.usp_CreateUpdateRateListMaster: Result, RateListId.</summary>
public class RateListSaveResultDto
{
    public RateListSaveStatus Result { get; set; }
    public int RateListId { get; set; }
}
