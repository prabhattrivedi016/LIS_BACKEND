using System.ComponentModel.DataAnnotations;
using LisBackend.Models.DTOs.LabMaster;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.HistoPathology;

// Histo Pathology (Lab controller, shared by every center): Stain / IHC Marker, Specimen Site (Topography),
// Histo Report Template, and their Fixative / Stain Type dropdowns (dbo.HistoOptionMaster).
// Query DTOs reuse LabMasterQueryDto (id, isActive); rows reuse LabAuditDto.

/// <summary>Query string of GET /api/Lab/getHistoOptionMaster.</summary>
public class HistoOptionQueryDto : LabMasterQueryDto
{
    /// <summary>fixative | stainType (optional).</summary>
    [FromQuery(Name = "optionType")]
    [RegularExpression("^(fixative|stainType)$", ErrorMessage = "optionType must be fixative or stainType.")]
    public string? OptionType { get; set; }
}

/// <summary>Query string of GET /api/Lab/getHistoReportTemplate.</summary>
public class HistoReportTemplateQueryDto : LabMasterQueryDto
{
    /// <summary>The templates usable for that site: its own and the "any site" ones.</summary>
    [FromQuery(Name = "specimenSiteId")]
    [Range(1, int.MaxValue, ErrorMessage = "specimenSiteId must be a positive number.")]
    public int? SpecimenSiteId { get; set; }
}

/// <summary>Row of dbo.usp_GetHistoOptionMaster.</summary>
public class HistoOptionDto : LabAuditDto
{
    public int OptionId { get; set; }
    public string? OptionType { get; set; }
    public string? OptionName { get; set; }
}

/// <summary>Row of dbo.usp_GetStainMaster.</summary>
public class StainDto : LabAuditDto
{
    public int StainId { get; set; }
    public string? StainName { get; set; }
    public string? StainCode { get; set; }
    public int? StainTypeId { get; set; }
    public string? StainTypeName { get; set; }
    public decimal Charge { get; set; }
}

/// <summary>Row of dbo.usp_GetSpecimenSiteMaster.</summary>
public class SpecimenSiteDto : LabAuditDto
{
    public int SpecimenSiteId { get; set; }
    public string? SiteName { get; set; }
    public string? SiteCode { get; set; }
    public string? SnomedCode { get; set; }
    public int? FixativeId { get; set; }
    public string? FixativeName { get; set; }
    public int? DefaultTemplateId { get; set; }
    public string? DefaultTemplateName { get; set; }
}

/// <summary>Row of dbo.usp_GetHistoReportTemplate. specimenSiteId null = any site.</summary>
public class HistoReportTemplateDto : LabAuditDto
{
    public int TemplateId { get; set; }
    public string? TemplateName { get; set; }
    public int? SpecimenSiteId { get; set; }
    public string? SpecimenSiteName { get; set; }
    public string? GrossTemplate { get; set; }
    public string? MicroscopyTemplate { get; set; }
    public string? DiagnosisTemplate { get; set; }
    public int HasSynopticChecklist { get; set; }
    /// <summary>Default stains in order, "1,4,2" (null = none).</summary>
    public string? StainIds { get; set; }
    /// <summary>Their names, "H&amp;E, ER".</summary>
    public string? StainNames { get; set; }
}

/// <summary>JSON body for POST /api/Lab/createUpdateHistoOption. optionId 0 = create; an update keeps its type.</summary>
public class CreateUpdateHistoOptionDto : IValidatableObject
{
    [Required(ErrorMessage = "optionId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "optionId must be 0 (create) or a positive number (update).")]
    public int? OptionId { get; set; }

    [Required(ErrorMessage = "optionType is required.")]
    [RegularExpression("^(fixative|stainType)$", ErrorMessage = "optionType must be fixative or stainType.")]
    public string? OptionType { get; set; }

    [Required(ErrorMessage = "optionName is required.")]
    [MaxLength(100, ErrorMessage = "optionName can be at most 100 characters.")]
    public string? OptionName { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (OptionName is not null && string.IsNullOrWhiteSpace(OptionName))
            yield return new ValidationResult("optionName is required.", [nameof(OptionName)]);
    }
}

/// <summary>JSON body for POST /api/Lab/createUpdateStainMaster. stainId 0 = create.</summary>
public class CreateUpdateStainDto : IValidatableObject
{
    [Required(ErrorMessage = "stainId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "stainId must be 0 (create) or a positive number (update).")]
    public int? StainId { get; set; }

    [Required(ErrorMessage = "stainName is required.")]
    [MaxLength(100, ErrorMessage = "stainName can be at most 100 characters.")]
    public string? StainName { get; set; }

    /// <summary>Letters and digits, saved uppercase; empty = none.</summary>
    [RegularExpression("^[A-Za-z0-9]{0,10}$", ErrorMessage = "stainCode can have at most 10 letters and digits.")]
    public string? StainCode { get; set; }

    /// <summary>dbo.HistoOptionMaster stainType id; null / 0 = none.</summary>
    [Range(0, int.MaxValue, ErrorMessage = "stainTypeId must be a positive number.")]
    public int? StainTypeId { get; set; }

    /// <summary>Rupees, 0 = no separate charge.</summary>
    [Range(typeof(decimal), "0", "99999.99", ErrorMessage = "charge must be between 0 and 99999.99.")]
    public decimal? Charge { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StainName is not null && string.IsNullOrWhiteSpace(StainName))
            yield return new ValidationResult("stainName is required.", [nameof(StainName)]);
        if (Charge is { } charge && decimal.Round(charge, 2) != charge)
            yield return new ValidationResult("charge can have at most 2 decimals.", [nameof(Charge)]);
    }
}

/// <summary>One row of POST /api/Lab/importStainMaster (an Excel sheet row).</summary>
public class ImportStainRowDto
{
    /// <summary>Sheet row number, used in the error messages.</summary>
    public int RowNo { get; set; }
    public string? StainName { get; set; }
    public string? StainCode { get; set; }
    /// <summary>Stain type by name (an unknown name is added to the Type list).</summary>
    public string? StainTypeName { get; set; }
    public decimal? Charge { get; set; }
    public int? IsActive { get; set; }
}

/// <summary>JSON body for POST /api/Lab/importStainMaster: new stains, each saved on its own.</summary>
public class ImportStainDto
{
    [Required(ErrorMessage = "rows is required.")]
    [MinLength(1, ErrorMessage = "rows must have at least one stain.")]
    [MaxLength(1000, ErrorMessage = "Import at most 1000 stains at a time.")]
    public List<ImportStainRowDto>? Rows { get; set; }
}

/// <summary>Result of POST /api/Lab/importStainMaster: how many were added, and why the others were skipped.</summary>
public class ImportStainResultDto
{
    public int Added { get; set; }
    public List<string> Errors { get; set; } = [];
}

/// <summary>JSON body for POST /api/Lab/createUpdateSpecimenSite. specimenSiteId 0 = create.</summary>
public class CreateUpdateSpecimenSiteDto : IValidatableObject
{
    [Required(ErrorMessage = "specimenSiteId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "specimenSiteId must be 0 (create) or a positive number (update).")]
    public int? SpecimenSiteId { get; set; }

    [Required(ErrorMessage = "siteName is required.")]
    [MaxLength(100, ErrorMessage = "siteName can be at most 100 characters.")]
    public string? SiteName { get; set; }

    /// <summary>Letters and digits, saved uppercase; empty = none.</summary>
    [RegularExpression("^[A-Za-z0-9]{0,10}$", ErrorMessage = "siteCode can have at most 10 letters and digits.")]
    public string? SiteCode { get; set; }

    /// <summary>SNOMED CT body structure concept id, 6-18 digits; empty = none.</summary>
    [RegularExpression(@"^(\d{6,18})?$", ErrorMessage = "snomedCode must be a SNOMED CT code (6-18 digits).")]
    public string? SnomedCode { get; set; }

    /// <summary>dbo.HistoOptionMaster fixative id; null / 0 = none.</summary>
    [Range(0, int.MaxValue, ErrorMessage = "fixativeId must be a positive number.")]
    public int? FixativeId { get; set; }

    /// <summary>A template of this site or of any site; null / 0 = none.</summary>
    [Range(0, int.MaxValue, ErrorMessage = "defaultTemplateId must be a positive number.")]
    public int? DefaultTemplateId { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SiteName is not null && string.IsNullOrWhiteSpace(SiteName))
            yield return new ValidationResult("siteName is required.", [nameof(SiteName)]);
    }
}

/// <summary>JSON body for POST /api/Lab/createUpdateHistoReportTemplate. templateId 0 = create.</summary>
public class CreateUpdateHistoReportTemplateDto : IValidatableObject
{
    private const int MaxHtml = 200_000;

    [Required(ErrorMessage = "templateId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "templateId must be 0 (create) or a positive number (update).")]
    public int? TemplateId { get; set; }

    [Required(ErrorMessage = "templateName is required.")]
    [MaxLength(100, ErrorMessage = "templateName can be at most 100 characters.")]
    public string? TemplateName { get; set; }

    /// <summary>null / 0 = usable for any specimen site.</summary>
    [Range(0, int.MaxValue, ErrorMessage = "specimenSiteId must be a positive number.")]
    public int? SpecimenSiteId { get; set; }

    /// <summary>HTML from the rich-text editor; empty = none.</summary>
    [MaxLength(MaxHtml, ErrorMessage = "grossTemplate is too long.")]
    public string? GrossTemplate { get; set; }

    [MaxLength(MaxHtml, ErrorMessage = "microscopyTemplate is too long.")]
    public string? MicroscopyTemplate { get; set; }

    [MaxLength(MaxHtml, ErrorMessage = "diagnosisTemplate is too long.")]
    public string? DiagnosisTemplate { get; set; }

    [Range(0, 1, ErrorMessage = "hasSynopticChecklist must be 1 or 0.")]
    public int? HasSynopticChecklist { get; set; }

    /// <summary>Default stains / IHC markers in order (StainMaster ids); empty = none.</summary>
    [MaxLength(100, ErrorMessage = "Pick at most 100 default stains.")]
    public List<int>? StainIds { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TemplateName is not null && string.IsNullOrWhiteSpace(TemplateName))
            yield return new ValidationResult("templateName is required.", [nameof(TemplateName)]);
        if (StainIds is not null && StainIds.Any(id => id <= 0))
            yield return new ValidationResult("stainIds must be positive numbers.", [nameof(StainIds)]);
    }
}

/// <summary>
/// Outcome codes of the Histo Pathology save SPs (column "Result"): 1 created, 2 updated, -1 not found,
/// -2 / -5 / -6 duplicate name / code / SNOMED code (409), -3 / -4 a bad reference (400).
/// </summary>
public enum HistoSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    InvalidReference = -3,
    InvalidSecondReference = -4,
    DuplicateCode = -5,
    DuplicateSnomedCode = -6
}

/// <summary>Row returned by the Histo Pathology save SPs: Result and the saved id.</summary>
public class HistoSaveResultDto
{
    public HistoSaveStatus Result { get; set; }
    public int Id { get; set; }
}
