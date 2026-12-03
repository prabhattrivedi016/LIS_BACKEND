using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.CenterSettingsMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getCenterSetting.
/// Every filter is optional; leave them out to get every center's settings.
/// Example: /api/Admin/getCenterSetting?centerId=1
/// </summary>
public class CenterSettingsMasterQueryDto
{
    [FromQuery(Name = "centerSettingId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerSettingId must be a positive number.")]
    public int? CenterSettingId { get; set; }

    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }
}

/// <summary>Row of dbo.usp_GetCenterSettingsMaster (Dapper maps columns by name).</summary>
public class CenterSettingsMasterDto
{
    public int CenterSettingId { get; set; }
    public int CenterId { get; set; }
    /// <summary>dbo.PanelMaster.panelId; RateType = that panel's name.</summary>
    public int RateTypeId { get; set; }
    public string? RateType { get; set; }
    public string? OwnerName { get; set; }
    public string? PanNo { get; set; }
    /// <summary>1 = the PAN was verified before saving, 0 = not.</summary>
    public int IsPanVerified { get; set; }
    public int? SalesExecutiveId { get; set; }
    public string? SalesName { get; set; }
    /// <summary>dbo.PickListMaster id of the settlementType list; SettlementTypeName = its text.</summary>
    public int SettlementTypeId { get; set; }
    public string? SettlementTypeName { get; set; }
    public decimal SecurityAmt { get; set; }
    public decimal CreditLimit { get; set; }
    public decimal LowBalanceAlert { get; set; }
    /// <summary>Base64 data URL of the deal document ("data:&lt;type&gt;;base64,...").</summary>
    public string? DealDocument { get; set; }
    public string? DealDocumentName { get; set; }
    public int UhidSequenceId { get; set; }
    public string? UhidSequence { get; set; }
    public int BillSequenceId { get; set; }
    public string? BillSequence { get; set; }
    public int ReceiptSequenceId { get; set; }
    public string? ReceiptSequence { get; set; }
    public int IsPrePrintedBarcode { get; set; }
    public int IsDueReport { get; set; }
    public int IsReportLock { get; set; }
    public int IsBookingLock { get; set; }
    public int IsSmsAllow { get; set; }
    public int IsEmailAllow { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateCenterSetting.
/// One settings row per center: the center's row is created the first time, updated after that.
/// </summary>
public class CreateUpdateCenterSettingsMasterDto : IValidatableObject
{
    /// <summary>About 10 MB of file once base64 encoded (4/3) plus the data URL prefix.</summary>
    public const int MaxDealDocumentLength = 14_000_000;

    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>dbo.PanelMaster.panelId: an active panel of the center or active in it.</summary>
    [Required(ErrorMessage = "rateTypeId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "rateTypeId must be a positive number.")]
    public int? RateTypeId { get; set; }

    [Required(ErrorMessage = "ownerName is required.")]
    [MaxLength(100, ErrorMessage = "ownerName can be at most 100 characters.")]
    public string? OwnerName { get; set; }

    /// <summary>Empty = none; otherwise ABCDE1234F (stored in upper case).</summary>
    [RegularExpression(@"^([A-Za-z]{5}[0-9]{4}[A-Za-z])?$", ErrorMessage = "panNo must look like ABCDE1234F.")]
    public string? PanNo { get; set; }

    [Range(0, 1, ErrorMessage = "isPanVerified must be 1 or 0.")]
    public int? IsPanVerified { get; set; }

    /// <summary>dbo.SalesMaster.salesId of the center; null = none.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "salesExecutiveId must be a positive number.")]
    public int? SalesExecutiveId { get; set; }

    /// <summary>dbo.PickListMaster id (getPickListMaster?fieldName=settlementType).</summary>
    [Required(ErrorMessage = "settlementTypeId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "settlementTypeId must be a positive number.")]
    public int? SettlementTypeId { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "securityAmt must be 0 or more.")]
    public decimal? SecurityAmt { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "creditLimit must be 0 or more.")]
    public decimal? CreditLimit { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "lowBalanceAlert must be 0 or more.")]
    public decimal? LowBalanceAlert { get; set; }

    /// <summary>
    /// Base64 data URL of the file ("data:application/pdf;base64,...").
    /// null = keep the saved document, "" = remove it, a value = replace it.
    /// </summary>
    [MaxLength(MaxDealDocumentLength, ErrorMessage = "dealDocument is too large (at most 10 MB).")]
    public string? DealDocument { get; set; }

    [MaxLength(255, ErrorMessage = "dealDocumentName can be at most 255 characters.")]
    public string? DealDocumentName { get; set; }

    [Required(ErrorMessage = "uhidSequenceId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "uhidSequenceId must be a positive number.")]
    public int? UhidSequenceId { get; set; }

    [Required(ErrorMessage = "billSequenceId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "billSequenceId must be a positive number.")]
    public int? BillSequenceId { get; set; }

    [Required(ErrorMessage = "receiptSequenceId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "receiptSequenceId must be a positive number.")]
    public int? ReceiptSequenceId { get; set; }

    [Range(0, 1, ErrorMessage = "isPrePrintedBarcode must be 1 or 0.")]
    public int? IsPrePrintedBarcode { get; set; }

    [Range(0, 1, ErrorMessage = "isDueReport must be 1 or 0.")]
    public int? IsDueReport { get; set; }

    [Range(0, 1, ErrorMessage = "isReportLock must be 1 or 0.")]
    public int? IsReportLock { get; set; }

    [Range(0, 1, ErrorMessage = "isBookingLock must be 1 or 0.")]
    public int? IsBookingLock { get; set; }

    [Range(0, 1, ErrorMessage = "isSmsAllow must be 1 or 0.")]
    public int? IsSmsAllow { get; set; }

    [Range(0, 1, ErrorMessage = "isEmailAllow must be 1 or 0.")]
    public int? IsEmailAllow { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // [Required] lets "   " through; a value of only spaces is still empty.
        if (OwnerName is not null && string.IsNullOrWhiteSpace(OwnerName))
            yield return new ValidationResult("ownerName is required.", ["ownerName"]);

        if (!string.IsNullOrEmpty(DealDocument))
        {
            if (!DealDocument.StartsWith("data:", StringComparison.Ordinal) ||
                !DealDocument.Contains(";base64,", StringComparison.Ordinal))
                yield return new ValidationResult(
                    "dealDocument must be a base64 data URL (data:<type>;base64,...).", ["dealDocument"]);
            if (string.IsNullOrWhiteSpace(DealDocumentName))
                yield return new ValidationResult(
                    "dealDocumentName is required with a dealDocument.", ["dealDocumentName"]);
        }
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateCenterSettingsMaster (column "Result").</summary>
public enum CenterSettingsSaveStatus
{
    Created = 1,
    Updated = 2,
    InvalidCenter = -3,
    InvalidRateType = -4,
    InvalidSalesExecutive = -5,
    InvalidSettlementType = -6,
    InvalidUhidSequence = -7,
    InvalidBillSequence = -8,
    InvalidReceiptSequence = -9
}

/// <summary>Row returned by dbo.usp_CreateUpdateCenterSettingsMaster: Result, CenterSettingId.</summary>
public class CenterSettingsSaveResultDto
{
    public CenterSettingsSaveStatus Result { get; set; }
    public int CenterSettingId { get; set; }
}
