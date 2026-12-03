using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.SalesMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getSalesMaster.
/// Every filter is optional; leave them out to get every sales person.
/// Example: /api/Admin/getSalesMaster?centerId=1&amp;isActive=1
/// </summary>
public class SalesMasterQueryDto
{
    [FromQuery(Name = "salesId")]
    [Range(1, int.MaxValue, ErrorMessage = "salesId must be a positive number.")]
    public int? SalesId { get; set; }

    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active sales persons only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetSalesMaster (Dapper maps columns by name).</summary>
public class SalesMasterDto
{
    public int SalesId { get; set; }
    public int CenterId { get; set; }
    public string? SalesCode { get; set; }
    public string? SalesName { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    /// <summary>1 = verified by OTP, 0 = not verified.</summary>
    public int IsMobileVerified { get; set; }
    public int IsEmailVerified { get; set; }
    /// <summary>1 = active, 0 = inactive.</summary>
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateSalesMaster.
/// salesId = 0 creates a new sales person; salesId &gt; 0 updates that sales person.
/// </summary>
public class CreateUpdateSalesMasterDto : IValidatableObject
{
    [Required(ErrorMessage = "salesId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "salesId must be 0 (create) or a positive number (update).")]
    public int? SalesId { get; set; }

    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [Required(ErrorMessage = "salesCode is required.")]
    [MaxLength(20, ErrorMessage = "salesCode can be at most 20 characters.")]
    public string? SalesCode { get; set; }

    [Required(ErrorMessage = "salesName is required.")]
    [MaxLength(100, ErrorMessage = "salesName can be at most 100 characters.")]
    public string? SalesName { get; set; }

    /// <summary>Empty or a 10 digit Indian mobile number.</summary>
    [RegularExpression(@"^([6-9]\d{9})?$", ErrorMessage = "mobile must be empty or a valid 10 digit mobile number.")]
    public string? Mobile { get; set; }

    [MaxLength(100, ErrorMessage = "email can be at most 100 characters.")]
    public string? Email { get; set; }

    /// <summary>1 = verified by OTP, 0 = not verified (saved as 0 when mobile is empty).</summary>
    [Required(ErrorMessage = "isMobileVerified is required.")]
    [Range(0, 1, ErrorMessage = "isMobileVerified must be 1 or 0.")]
    public int? IsMobileVerified { get; set; }

    /// <summary>1 = verified by OTP, 0 = not verified (saved as 0 when email is empty).</summary>
    [Required(ErrorMessage = "isEmailVerified is required.")]
    [Range(0, 1, ErrorMessage = "isEmailVerified must be 1 or 0.")]
    public int? IsEmailVerified { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    private static readonly Regex EmailPattern = new(@"^[^\s@]+@[^\s@]+\.[^\s@]{2,}$");

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // [Required] lets "   " through; a value of only spaces is still empty.
        if (SalesCode is not null && string.IsNullOrWhiteSpace(SalesCode))
            yield return new ValidationResult("salesCode is required.", ["salesCode"]);
        if (SalesName is not null && string.IsNullOrWhiteSpace(SalesName))
            yield return new ValidationResult("salesName is required.", ["salesName"]);
        if (!string.IsNullOrWhiteSpace(Email) && !EmailPattern.IsMatch(Email.Trim()))
            yield return new ValidationResult("email must be empty or a valid email address.", ["email"]);
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateSalesMaster (column "Result").</summary>
public enum SalesSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateCode = -2,
    InvalidCenter = -3
}

/// <summary>Row returned by dbo.usp_CreateUpdateSalesMaster: Result, SalesId.</summary>
public class SalesSaveResultDto
{
    public SalesSaveStatus Result { get; set; }
    public int SalesId { get; set; }
}
