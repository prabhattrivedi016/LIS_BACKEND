using LisBackend.Models.Common;
using LisBackend.Models.DTOs.LabMaster;
using LisBackend.Models.DTOs.PrintSettings;
using LisBackend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LisBackend.Controllers;

/// <summary>
/// Lab Master (shared by every center): Sample Type, Test Method, Sample Rejection, Sample Remarks and
/// Investigation Comment; and Print Settings (Header-Footer, Sequence Mapping, Doctor Signature, Letter Head,
/// Footer Remark, NABL Logo, Lab Report Print Settings). Every action except the health check needs the access token (401 without
/// one); the token's user is saved as createdBy / lastModifiedBy and the caller's IP as ipAddress.
/// There is no status API: isActive comes from each form's Status field.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class LabController : ControllerBase
{
    private readonly ILabMasterService _labService;
    private readonly IPrintSettingsService _printService;
    private readonly IEditorImageService _editorImageService;

    public LabController(
        ILabMasterService labService, IPrintSettingsService printService, IEditorImageService editorImageService)
    {
        _labService = labService;
        _printService = printService;
        _editorImageService = editorImageService;
    }

    /// <summary>Checks that the Lab API is reachable.</summary>
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Get() =>
        Ok(ApiResponse<object>.Ok(null, "Lab API is running."));

    // one switch for the three save endpoints
    private IActionResult SaveResult(LabSaveResultDto result, object data, string entity, string invalidReference) =>
        result.Result switch
        {
            LabSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, $"{entity} created successfully.")),
            LabSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, $"{entity} updated successfully.")),
            LabSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"{entity} not found.")),
            LabSaveStatus.InvalidReference => BadRequest(ApiResponse<object>.Fail(invalidReference)),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} while saving the {entity.ToLower()}."))
        };

    /// <summary>Sample container colours (Sample Type dropdown) using dbo.usp_GetSampleContainerColorMaster. isActive 1 / 0 (optional).</summary>
    [HttpGet("getSampleContainerColorMaster")]
    public async Task<IActionResult> GetSampleContainerColorMaster([FromQuery] LabMasterQueryDto query)
    {
        var rows = (await _labService.GetContainerColorsAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<SampleContainerColorDto>>.Ok(rows, $"{rows.Count} colour(s) found."));
    }

    /// <summary>Sample types using dbo.usp_GetSampleTypeMaster. Filters are optional: id (sampleTypeId), isActive (1 / 0).</summary>
    [HttpGet("getSampleTypeMaster")]
    public async Task<IActionResult> GetSampleTypeMaster([FromQuery] LabMasterQueryDto query)
    {
        var rows = (await _labService.GetSampleTypesAsync(query)).ToList();
        if (query.Id.HasValue && rows.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Sample type {query.Id} not found."));
        return Ok(ApiResponse<IEnumerable<SampleTypeDto>>.Ok(rows, $"{rows.Count} sample type(s) found."));
    }

    /// <summary>
    /// Creates or updates a sample type using dbo.usp_CreateUpdateSampleTypeMaster. sampleTypeId 0 = create,
    /// &gt; 0 = update (404 unknown). sampleTypeName max 100, unique (409); containerColorId = an active colour (400).
    /// </summary>
    [HttpPost("createUpdateSampleTypeMaster")]
    public async Task<IActionResult> CreateUpdateSampleTypeMaster([FromBody] CreateUpdateSampleTypeDto request)
    {
        var result = await _labService.CreateUpdateSampleTypeAsync(request);
        return SaveResult(result, new { sampleTypeId = result.Id }, "Sample type",
            $"containerColorId {request.ContainerColorId} is not an active container colour.");
    }

    /// <summary>
    /// Test methods / sample rejection remarks / sample remarks using dbo.usp_GetLabOptionMaster.
    /// Filters are optional: optionType (testMethod | sampleRejection | sampleRemark), id (optionId), isActive (1 / 0).
    /// </summary>
    [HttpGet("getLabOptionMaster")]
    public async Task<IActionResult> GetLabOptionMaster([FromQuery] LabOptionQueryDto query)
    {
        var rows = (await _labService.GetOptionsAsync(query)).ToList();
        if (query.Id.HasValue && rows.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Option {query.Id} not found."));
        return Ok(ApiResponse<IEnumerable<LabOptionDto>>.Ok(rows, $"{rows.Count} option(s) found."));
    }

    /// <summary>
    /// Creates or updates a test method / sample rejection remark / sample remark using
    /// dbo.usp_CreateUpdateLabOptionMaster. optionId 0 = create, &gt; 0 = update (404 unknown; keeps its type).
    /// optionName max 200, unique within the type (409).
    /// </summary>
    [HttpPost("createUpdateLabOptionMaster")]
    public async Task<IActionResult> CreateUpdateLabOptionMaster([FromBody] CreateUpdateLabOptionDto request)
    {
        var result = await _labService.CreateUpdateOptionAsync(request);
        var entity = request.OptionType switch
        {
            "testMethod" => "Test method",
            "sampleRejection" => "Sample rejection remark",
            _ => "Sample remark"
        };
        return SaveResult(result, new { optionId = result.Id }, entity, $"optionType '{request.OptionType}' is not valid.");
    }

    /// <summary>
    /// Investigations (Investigation Comment and NABL Logo dropdowns) using dbo.usp_GetInvestigationMaster.
    /// Filters are optional: isActive (1 / 0), departmentId (that department's tests).
    /// </summary>
    [HttpGet("getInvestigationMaster")]
    public async Task<IActionResult> GetInvestigationMaster([FromQuery] InvestigationQueryDto query)
    {
        var rows = (await _labService.GetInvestigationsAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<InvestigationDto>>.Ok(rows, $"{rows.Count} investigation(s) found."));
    }

    /// <summary>
    /// Investigation result entry comments using dbo.usp_GetInvestigationCommentMaster.
    /// Filters are optional: id (commentId), investigationId, isActive (1 / 0).
    /// </summary>
    [HttpGet("getInvestigationCommentMaster")]
    public async Task<IActionResult> GetInvestigationCommentMaster([FromQuery] InvestigationCommentQueryDto query)
    {
        var rows = (await _labService.GetInvestigationCommentsAsync(query)).ToList();
        if (query.Id.HasValue && rows.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Comment {query.Id} not found."));
        return Ok(ApiResponse<IEnumerable<InvestigationCommentDto>>.Ok(rows, $"{rows.Count} comment(s) found."));
    }

    /// <summary>
    /// Creates or updates an investigation comment using dbo.usp_CreateUpdateInvestigationCommentMaster.
    /// commentId 0 = create, &gt; 0 = update (404 unknown). investigationId must exist (400);
    /// commentName max 100, unique within the investigation (409); commentValue max 500.
    /// </summary>
    [HttpPost("createUpdateInvestigationComment")]
    public async Task<IActionResult> CreateUpdateInvestigationComment([FromBody] CreateUpdateInvestigationCommentDto request)
    {
        var result = await _labService.CreateUpdateInvestigationCommentAsync(request);
        return SaveResult(result, new { commentId = result.Id }, "Investigation comment",
            $"Investigation {request.InvestigationId} does not exist.");
    }
    // ======================= Print Settings (centerId / roleId 0 = Default) =======================

    // the save SPs' codes: 1 created, 2 updated, -1 not found, -2 duplicate (409, thrown by the service),
    // anything else = a bad reference (400) described by badReference
    private IActionResult PrintSaveResult(PrintSaveResultDto result, string entity, Func<int, string> badReference) =>
        result.Result switch
        {
            1 => Ok(ApiResponse<object>.Ok(new { id = result.Id }, $"{entity} saved successfully.")),
            2 => Ok(ApiResponse<object>.Ok(new { id = result.Id }, $"{entity} updated successfully.")),
            -1 => NotFound(ApiResponse<object>.Fail($"{entity} not found.")),
            _ => BadRequest(ApiResponse<object>.Fail(badReference(result.Result)))
        };

    private const string UnknownCenterOrRole = "The center or role does not exist.";

    /// <summary>Header-Footer rows using dbo.usp_GetPrintHeaderFooter. Filters are optional: centerId, roleId, typeId (1-4), isHeader (1 / 0).</summary>
    [HttpGet("getPrintHeaderFooter")]
    public async Task<IActionResult> GetPrintHeaderFooter([FromQuery] HeaderFooterQueryDto query)
    {
        var rows = (await _printService.GetHeaderFootersAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<HeaderFooterDto>>.Ok(rows, $"{rows.Count} header / footer row(s) found."));
    }

    /// <summary>
    /// Saves a header / footer (HTML) using dbo.usp_SavePrintHeaderFooter. One per center + role + type (1 Lab Report,
    /// 2 Bill Receipt, 3 Sample Receipt, 4 Home Collection Slip) + header/footer: headerId 0 creates it, or updates
    /// the row of that combination. 409 when another row has the combination; 400 unknown center / role.
    /// </summary>
    [HttpPost("savePrintHeaderFooter")]
    public async Task<IActionResult> SavePrintHeaderFooter([FromBody] SaveHeaderFooterDto request) =>
        PrintSaveResult(await _printService.SaveHeaderFooterAsync(request),
            request.IsHeader == 1 ? "Header" : "Footer",
            code => code == -4 ? "typeId must be 1-4." : UnknownCenterOrRole);

    /// <summary>Sequence mappings (with the sequence preview) using dbo.usp_GetPrintSequenceMapping. centerId optional.</summary>
    [HttpGet("getPrintSequenceMapping")]
    public async Task<IActionResult> GetPrintSequenceMapping([FromQuery] PrintCenterQueryDto query)
    {
        var rows = (await _printService.GetSequenceMappingsAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<SequenceMappingDto>>.Ok(rows, $"{rows.Count} sequence mapping(s) found."));
    }

    /// <summary>
    /// Saves a sequence mapping using dbo.usp_SavePrintSequenceMapping: one per center + role + sequenceType
    /// (UHID / Lab / Bill / Receipt = dbo.SequenceMaster.name); mappingId 0 creates or updates that combination.
    /// sequenceId must be a sequence of that type (400).
    /// </summary>
    [HttpPost("savePrintSequenceMapping")]
    public async Task<IActionResult> SavePrintSequenceMapping([FromBody] SaveSequenceMappingDto request) =>
        PrintSaveResult(await _printService.SaveSequenceMappingAsync(request), "Sequence mapping",
            code => code == -4 ? $"Sequence {request.SequenceId} is not a {request.SequenceType} sequence." : UnknownCenterOrRole);

    /// <summary>Doctor signatures (images as base64 data URLs) using dbo.usp_GetDoctorSignatureMaster. centerId optional.</summary>
    [HttpGet("getDoctorSignatureMaster")]
    public async Task<IActionResult> GetDoctorSignatureMaster([FromQuery] PrintCenterQueryDto query)
    {
        var rows = (await _printService.GetDoctorSignaturesAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<DoctorSignatureDto>>.Ok(rows, $"{rows.Count} signature(s) found."));
    }

    /// <summary>
    /// Creates or updates a doctor signature using dbo.usp_SaveDoctorSignature (signatureId 0 = create). One per
    /// center + doctor (409); xSign / ySign 0-1000; signature = base64 data URL. 400 unknown center / doctor.
    /// </summary>
    [HttpPost("saveDoctorSignature")]
    public async Task<IActionResult> SaveDoctorSignature([FromBody] SaveDoctorSignatureDto request) =>
        PrintSaveResult(await _printService.SaveDoctorSignatureAsync(request), "Doctor signature",
            code => code == -4 ? $"Doctor {request.DoctorId} does not exist." : $"Center {request.CenterId} does not exist.");

    /// <summary>Letter heads (images as base64 data URLs) using dbo.usp_GetLetterHeadMaster. centerId optional.</summary>
    [HttpGet("getLetterHeadMaster")]
    public async Task<IActionResult> GetLetterHeadMaster([FromQuery] PrintCenterQueryDto query)
    {
        var rows = (await _printService.GetLetterHeadsAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<LetterHeadDto>>.Ok(rows, $"{rows.Count} letter head(s) found."));
    }

    /// <summary>
    /// Creates or updates a letter head using dbo.usp_SaveLetterHead (letterHeadId 0 = create). One per center +
    /// type (1 Lab Report, 2 Bill Receipt, 3 Sample Receipt; 409); paddings 0-500; image = base64 data URL.
    /// </summary>
    [HttpPost("saveLetterHead")]
    public async Task<IActionResult> SaveLetterHead([FromBody] SaveLetterHeadDto request) =>
        PrintSaveResult(await _printService.SaveLetterHeadAsync(request), "Letter head",
            code => code == -4 ? "typeId must be 1-3." : $"Center {request.CenterId} does not exist.");

    /// <summary>Report footer remarks using dbo.usp_GetReportFooterRemarkMaster.</summary>
    [HttpGet("getReportFooterRemarkMaster")]
    public async Task<IActionResult> GetReportFooterRemarkMaster()
    {
        var rows = (await _printService.GetFooterRemarksAsync()).ToList();
        return Ok(ApiResponse<IEnumerable<FooterRemarkDto>>.Ok(rows, $"{rows.Count} footer remark(s) found."));
    }

    /// <summary>
    /// Creates or updates a report footer remark using dbo.usp_SaveReportFooterRemark (remarkId 0 = create).
    /// testName unique (409); isActive 1 / 0 (also the Activate / Deactivate call).
    /// </summary>
    [HttpPost("saveReportFooterRemark")]
    public async Task<IActionResult> SaveReportFooterRemark([FromBody] SaveFooterRemarkDto request) =>
        PrintSaveResult(await _printService.SaveFooterRemarkAsync(request), "Footer remark", _ => "Invalid footer remark.");

    /// <summary>NABL logo mappings (with department / test names) using dbo.usp_GetNablLogoMapping. centerId optional.</summary>
    [HttpGet("getNablLogoMapping")]
    public async Task<IActionResult> GetNablLogoMapping([FromQuery] PrintCenterQueryDto query)
    {
        var rows = (await _printService.GetNablLogosAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<NablLogoDto>>.Ok(rows, $"{rows.Count} NABL logo setting(s) found."));
    }

    /// <summary>
    /// Saves a NABL logo mapping using dbo.usp_SaveNablLogoMapping: one per center + department + investigation
    /// (0 = every test); nablId 0 creates or updates that combination. The test must belong to the department (400).
    /// </summary>
    [HttpPost("saveNablLogoMapping")]
    public async Task<IActionResult> SaveNablLogoMapping([FromBody] SaveNablLogoDto request) =>
        PrintSaveResult(await _printService.SaveNablLogoAsync(request), "NABL logo setting",
            code => code switch
            {
                -4 => $"Department {request.DepartmentId} does not exist.",
                -5 => $"Investigation {request.InvestigationId} is not a test of department {request.DepartmentId}.",
                _ => $"Center {request.CenterId} does not exist."
            });

    /// <summary>
    /// A center's Lab Report Print Settings using dbo.usp_GetLabReportPrintSetting: only the overridden settings
    /// (key -> value); an empty object = every setting on its default.
    /// </summary>
    [HttpGet("getLabReportPrintSetting")]
    public async Task<IActionResult> GetLabReportPrintSetting([FromQuery] LabReportSettingQueryDto query)
    {
        var settings = await _printService.GetLabReportSettingAsync(query.CenterId!.Value);
        return Ok(ApiResponse<Dictionary<string, string>>.Ok(settings, $"{settings.Count} setting(s) overridden."));
    }

    /// <summary>
    /// Saves a center's Lab Report Print Settings using dbo.usp_SaveLabReportPrintSetting: settings = key -> value
    /// (empty values are dropped, i.e. use the default). 400 unknown center.
    /// </summary>
    [HttpPost("saveLabReportPrintSetting")]
    public async Task<IActionResult> SaveLabReportPrintSetting([FromBody] SaveLabReportSettingDto request) =>
        PrintSaveResult(await _printService.SaveLabReportSettingAsync(request), "Lab report print settings",
            code => code == -4 ? "settings is not valid." : $"Center {request.CenterId} does not exist.");

    /// <summary>
    /// Uploads an image from a rich-text (CKEditor) field, e.g. Print Settings > Header-Footer
    /// (multipart/form-data, field "file"). PNG / JPG / GIF / WebP, at most 5 MB, checked by its content (400 otherwise).
    /// The file is stored under wwwroot/uploads/editor/ and recorded in dbo.EditorImageMaster (dbo.usp_SaveEditorImage);
    /// data.url = its absolute URL, which the editor puts in the HTML (served as a static file).
    /// </summary>
    [HttpPost("uploadEditorImage")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadEditorImage(IFormFile? file)
    {
        if (file is null)
            return BadRequest(ApiResponse<object>.Fail("Choose an image to upload."));
        try
        {
            var saved = await _editorImageService.SaveAsync(file);
            var url = $"{Request.Scheme}://{Request.Host}{Request.PathBase}{saved.RelativeUrl}";
            return Ok(ApiResponse<object>.Ok(new { imageId = saved.ImageId, url }, "Image uploaded successfully."));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<object>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Deletes a Doctor Signature / Letter Head / Footer Remark / NABL Logo row using dbo.usp_DeletePrintSetting.
    /// kind = doctorSignature | letterHead | footerRemark | nablLogo; 404 when it does not exist.
    /// </summary>
    [HttpDelete("deletePrintSetting")]
    public async Task<IActionResult> DeletePrintSetting([FromQuery] DeletePrintSettingDto request) =>
        await _printService.DeleteAsync(request)
            ? Ok(ApiResponse<object>.Ok(null, "Deleted successfully."))
            : NotFound(ApiResponse<object>.Fail("The record was not found."));
}
