using System.ComponentModel.DataAnnotations;

namespace LisBackend.Models.DTOs.UserMaster;

/// <summary>
/// JSON body for <c>QUERY /api/Admin/searchUserMaster</c>. Every filter is optional.
/// name, userName, contact, email, address = contains match; gender, isActive, loginType = exact.
/// fromDate/toDate (yyyy-MM-dd) filter on createdOn, both days included.
/// </summary>
public class SearchUserMasterQueryDto : IValidatableObject
{
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }

    [MaxLength(100, ErrorMessage = "name can be at most 100 characters.")]
    public string? Name { get; set; }

    [MaxLength(50, ErrorMessage = "userName can be at most 50 characters.")]
    public string? UserName { get; set; }

    [MaxLength(10, ErrorMessage = "gender can be at most 10 characters.")]
    public string? Gender { get; set; }

    [MaxLength(10, ErrorMessage = "contact can be at most 10 characters.")]
    public string? Contact { get; set; }

    [MaxLength(150, ErrorMessage = "email can be at most 150 characters.")]
    public string? Email { get; set; }

    [MaxLength(250, ErrorMessage = "address can be at most 250 characters.")]
    public string? Address { get; set; }

    /// <summary>1 = active, 0 = inactive.</summary>
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    /// <summary>PickListMaster id (getPickListMaster?fieldName=loginType).</summary>
    public int? LoginType { get; set; }

    /// <summary>1 = multi-login allowed, 0 = single login.</summary>
    [Range(0, 1, ErrorMessage = "isMultiLogin must be 1 (allowed) or 0 (not allowed).")]
    public int? IsMultiLogin { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FromDate.HasValue && ToDate.HasValue && FromDate > ToDate)
            yield return new ValidationResult("fromDate cannot be after toDate.", ["fromDate", "toDate"]);
    }
}
