using System.ComponentModel.DataAnnotations;

namespace LisBackend.Models.DTOs.Login;

/// <summary>JSON body for POST /api/User/getLoginBranches (step 1: user name + password).</summary>
public class LoginCredentialsDto
{
    [Required(ErrorMessage = "userName is required.")]
    [MaxLength(50, ErrorMessage = "userName can be at most 50 characters.")]
    public string? UserName { get; set; }

    [Required(ErrorMessage = "password is required.")]
    [MaxLength(100, ErrorMessage = "password can be at most 100 characters.")]
    public string? Password { get; set; }
}

/// <summary>JSON body for POST /api/User/sendLoginOtp (withOTP users, after picking a branch).</summary>
public class SendLoginOtpRequestDto : LoginCredentialsDto
{
    /// <summary>The branch (center) chosen from getLoginBranches.</summary>
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }
}

/// <summary>
/// JSON body for POST /api/User/userLogin (final step).
/// otp: required when the user's loginType is withOTP.
/// isMultiLogin = 0 users: the other live sessions are always logged out first (no flag needed).
/// latitude / longitude / location: from the browser (location = address from Google / OpenStreetMap),
/// stored in LoginHistoryMaster.
/// </summary>
public class LoginRequestDto : SendLoginOtpRequestDto
{
    [RegularExpression(@"^\d{6}$", ErrorMessage = "otp must be 6 digits.")]
    public string? Otp { get; set; }

    [Range(-90, 90, ErrorMessage = "latitude must be between -90 and 90.")]
    public decimal? Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "longitude must be between -180 and 180.")]
    public decimal? Longitude { get; set; }

    [MaxLength(500, ErrorMessage = "location can be at most 500 characters.")]
    public string? Location { get; set; }
}

/// <summary>JSON body for POST /api/User/refreshToken.</summary>
public class RefreshTokenRequestDto
{
    [Required(ErrorMessage = "sessionId is required.")]
    public Guid? SessionId { get; set; }

    [Required(ErrorMessage = "refreshToken is required.")]
    [MaxLength(200, ErrorMessage = "refreshToken can be at most 200 characters.")]
    public string? RefreshToken { get; set; }
}
