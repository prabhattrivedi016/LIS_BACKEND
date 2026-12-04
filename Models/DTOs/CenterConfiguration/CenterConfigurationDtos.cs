using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.CenterConfiguration;

/// <summary>Query string of GET /api/Admin/getCenterConfiguration.</summary>
public class CenterConfigurationQueryDto
{
    [FromQuery(Name = "centerId")]
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }
}

/// <summary>One weekday of a center's working hours (dayOfWeek 1 = Monday ... 7 = Sunday; times "HH:mm").</summary>
public class WorkingHourDto
{
    [Range(1, 7, ErrorMessage = "dayOfWeek must be 1 (Monday) to 7 (Sunday).")]
    public int DayOfWeek { get; set; }
    [Range(0, 1)] public int IsOpen { get; set; }
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "openTime must be HH:mm.")]
    public string? OpenTime { get; set; }
    [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "closeTime must be HH:mm.")]
    public string? CloseTime { get; set; }
}

/// <summary>
/// A center's configuration (dbo.CenterConfigurationMaster + dbo.CenterWorkingHourMaster): the settings that
/// Center Settings does not keep. Flags are 1 / 0. Used for GET (data) and POST (body).
/// </summary>
public class CenterConfigurationDto : IValidatableObject
{
    [Required, Range(1, int.MaxValue, ErrorMessage = "centerId is required.")]
    public int? CenterId { get; set; }

    [RegularExpression(@"^(\d{2}[A-Za-z]{5}\d{4}[A-Za-z][A-Za-z\d]Z[A-Za-z\d])?$", ErrorMessage = "gstin must be a valid 15 character GSTIN.")]
    public string? Gstin { get; set; }

    [Range(0, 100, ErrorMessage = "maxDiscountPercent must be 0-100.")]
    public decimal MaxDiscountPercent { get; set; }

    [Range(0, 1)] public int IsRoundOffBills { get; set; }
    [Range(0, 1)] public int IsAllowBackDateBooking { get; set; }
    [Range(0, 1)] public int IsAllowHomeCollection { get; set; }
    [Range(0, 1)] public int IsWhatsappAllow { get; set; }
    [Range(0, 1)] public int IsAutoSendReport { get; set; }
    [Range(0, 1)] public int IsCriticalValueAlert { get; set; }

    [RegularExpression(@"^(\d{10})?$", ErrorMessage = "alertMobile must be 10 digits.")]
    public string? AlertMobile { get; set; }

    [Range(0, 1)] public int IsPrintLetterhead { get; set; }
    [Range(0, 1)] public int IsPrintNablLogo { get; set; }
    [Range(0, 1)] public int IsPrintDoctorSignature { get; set; }
    [Range(0, 1)] public int IsPrintQrCode { get; set; }

    [MaxLength(40, ErrorMessage = "reportWatermark can be at most 40 characters.")]
    public string? ReportWatermark { get; set; }

    [MaxLength(500, ErrorMessage = "reportFooterNote can be at most 500 characters.")]
    public string? ReportFooterNote { get; set; }

    /// <summary>Monday first; GET returns what is saved (empty when nothing is), POST replaces the days sent.</summary>
    public List<WorkingHourDto> WorkingHours { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IsCriticalValueAlert == 1 && string.IsNullOrWhiteSpace(AlertMobile))
            yield return new ValidationResult("alertMobile is required for critical value alerts.", [nameof(AlertMobile)]);
        if (WorkingHours.GroupBy(w => w.DayOfWeek).Any(g => g.Count() > 1))
            yield return new ValidationResult("workingHours has a repeated day.", [nameof(WorkingHours)]);
        foreach (var day in WorkingHours.Where(w => w.IsOpen == 1))
            if (string.IsNullOrEmpty(day.OpenTime) || string.IsNullOrEmpty(day.CloseTime)
                || string.CompareOrdinal(day.CloseTime, day.OpenTime) <= 0)
                yield return new ValidationResult(
                    $"Day {day.DayOfWeek}: closing time must be after opening time.", [nameof(WorkingHours)]);
    }
}

/// <summary>JSON body for POST /api/Admin/saveCenterUserMapping: the users who can log in to the center.</summary>
public class SaveCenterUserMappingDto
{
    [Required, Range(1, int.MaxValue, ErrorMessage = "centerId is required.")]
    public int? CenterId { get; set; }

    /// <summary>The center's users after the save (empty = none).</summary>
    [Required(ErrorMessage = "userIds is required (an empty list unmaps everyone).")]
    public List<int>? UserIds { get; set; }
}
