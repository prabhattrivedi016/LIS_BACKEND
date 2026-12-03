using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.PanelMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getPanelMaster.
/// Every filter is optional; leave them out to get every panel.
/// Example: /api/Admin/getPanelMaster?centerId=1&amp;isActive=1
/// </summary>
public class PanelMasterQueryDto
{
    [FromQuery(Name = "panelId")]
    [Range(1, int.MaxValue, ErrorMessage = "panelId must be a positive number.")]
    public int? PanelId { get; set; }

    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active panels only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetPanelMaster (Dapper maps columns by name).</summary>
public class PanelMasterDto
{
    public int PanelId { get; set; }
    public int CenterId { get; set; }
    public string? PanelName { get; set; }
    public string? PanelCode { get; set; }
    public int RateListId { get; set; }
    public string? RateListName { get; set; }
    /// <summary>dbo.PaymentModeMaster ids, comma separated, e.g. "1,2,3".</summary>
    public string? AllowedPaymentModes { get; set; }
    /// <summary>dbo.CenterMaster ids, comma separated, e.g. "1,2".</summary>
    public string? ActiveInCenters { get; set; }
    /// <summary>1 = active, 0 = inactive.</summary>
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdatePanelMaster.
/// panelId = 0 creates a new panel; panelId &gt; 0 updates that panel.
/// </summary>
public class CreateUpdatePanelMasterDto : IValidatableObject
{
    private const string IdList = @"^\s*(\d{1,9}\s*(,\s*\d{1,9}\s*)*)?$";

    [Required(ErrorMessage = "panelId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "panelId must be 0 (create) or a positive number (update).")]
    public int? PanelId { get; set; }

    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [Required(ErrorMessage = "panelName is required.")]
    [MaxLength(100, ErrorMessage = "panelName can be at most 100 characters.")]
    public string? PanelName { get; set; }

    [Required(ErrorMessage = "panelCode is required.")]
    [MaxLength(20, ErrorMessage = "panelCode can be at most 20 characters.")]
    [RegularExpression(@"^[A-Za-z0-9_-]*$", ErrorMessage = "panelCode can have letters, numbers, - or _ only.")]
    public string? PanelCode { get; set; }

    /// <summary>dbo.RateListMaster.rateListId: an active rate list of the same center (options from getRateListDropdown).</summary>
    [Required(ErrorMessage = "rateListId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "rateListId must be a positive number.")]
    public int? RateListId { get; set; }

    /// <summary>Payment mode ids, comma separated, e.g. "1,2,3" (empty = none).</summary>
    [MaxLength(500, ErrorMessage = "allowedPaymentModes can be at most 500 characters.")]
    [RegularExpression(IdList, ErrorMessage = "allowedPaymentModes must be comma separated payment mode ids, e.g. \"1,2,3\".")]
    public string? AllowedPaymentModes { get; set; }

    /// <summary>Center ids the panel is active in, comma separated, e.g. "1,2" (empty = none).</summary>
    [MaxLength(1000, ErrorMessage = "activeInCenters can be at most 1000 characters.")]
    [RegularExpression(IdList, ErrorMessage = "activeInCenters must be comma separated center ids, e.g. \"1,2\".")]
    public string? ActiveInCenters { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // [Required] lets "   " through; a value of only spaces is still empty.
        if (PanelName is not null && string.IsNullOrWhiteSpace(PanelName))
            yield return new ValidationResult("panelName is required.", ["panelName"]);
        if (PanelCode is not null && string.IsNullOrWhiteSpace(PanelCode))
            yield return new ValidationResult("panelCode is required.", ["panelCode"]);
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdatePanelMaster (column "Result").</summary>
public enum PanelSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    InvalidCenter = -3,
    DuplicateCode = -4,
    InvalidRateList = -5,
    UnknownPaymentMode = -6,
    UnknownActiveCenter = -7
}

/// <summary>Row returned by dbo.usp_CreateUpdatePanelMaster: Result, PanelId.</summary>
public class PanelSaveResultDto
{
    public PanelSaveStatus Result { get; set; }
    public int PanelId { get; set; }
}
