using System.ComponentModel.DataAnnotations;

namespace LisBackend.Models.DTOs.UserMaster;

/// <summary>
/// JSON body for POST /api/Admin/createUpdateUserMaster.
/// userId = 0 creates a new user; userId &gt; 0 updates that user.
/// </summary>
public class CreateUpdateUserMasterDto : IValidatableObject
{
    /// <summary>0 = create a new user, otherwise the id of the user to update.</summary>
    [Required(ErrorMessage = "userId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "userId must be 0 (create) or a positive number (update).")]
    public int? UserId { get; set; }

    [Required(ErrorMessage = "name is required.")]
    [MaxLength(100, ErrorMessage = "name can be at most 100 characters.")]
    public string? Name { get; set; }

    /// <summary>Username typed on the login page. Unique, no spaces.</summary>
    [Required(ErrorMessage = "userName is required.")]
    [MaxLength(50, ErrorMessage = "userName can be at most 50 characters.")]
    [RegularExpression(@"^\S+$", ErrorMessage = "userName can't contain spaces.")]
    public string? UserName { get; set; }

    /// <summary>
    /// A value of the gender pick list (getPickListMaster?fieldName=gender: Male / Female / Other).
    /// Checked against dbo.PickListMaster by the SP, so a new gender row works without a code change.
    /// </summary>
    [Required(ErrorMessage = "gender is required.")]
    [MaxLength(10, ErrorMessage = "gender can be at most 10 characters.")]
    public string? Gender { get; set; }

    /// <summary>Date of birth (yyyy-MM-dd), optional, not in the future.</summary>
    public DateOnly? Dob { get; set; }

    [RegularExpression(@"^\d{10}$", ErrorMessage = "contact must be a 10 digit number.")]
    public string? Contact { get; set; }

    [EmailAddress(ErrorMessage = "email is not a valid email address.")]
    [MaxLength(150, ErrorMessage = "email can be at most 150 characters.")]
    public string? Email { get; set; }

    [MaxLength(250, ErrorMessage = "address can be at most 250 characters.")]
    public string? Address { get; set; }

    /// <summary>1 = active, 0 = inactive.</summary>
    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    /// <summary>
    /// 1 = user can be logged in on several devices at once, 0 = single login.
    /// Optional: left out on create = 0, left out on update = keep the current value.
    /// </summary>
    [Range(0, 1, ErrorMessage = "isMultiLogin must be 1 (allowed) or 0 (not allowed).")]
    public int? IsMultiLogin { get; set; }

    /// <summary>
    /// Centers the user can log in to, as comma separated center ids: "1,2,3".
    /// Empty / null = no center.
    /// </summary>
    [MaxLength(200, ErrorMessage = "activeInCenters can be at most 200 characters.")]
    [RegularExpression(@"^\s*(\d{1,9}\s*(,\s*\d{1,9}\s*)*)?$", ErrorMessage = "activeInCenters must be comma separated center ids, e.g. \"1,2,3\".")]
    public string? ActiveInCenters { get; set; }

    /// <summary>PickListMaster id of the login type (getPickListMaster?fieldName=loginType).</summary>
    [Required(ErrorMessage = "loginType is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "loginType must be a positive number.")]
    public int? LoginType { get; set; }

    /// <summary>Required when creating. On update, leave empty to keep the current password.</summary>
    [MaxLength(50, ErrorMessage = "password can be at most 50 characters.")]
    public string? Password { get; set; }

    /// <summary>Optional. On update, leave empty to keep the current one.</summary>
    [MaxLength(50, ErrorMessage = "profilePassword can be at most 50 characters.")]
    public string? ProfilePassword { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Dob.HasValue && Dob.Value > DateOnly.FromDateTime(DateTime.Today))
            yield return new ValidationResult("dob can't be in the future.", [nameof(Dob)]);

        if (UserId == 0 && string.IsNullOrEmpty(Password))
            yield return new ValidationResult("password is required when creating a user.", [nameof(Password)]);

        if (!string.IsNullOrEmpty(Password) && Password.Length < 6)
            yield return new ValidationResult("password must be at least 6 characters.", [nameof(Password)]);
    }
}
