using System.ComponentModel.DataAnnotations;

namespace LisBackend.Models.DTOs.CenterMaster;

/// <summary>
/// JSON body for <c>QUERY /api/Admin/searchCenterMaster</c>. Every filter is optional;
/// leave it out or send null to skip it. Text filters are "contains" matches;
/// isActive and centerType are exact.
/// <code>
/// {
///   "fromDate": "2026-11-01", "toDate": "2026-11-30",
///   "centerName": "vns", "centerCode": "gwt", "isActive": 1,
///   "address": "varan", "pincode": "2210", "centerType": 1,
///   "email": "demo", "contact": "98765"
/// }
/// </code>
/// </summary>
public class SearchCenterMasterQueryDto : IValidatableObject
{
    /// <summary>Created on or after this date (yyyy-MM-dd).</summary>
    public DateOnly? FromDate { get; set; }

    /// <summary>Created on or before this date (yyyy-MM-dd), whole day included.</summary>
    public DateOnly? ToDate { get; set; }

    /// <summary>Part of the center name.</summary>
    [MaxLength(250, ErrorMessage = "centerName can be at most 250 characters.")]
    public string? CenterName { get; set; }

    /// <summary>Part of the center code.</summary>
    [MaxLength(10, ErrorMessage = "centerCode can be at most 10 characters.")]
    public string? CenterCode { get; set; }

    /// <summary>1 = active, 0 = inactive.</summary>
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    /// <summary>Part of the address.</summary>
    [MaxLength(250, ErrorMessage = "address can be at most 250 characters.")]
    public string? Address { get; set; }

    /// <summary>Part of the pincode.</summary>
    [MaxLength(10, ErrorMessage = "pincode can be at most 10 characters.")]
    public string? Pincode { get; set; }

    /// <summary>Exact center type.</summary>
    public int? CenterType { get; set; }

    /// <summary>Part of the email.</summary>
    [MaxLength(200, ErrorMessage = "email can be at most 200 characters.")]
    public string? Email { get; set; }

    /// <summary>Part of the contact number.</summary>
    [MaxLength(15, ErrorMessage = "contact can be at most 15 characters.")]
    public string? Contact { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FromDate.HasValue && ToDate.HasValue && FromDate > ToDate)
            yield return new ValidationResult("fromDate cannot be after toDate.", ["fromDate", "toDate"]);
    }
}
