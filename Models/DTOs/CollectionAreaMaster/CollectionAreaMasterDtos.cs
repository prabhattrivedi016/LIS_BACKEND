using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.CollectionAreaMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getCollectionAreaMaster. Every filter is optional.
/// centerId = that center's areas.
/// </summary>
public class CollectionAreaQueryDto
{
    [FromQuery(Name = "areaId")]
    [Range(1, int.MaxValue, ErrorMessage = "areaId must be a positive number.")]
    public int? AreaId { get; set; }

    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetCollectionAreaMaster.</summary>
public class CollectionAreaDto
{
    public int AreaId { get; set; }
    public int CenterId { get; set; }
    public string? Pincode { get; set; }
    public string? AreaName { get; set; }
    public int? SlotId { get; set; }
    /// <summary>"HH:mm" of the slot (null = no slot).</summary>
    public string? SlotStart { get; set; }
    public string? SlotEnd { get; set; }
    public int? MaxBookingsPerSlot { get; set; }
    /// <summary>Rupees.</summary>
    public decimal? HomeVisitCharge { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateCollectionArea.
/// areaId = 0 creates an area; areaId &gt; 0 updates that area.
/// </summary>
public class CreateUpdateCollectionAreaDto : IValidatableObject
{
    [Required(ErrorMessage = "areaId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "areaId must be 0 (create) or a positive number (update).")]
    public int? AreaId { get; set; }

    /// <summary>The center the area belongs to.</summary>
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [Required(ErrorMessage = "pincode is required.")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "pincode must be a 6 digit number.")]
    public string? Pincode { get; set; }

    /// <summary>pincode + areaName are unique within the center.</summary>
    [Required(ErrorMessage = "areaName is required.")]
    [MaxLength(100, ErrorMessage = "areaName can be at most 100 characters.")]
    public string? AreaName { get; set; }

    /// <summary>One of the center's slots (getCollectionSlotMaster?centerId=); null = no slot.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "slotId must be a positive number.")]
    public int? SlotId { get; set; }

    [Range(1, 99, ErrorMessage = "maxBookingsPerSlot must be between 1 and 99.")]
    public int? MaxBookingsPerSlot { get; set; }

    /// <summary>Rupees (optional).</summary>
    [Range(0, 999999, ErrorMessage = "homeVisitCharge must be between 0 and 999999.")]
    public decimal? HomeVisitCharge { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // [Required] lets "   " through; a value of only spaces is still empty.
        if (AreaName is not null && string.IsNullOrWhiteSpace(AreaName))
            yield return new ValidationResult("areaName is required.", [nameof(AreaName)]);
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateCollectionAreaMaster (column "Result").</summary>
public enum CollectionAreaSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateArea = -2,
    InvalidCenter = -3,
    InvalidSlot = -4
}

/// <summary>Row returned by dbo.usp_CreateUpdateCollectionAreaMaster: Result, AreaId.</summary>
public class CollectionAreaSaveResultDto
{
    public CollectionAreaSaveStatus Result { get; set; }
    public int AreaId { get; set; }
}

/// <summary>Query-string filters for GET /api/Admin/getCollectionSlotMaster (all optional).</summary>
public class CollectionSlotQueryDto
{
    [FromQuery(Name = "slotId")]
    [Range(1, int.MaxValue, ErrorMessage = "slotId must be a positive number.")]
    public int? SlotId { get; set; }

    /// <summary>That center's slots.</summary>
    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetCollectionSlotMaster (times as "HH:mm").</summary>
public class CollectionSlotDto
{
    public int SlotId { get; set; }
    public int CenterId { get; set; }
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateCollectionSlot.
/// slotId = 0 creates; &gt; 0 updates (the slot keeps its center). Times are "HH:mm" (24 h).
/// </summary>
public class CreateUpdateCollectionSlotDto
{
    [Required(ErrorMessage = "slotId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "slotId must be 0 (create) or a positive number (update).")]
    public int? SlotId { get; set; }

    /// <summary>The center the slot belongs to.</summary>
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [Required(ErrorMessage = "startTime is required.")]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "startTime must be HH:mm (24 h), e.g. \"07:00\".")]
    public string? StartTime { get; set; }

    [Required(ErrorMessage = "endTime is required.")]
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "endTime must be HH:mm (24 h), e.g. \"08:00\".")]
    public string? EndTime { get; set; }

    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateCollectionSlotMaster (column "Result").</summary>
public enum CollectionSlotSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateTimes = -2,
    SameStartAndEnd = -3,
    InvalidCenter = -4
}

/// <summary>Row returned by dbo.usp_CreateUpdateCollectionSlotMaster: Result, SlotId.</summary>
public class CollectionSlotSaveResultDto
{
    public CollectionSlotSaveStatus Result { get; set; }
    public int SlotId { get; set; }
}
