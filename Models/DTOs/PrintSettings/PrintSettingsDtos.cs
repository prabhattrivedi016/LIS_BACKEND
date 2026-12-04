using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.PrintSettings;

// Print Settings (Lab controller). centerId 0 / roleId 0 = "Default".

/// <summary>Audit columns every Print Settings row returns.</summary>
public abstract class PrintAuditDto
{
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public string? IpAddress { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>Row returned by the Print Settings save SPs: Result code and the saved id.</summary>
public class PrintSaveResultDto
{
    public int Result { get; set; }
    public int Id { get; set; }
}

/// <summary>Query string with an optional centerId (0 = Default).</summary>
public class PrintCenterQueryDto
{
    [FromQuery(Name = "centerId")]
    [Range(0, int.MaxValue, ErrorMessage = "centerId must be 0 (Default) or a positive number.")]
    public int? CenterId { get; set; }
}

/* ---------------- Header-Footer ---------------- */

public class HeaderFooterQueryDto : PrintCenterQueryDto
{
    [FromQuery(Name = "roleId")]
    [Range(0, int.MaxValue, ErrorMessage = "roleId must be 0 (Default) or a positive number.")]
    public int? RoleId { get; set; }

    [FromQuery(Name = "typeId")]
    [Range(1, 4, ErrorMessage = "typeId must be 1-4.")]
    public int? TypeId { get; set; }

    [FromQuery(Name = "isHeader")]
    [Range(0, 1, ErrorMessage = "isHeader must be 1 (header) or 0 (footer).")]
    public int? IsHeader { get; set; }
}

public class HeaderFooterDto : PrintAuditDto
{
    public int HeaderId { get; set; }
    public int CenterId { get; set; }
    public int RoleId { get; set; }
    public int TypeId { get; set; }
    public int IsHeader { get; set; }
    public string? HeaderBody { get; set; }
    public int IsActive { get; set; }
}

/// <summary>headerId 0 = create (or update the row of the same center + role + type + header/footer).</summary>
public class SaveHeaderFooterDto
{
    [Required, Range(0, int.MaxValue)] public int? HeaderId { get; set; }
    [Required, Range(0, int.MaxValue)] public int? CenterId { get; set; }
    [Required, Range(0, int.MaxValue)] public int? RoleId { get; set; }
    [Required, Range(1, 4, ErrorMessage = "typeId must be 1-4.")] public int? TypeId { get; set; }
    [Required, Range(0, 1)] public int? IsHeader { get; set; }
    [Required(ErrorMessage = "headerBody is required.")] public string? HeaderBody { get; set; }
    [Required, Range(0, 1)] public int? IsActive { get; set; }
}

/* ---------------- Sequence Mapping ---------------- */

public class SequenceMappingDto : PrintAuditDto
{
    public int MappingId { get; set; }
    public int CenterId { get; set; }
    public int RoleId { get; set; }
    public string? SequenceType { get; set; }
    public int SequenceId { get; set; }
    public string? Preview { get; set; }
}

/// <summary>sequenceType = the sequence's name (UHID / Lab / Bill / Receipt); one mapping per center + role + type.</summary>
public class SaveSequenceMappingDto
{
    [Required, Range(0, int.MaxValue)] public int? MappingId { get; set; }
    [Required, Range(0, int.MaxValue)] public int? CenterId { get; set; }
    [Required, Range(0, int.MaxValue)] public int? RoleId { get; set; }
    [Required(ErrorMessage = "sequenceType is required."), MaxLength(20)] public string? SequenceType { get; set; }
    [Required, Range(1, int.MaxValue, ErrorMessage = "sequenceId is required.")] public int? SequenceId { get; set; }
}

/* ---------------- Doctor Signature ---------------- */

public class DoctorSignatureDto : PrintAuditDto
{
    public int SignatureId { get; set; }
    public int CenterId { get; set; }
    public int DoctorId { get; set; }
    public int XSign { get; set; }
    public int YSign { get; set; }
    public string? Signature { get; set; }
}

public class SaveDoctorSignatureDto
{
    [Required, Range(0, int.MaxValue)] public int? SignatureId { get; set; }
    [Required, Range(0, int.MaxValue)] public int? CenterId { get; set; }
    [Required, Range(1, int.MaxValue, ErrorMessage = "doctorId is required.")] public int? DoctorId { get; set; }
    [Required, Range(0, 1000, ErrorMessage = "xSign must be 0-1000.")] public int? XSign { get; set; }
    [Required, Range(0, 1000, ErrorMessage = "ySign must be 0-1000.")] public int? YSign { get; set; }
    /// <summary>The image as a base64 data URL.</summary>
    [Required(ErrorMessage = "signature is required.")] public string? Signature { get; set; }
}

/* ---------------- Letter Head ---------------- */

public class LetterHeadDto : PrintAuditDto
{
    public int LetterHeadId { get; set; }
    public int CenterId { get; set; }
    public int TypeId { get; set; }
    public int PaddingLeft { get; set; }
    public int PaddingRight { get; set; }
    public int PaddingTop { get; set; }
    public int PaddingBottom { get; set; }
    public string? Image { get; set; }
}

public class SaveLetterHeadDto
{
    [Required, Range(0, int.MaxValue)] public int? LetterHeadId { get; set; }
    [Required, Range(0, int.MaxValue)] public int? CenterId { get; set; }
    [Required, Range(1, 3, ErrorMessage = "typeId must be 1-3.")] public int? TypeId { get; set; }
    [Required, Range(0, 500)] public int? PaddingLeft { get; set; }
    [Required, Range(0, 500)] public int? PaddingRight { get; set; }
    [Required, Range(0, 500)] public int? PaddingTop { get; set; }
    [Required, Range(0, 500)] public int? PaddingBottom { get; set; }
    /// <summary>The image as a base64 data URL.</summary>
    [Required(ErrorMessage = "image is required.")] public string? Image { get; set; }
}

/* ---------------- Footer Remark ---------------- */

public class FooterRemarkDto : PrintAuditDto
{
    public int RemarkId { get; set; }
    public string? TestName { get; set; }
    public string? Remark { get; set; }
    public int IsActive { get; set; }
}

public class SaveFooterRemarkDto
{
    [Required, Range(0, int.MaxValue)] public int? RemarkId { get; set; }
    [Required(ErrorMessage = "testName is required."), MaxLength(100)] public string? TestName { get; set; }
    [Required(ErrorMessage = "remark is required."), MaxLength(500)] public string? Remark { get; set; }
    [Required, Range(0, 1)] public int? IsActive { get; set; }
}

/* ---------------- NABL Logo ---------------- */

public class NablLogoDto : PrintAuditDto
{
    public int NablId { get; set; }
    public int CenterId { get; set; }
    public int DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public int InvestigationId { get; set; }
    public string? InvestigationName { get; set; }
    public int UseDefaultLogo { get; set; }
}

/// <summary>investigationId 0 = every test of the department; one row per center + department + investigation.</summary>
public class SaveNablLogoDto
{
    [Required, Range(0, int.MaxValue)] public int? NablId { get; set; }
    [Required, Range(0, int.MaxValue)] public int? CenterId { get; set; }
    [Required, Range(1, int.MaxValue, ErrorMessage = "departmentId is required.")] public int? DepartmentId { get; set; }
    [Required, Range(0, int.MaxValue)] public int? InvestigationId { get; set; }
    [Required, Range(0, 1)] public int? UseDefaultLogo { get; set; }
}

/* ---------------- Lab Report Print Settings ---------------- */

public class LabReportSettingQueryDto
{
    [FromQuery(Name = "centerId")]
    [Required(ErrorMessage = "centerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "centerId must be a positive number.")]
    public int? CenterId { get; set; }
}

public class LabReportSettingDto : PrintAuditDto
{
    public int SettingId { get; set; }
    public int CenterId { get; set; }
    /// <summary>The overridden settings as a JSON object of strings.</summary>
    public string? SettingsJson { get; set; }
}

public class SaveLabReportSettingDto
{
    [Required, Range(1, int.MaxValue, ErrorMessage = "centerId is required.")] public int? CenterId { get; set; }
    /// <summary>Only the overridden settings: key -> value ("" or missing = default).</summary>
    [Required(ErrorMessage = "settings is required.")] public Dictionary<string, string>? Settings { get; set; }
}

/* ---------------- delete ---------------- */

public class DeletePrintSettingDto
{
    [FromQuery(Name = "kind")]
    [Required, RegularExpression("^(doctorSignature|letterHead|footerRemark|nablLogo)$",
        ErrorMessage = "kind must be doctorSignature, letterHead, footerRemark or nablLogo.")]
    public string? Kind { get; set; }

    [FromQuery(Name = "id")]
    [Required, Range(1, int.MaxValue)]
    public int? Id { get; set; }
}
