using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.SequenceMaster;

/// <summary>
/// Query-string filters for GET /api/Admin/getSequenceMaster.
/// Every filter is optional; leave them out to get every sequence.
/// Example: /api/Admin/getSequenceMaster?centerId=1&amp;isActive=1
/// </summary>
public class SequenceMasterQueryDto
{
    [FromQuery(Name = "sequenceId")]
    [Range(1, int.MaxValue, ErrorMessage = "sequenceId must be a positive number.")]
    public int? SequenceId { get; set; }

    [FromQuery(Name = "centerId")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    /// <summary>1 = active sequences only, 0 = inactive sequences only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetSequenceMaster (Dapper maps columns by name).</summary>
public class SequenceMasterDto
{
    public int SequenceId { get; set; }
    public int CenterId { get; set; }
    public string? Name { get; set; }
    public string? Prefix { get; set; }
    public string? FirstSeparator { get; set; }
    /// <summary>0 = none, 1 = YYYY (2027), 2 = YY-YY (26-27).</summary>
    public int FyFormatId { get; set; }
    public string? FyFormat { get; set; }
    public string? SecondSeparator { get; set; }
    public int Length { get; set; }
    public string? Preview { get; set; }
    /// <summary>1 = active, 0 = inactive.</summary>
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>
/// JSON body for POST /api/Admin/createUpdateSequenceMaster.
/// sequenceId = 0 creates a new sequence; sequenceId &gt; 0 updates that sequence.
/// </summary>
public class CreateUpdateSequenceMasterDto : IValidatableObject
{
    [Required(ErrorMessage = "sequenceId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "sequenceId must be 0 (create) or a positive number (update).")]
    public int? SequenceId { get; set; }

    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }

    [Required(ErrorMessage = "name is required.")]
    [MaxLength(50, ErrorMessage = "name can be at most 50 characters.")]
    public string? Name { get; set; }

    [MaxLength(10, ErrorMessage = "prefix can be at most 10 characters.")]
    public string? Prefix { get; set; }

    /// <summary>"/", "-" or "" (none).</summary>
    [RegularExpression("^[/-]?$", ErrorMessage = "firstSeparator must be \"/\", \"-\" or empty.")]
    public string? FirstSeparator { get; set; }

    /// <summary>0 = none, 1 = YYYY (2027), 2 = YY-YY (26-27).</summary>
    [Required(ErrorMessage = "fyFormatId is required.")]
    [Range(0, 2, ErrorMessage = "fyFormatId must be 0 (none), 1 (year, e.g. 2027) or 2 (session, e.g. 26-27).")]
    public int? FyFormatId { get; set; }

    /// <summary>The selected FY value as shown: "" (none), "2027" (fyFormatId 1) or "26-27" (fyFormatId 2).</summary>
    [MaxLength(10, ErrorMessage = "fyFormat can be at most 10 characters.")]
    public string? FyFormat { get; set; }

    [RegularExpression("^[/-]?$", ErrorMessage = "secondSeparator must be \"/\", \"-\" or empty.")]
    public string? SecondSeparator { get; set; }

    /// <summary>Digits in the running number.</summary>
    [Required(ErrorMessage = "length is required.")]
    [Range(4, 10, ErrorMessage = "length must be between 4 and 10.")]
    public int? Length { get; set; }

    /// <summary>The first number as shown on screen, e.g. JRDC/26-27/00000001.</summary>
    [MaxLength(50, ErrorMessage = "preview can be at most 50 characters.")]
    public string? Preview { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Name is not null && string.IsNullOrWhiteSpace(Name))
            yield return new ValidationResult("name is required.", ["name"]);

        // fyFormat must be the value of the chosen fyFormatId
        var fy = FyFormat?.Trim() ?? "";
        if (FyFormatId == 1 && !Regex.IsMatch(fy, @"^\d{4}$"))
            yield return new ValidationResult("fyFormat must be a year such as 2027 when fyFormatId is 1.", ["fyFormat"]);
        if (FyFormatId == 2 && !Regex.IsMatch(fy, @"^\d{2}-\d{2}$"))
            yield return new ValidationResult("fyFormat must be a session such as 26-27 when fyFormatId is 2.", ["fyFormat"]);
    }
}

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateSequenceMaster (column "Result").</summary>
public enum SequenceSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    InvalidCenter = -3
}

/// <summary>Row returned by dbo.usp_CreateUpdateSequenceMaster: Result, SequenceId.</summary>
public class SequenceSaveResultDto
{
    public SequenceSaveStatus Result { get; set; }
    public int SequenceId { get; set; }
}
