using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Models.DTOs.LabMaster;

/// <summary>Query string of the Lab Master GET endpoints. Every filter is optional.</summary>
public class LabMasterQueryDto
{
    /// <summary>One row (sampleTypeId / optionId / commentId depending on the endpoint).</summary>
    [FromQuery(Name = "id")]
    [Range(1, int.MaxValue, ErrorMessage = "id must be a positive number.")]
    public int? Id { get; set; }

    /// <summary>1 = active only, 0 = inactive only.</summary>
    [FromQuery(Name = "isActive")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }
}

/// <summary>Query string of GET /api/Lab/getLabOptionMaster.</summary>
public class LabOptionQueryDto : LabMasterQueryDto
{
    /// <summary>testMethod | sampleRejection | sampleRemark (optional).</summary>
    [FromQuery(Name = "optionType")]
    [RegularExpression("^(testMethod|sampleRejection|sampleRemark)$",
        ErrorMessage = "optionType must be testMethod, sampleRejection or sampleRemark.")]
    public string? OptionType { get; set; }
}

/// <summary>Query string of GET /api/Lab/getInvestigationMaster.</summary>
public class InvestigationQueryDto : LabMasterQueryDto
{
    /// <summary>That department's tests (Print Settings > NABL Logo).</summary>
    [FromQuery(Name = "departmentId")]
    [Range(1, int.MaxValue, ErrorMessage = "departmentId must be a positive number.")]
    public int? DepartmentId { get; set; }
}

/// <summary>Query string of GET /api/Lab/getInvestigationCommentMaster.</summary>
public class InvestigationCommentQueryDto : LabMasterQueryDto
{
    [FromQuery(Name = "investigationId")]
    [Range(1, int.MaxValue, ErrorMessage = "investigationId must be a positive number.")]
    public int? InvestigationId { get; set; }
}

/// <summary>Audit columns every Lab Master row returns.</summary>
public abstract class LabAuditDto
{
    public int IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public string? IpAddress { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>Row of dbo.usp_GetSampleContainerColorMaster.</summary>
public class SampleContainerColorDto
{
    public int ColorId { get; set; }
    public string? ColorName { get; set; }
    public string? ColorCode { get; set; }
    public int IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetSampleTypeMaster.</summary>
public class SampleTypeDto : LabAuditDto
{
    public int SampleTypeId { get; set; }
    public string? SampleTypeName { get; set; }
    public int ContainerColorId { get; set; }
    public string? ColorName { get; set; }
    public string? ColorCode { get; set; }
}

/// <summary>Row of dbo.usp_GetLabOptionMaster.</summary>
public class LabOptionDto : LabAuditDto
{
    public int OptionId { get; set; }
    public string? OptionType { get; set; }
    public string? OptionName { get; set; }
}

/// <summary>Row of dbo.usp_GetInvestigationMaster.</summary>
public class InvestigationDto
{
    public int InvestigationId { get; set; }
    public string? InvestigationCode { get; set; }
    public string? InvestigationName { get; set; }
    public int? DepartmentId { get; set; }
    public int IsActive { get; set; }
}

/// <summary>Row of dbo.usp_GetInvestigationCommentMaster.</summary>
public class InvestigationCommentDto : LabAuditDto
{
    public int CommentId { get; set; }
    public int InvestigationId { get; set; }
    public string? InvestigationCode { get; set; }
    public string? InvestigationName { get; set; }
    public string? CommentName { get; set; }
    public string? CommentValue { get; set; }
}

/// <summary>JSON body for POST /api/Lab/createUpdateSampleTypeMaster. sampleTypeId 0 = create.</summary>
public class CreateUpdateSampleTypeDto : IValidatableObject
{
    [Required(ErrorMessage = "sampleTypeId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "sampleTypeId must be 0 (create) or a positive number (update).")]
    public int? SampleTypeId { get; set; }

    [Required(ErrorMessage = "sampleTypeName is required.")]
    [MaxLength(100, ErrorMessage = "sampleTypeName can be at most 100 characters.")]
    public string? SampleTypeName { get; set; }

    [Required(ErrorMessage = "containerColorId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "containerColorId must be a positive number.")]
    public int? ContainerColorId { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SampleTypeName is not null && string.IsNullOrWhiteSpace(SampleTypeName))
            yield return new ValidationResult("sampleTypeName is required.", [nameof(SampleTypeName)]);
    }
}

/// <summary>JSON body for POST /api/Lab/createUpdateLabOptionMaster. optionId 0 = create; an update keeps its type.</summary>
public class CreateUpdateLabOptionDto : IValidatableObject
{
    [Required(ErrorMessage = "optionId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "optionId must be 0 (create) or a positive number (update).")]
    public int? OptionId { get; set; }

    [Required(ErrorMessage = "optionType is required.")]
    [RegularExpression("^(testMethod|sampleRejection|sampleRemark)$",
        ErrorMessage = "optionType must be testMethod, sampleRejection or sampleRemark.")]
    public string? OptionType { get; set; }

    [Required(ErrorMessage = "optionName is required.")]
    [MaxLength(200, ErrorMessage = "optionName can be at most 200 characters.")]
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

/// <summary>JSON body for POST /api/Lab/createUpdateInvestigationComment. commentId 0 = create.</summary>
public class CreateUpdateInvestigationCommentDto : IValidatableObject
{
    [Required(ErrorMessage = "commentId is required (0 to create).")]
    [Range(0, int.MaxValue, ErrorMessage = "commentId must be 0 (create) or a positive number (update).")]
    public int? CommentId { get; set; }

    [Required(ErrorMessage = "investigationId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "investigationId must be a positive number.")]
    public int? InvestigationId { get; set; }

    [Required(ErrorMessage = "commentName is required.")]
    [MaxLength(100, ErrorMessage = "commentName can be at most 100 characters.")]
    public string? CommentName { get; set; }

    [Required(ErrorMessage = "commentValue is required.")]
    [MaxLength(500, ErrorMessage = "commentValue can be at most 500 characters.")]
    public string? CommentValue { get; set; }

    [Required(ErrorMessage = "isActive is required.")]
    [Range(0, 1, ErrorMessage = "isActive must be 1 (active) or 0 (inactive).")]
    public int? IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CommentName is not null && string.IsNullOrWhiteSpace(CommentName))
            yield return new ValidationResult("commentName is required.", [nameof(CommentName)]);
        if (CommentValue is not null && string.IsNullOrWhiteSpace(CommentValue))
            yield return new ValidationResult("commentValue is required.", [nameof(CommentValue)]);
    }
}

/// <summary>Outcome codes of the Lab Master save SPs (column "Result").</summary>
public enum LabSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    Duplicate = -2,
    InvalidReference = -3
}

/// <summary>Row returned by the Lab Master save SPs: Result and the saved id.</summary>
public class LabSaveResultDto
{
    public LabSaveStatus Result { get; set; }
    public int Id { get; set; }
}
