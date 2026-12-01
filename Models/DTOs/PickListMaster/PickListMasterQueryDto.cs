using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.PickListMaster;

/// <summary>
/// Query-string input for GET /api/Home/getPickListMaster.
/// Example: /api/Home/getPickListMaster?fieldName=centerType
/// </summary>
public class PickListMasterQueryDto
{
    /// <summary>Pick list name (PickListMaster.name), e.g. centerType, loginType.</summary>
    [FromQuery(Name = "fieldName")]
    [Required(ErrorMessage = "fieldName is required.")]
    [MaxLength(100, ErrorMessage = "fieldName can be at most 100 characters.")]
    public string? FieldName { get; set; }
}
