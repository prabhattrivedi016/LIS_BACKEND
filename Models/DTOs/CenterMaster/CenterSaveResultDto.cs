namespace LisBackend.Models.DTOs.CenterMaster;

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateCenterMaster (column "Result").</summary>
public enum CenterSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateCode = -2,
    InvalidHomeCenter = -3
}

/// <summary>Row returned by dbo.usp_CreateUpdateCenterMaster: Result, CenterId.</summary>
public class CenterSaveResultDto
{
    public CenterSaveStatus Result { get; set; }
    public int CenterId { get; set; }
}
