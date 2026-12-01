using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.UserMaster;

/// <summary>Query string for <c>PATCH /api/Admin/updateUserMasterStatus</c>.</summary>
public class UserStatusUpdateDto
{
    [FromQuery(Name = "userId")]
    [Required(ErrorMessage = "userId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "userId must be a positive number.")]
    public int? UserId { get; set; }

    /// <summary>1 = activate, 0 = deactivate.</summary>
    [FromQuery(Name = "isActive")]
    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}
