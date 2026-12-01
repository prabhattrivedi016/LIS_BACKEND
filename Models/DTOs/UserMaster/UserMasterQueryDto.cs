using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.UserMaster;

/// <summary>Query string for <c>GET /api/Admin/getUserMaster</c>. Both filters optional.</summary>
public class UserMasterQueryDto
{
    /// <summary>Get one user by id. Leave out to get all users.</summary>
    [FromQuery(Name = "userId")]
    [Range(1, int.MaxValue, ErrorMessage = "userId must be a positive number.")]
    public int? UserId { get; set; }

    /// <summary>1 = active, 0 = inactive. Leave out for both.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}
