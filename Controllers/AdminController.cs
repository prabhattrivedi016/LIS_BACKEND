using LisBackend.Extensions;
using LisBackend.Models.Common;
using LisBackend.Models.DTOs.CenterConfiguration;
using LisBackend.Models.DTOs.CenterMaster;
using LisBackend.Models.DTOs.CenterSettingsMaster;
using LisBackend.Models.DTOs.CollectionAreaMaster;
using LisBackend.Models.DTOs.DepartmentMaster;
using LisBackend.Models.DTOs.DiscountApprovalMaster;
using LisBackend.Models.DTOs.DoctorMaster;
using LisBackend.Models.DTOs.FieldBoyMaster;
using LisBackend.Models.DTOs.Navigation;
using LisBackend.Models.DTOs.PanelMaster;
using LisBackend.Models.DTOs.PaymentModeMaster;
using LisBackend.Models.DTOs.ProMaster;
using LisBackend.Models.DTOs.RateListMaster;
using LisBackend.Models.DTOs.ReferDoctorMaster;
using LisBackend.Models.DTOs.ReferLabMaster;
using LisBackend.Models.DTOs.RoleMaster;
using LisBackend.Models.DTOs.SalesMaster;
using LisBackend.Models.DTOs.SequenceMaster;
using LisBackend.Models.DTOs.UserAuthorization;
using LisBackend.Models.DTOs.UserGroupMaster;
using LisBackend.Models.DTOs.UserMaster;
using LisBackend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace LisBackend.Controllers;

/// <summary>
/// Masters. Every action needs the access token from api/User/userLogin (401 without one):
/// the token's user is saved as createdBy / modifiedBy by every write.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly ICenterMasterService _centerService;
    private readonly IUserMasterService _userService;
    private readonly IRateListMasterService _rateListService;
    private readonly IPaymentModeMasterService _paymentModeService;
    private readonly ISequenceMasterService _sequenceService;
    private readonly ISalesMasterService _salesService;
    private readonly IPanelMasterService _panelService;
    private readonly ICenterSettingsMasterService _centerSettingsService;
    private readonly IRoleMasterService _roleService;
    private readonly IDoctorOptionService _doctorOptionService;
    private readonly IDoctorMasterService _doctorService;
    private readonly IProMasterService _proService;
    private readonly IReferDoctorMasterService _referDoctorService;
    private readonly IUserGroupMasterService _userGroupService;
    private readonly IReferLabMasterService _referLabService;
    private readonly IFieldBoyMasterService _fieldBoyService;
    private readonly ICollectionAreaMasterService _collectionAreaService;
    private readonly IDepartmentMasterService _departmentService;
    private readonly IDiscountApprovalMasterService _discountApprovalService;
    private readonly INavigationService _navigationService;
    private readonly IUserAuthorizationService _userAuthorizationService;
    private readonly ICenterConfigurationService _centerConfigurationService;

    public AdminController(
        ICenterMasterService centerService,
        IUserMasterService userService,
        IRateListMasterService rateListService,
        IPaymentModeMasterService paymentModeService,
        ISequenceMasterService sequenceService,
        ISalesMasterService salesService,
        IPanelMasterService panelService,
        ICenterSettingsMasterService centerSettingsService,
        IRoleMasterService roleService,
        IDoctorOptionService doctorOptionService,
        IDoctorMasterService doctorService,
        IProMasterService proService,
        IReferDoctorMasterService referDoctorService,
        IUserGroupMasterService userGroupService,
        IReferLabMasterService referLabService,
        IFieldBoyMasterService fieldBoyService,
        ICollectionAreaMasterService collectionAreaService,
        IDepartmentMasterService departmentService,
        IDiscountApprovalMasterService discountApprovalService,
        INavigationService navigationService,
        IUserAuthorizationService userAuthorizationService,
        ICenterConfigurationService centerConfigurationService)
    {
        _centerService = centerService;
        _userService = userService;
        _rateListService = rateListService;
        _paymentModeService = paymentModeService;
        _sequenceService = sequenceService;
        _salesService = salesService;
        _panelService = panelService;
        _centerSettingsService = centerSettingsService;
        _roleService = roleService;
        _doctorOptionService = doctorOptionService;
        _doctorService = doctorService;
        _proService = proService;
        _referDoctorService = referDoctorService;
        _userGroupService = userGroupService;
        _referLabService = referLabService;
        _fieldBoyService = fieldBoyService;
        _collectionAreaService = collectionAreaService;
        _departmentService = departmentService;
        _discountApprovalService = discountApprovalService;
        _navigationService = navigationService;
        _userAuthorizationService = userAuthorizationService;
        _centerConfigurationService = centerConfigurationService;
    }



    /// <summary>
    /// Gets center details using dbo.usp_GetCenterDetails.
    /// All filters come from the query string; leave them out to get every center.
    /// isActive: 1 = active, 0 = inactive.
    /// isHomeCenter: 1 = home centers (no homeCenterId), 0 = collection centers.
    /// Filters combine (AND): send any one, any two, or all three.
    /// </summary>
    [HttpGet("getCenterMaster")]
    public async Task<IActionResult> GetCenterDetails([FromQuery] CenterDetailsQueryDto query)
    {
        var centers = (await _centerService.GetCenterDetailsAsync(query)).ToList();

        if (query.CenterId.HasValue && centers.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Center {query.CenterId} not found."));

        return Ok(ApiResponse<IEnumerable<CenterDetailsDto>>.Ok(centers, $"{centers.Count} center(s) found."));
    }

    /// <summary>
    /// Searches centers using dbo.usp_SearchCenterMaster.
    /// HTTP method is QUERY (safe, read-only, filters in the JSON body).
    /// Every filter is optional. fromDate/toDate (yyyy-MM-dd) filter on createdOn, both days included.
    /// centerName, centerCode, address, pincode, email, contact = contains match;
    /// isActive (1/0) and centerType = exact match.
    /// </summary>
    [AcceptVerbs("QUERY", Route = "searchCenterMaster")]
    [Consumes("application/json")]
    public async Task<IActionResult> SearchCenterMaster(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SearchCenterMasterQueryDto? query)
    {
        // Empty body = no filters = all centers.
        var centers = (await _centerService.SearchCenterMasterAsync(query ?? new SearchCenterMasterQueryDto())).ToList();
        return Ok(ApiResponse<IEnumerable<CenterDetailsDto>>.Ok(centers, $"{centers.Count} center(s) found."));
    }

    /// <summary>
    /// Activates or deactivates a center using dbo.usp_UpdateCenterStatus.
    /// Both values come from the query string. isActive: 1 = active, 0 = inactive.
    /// </summary>
    [HttpPatch("updateCenterMasterStatus")]
    public async Task<IActionResult> UpdateCenterStatus([FromQuery] CenterStatusUpdateDto request)
    {
        var updated = await _centerService.UpdateCenterStatusAsync(request);

        if (!updated)
            return NotFound(ApiResponse<object>.Fail($"Center {request.CenterId} not found."));

        var status = request.IsActive == 1 ? "activated" : "deactivated";
        return Ok(ApiResponse<object>.Ok(null, $"Center {request.CenterId} {status} successfully."));
    }

    /// <summary>
    /// Creates or updates a center using dbo.usp_CreateUpdateCenterMaster.
    /// Send centerId = 0 to create a new center, or an existing centerId to update it.
    /// isActive: 1 = active, 0 = inactive.
    /// </summary>
    [HttpPost("createUpdateCenterMaster")]
    public async Task<IActionResult> CreateUpdateCenterMaster([FromBody] CreateUpdateCenterMasterDto request)
    {
        var result = await _centerService.CreateUpdateCenterAsync(request);
        var data = new { centerId = result.CenterId };

        return result.Result switch
        {
            CenterSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Center created successfully.")),
            CenterSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, $"Center {result.CenterId} updated successfully.")),
            CenterSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Center {request.CenterId} not found.")),
            CenterSaveStatus.InvalidHomeCenter => BadRequest(ApiResponse<object>.Fail($"Home center {request.HomeCenterId} is not another existing center.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateCenterMaster."))
        };
    }

    /// <summary>
    /// Center Configuration: the center's extra settings (GSTIN, max discount, round-off, back-date booking,
    /// home collection, WhatsApp, auto-send report, critical value alert + mobile, print switches, watermark,
    /// footer note) and its working hours, using dbo.usp_GetCenterConfiguration. data = null when nothing is saved.
    /// (Rate type, owner, PAN, amounts, sequences and access flags are getCenterSetting.)
    /// </summary>
    [HttpGet("getCenterConfiguration")]
    public async Task<IActionResult> GetCenterConfiguration([FromQuery] CenterConfigurationQueryDto query)
    {
        var configuration = await _centerConfigurationService.GetAsync(query.CenterId!.Value);
        return Ok(ApiResponse<CenterConfigurationDto?>.Ok(configuration,
            configuration is null ? "Nothing saved for this center yet." : "Center configuration found."));
    }

    /// <summary>
    /// Creates or updates a center's configuration and working hours using dbo.usp_SaveCenterConfiguration
    /// (one row per center; workingHours replaces the days sent, dayOfWeek 1 = Monday). Flags 1 / 0.
    /// 400 unknown center or invalid working hours.
    /// </summary>
    [HttpPost("saveCenterConfiguration")]
    public async Task<IActionResult> SaveCenterConfiguration([FromBody] CenterConfigurationDto request)
    {
        var result = await _centerConfigurationService.SaveAsync(request);
        return result switch
        {
            1 => Ok(ApiResponse<object>.Ok(null, "Center configuration saved successfully.")),
            2 => Ok(ApiResponse<object>.Ok(null, "Center configuration updated successfully.")),
            -1 => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            _ => BadRequest(ApiResponse<object>.Fail("Working hours are not valid: an open day must close after it opens."))
        };
    }

    /// <summary>
    /// Center Configuration > Users: the users who can log in to the center, using dbo.usp_SaveCenterUserMapping
    /// (adds the center to their activeInCenters and removes it from everyone else). 400 unknown center / user.
    /// </summary>
    [HttpPost("saveCenterUserMapping")]
    public async Task<IActionResult> SaveCenterUserMapping([FromBody] SaveCenterUserMappingDto request)
    {
        var result = await _centerConfigurationService.SaveUserMappingAsync(request);
        return result switch
        {
            1 => Ok(ApiResponse<object>.Ok(null, $"{request.UserIds?.Count ?? 0} user(s) mapped to the center.")),
            -1 => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            _ => BadRequest(ApiResponse<object>.Fail("userIds has a user that does not exist."))
        };
    }

    /// <summary>
    /// Gets users using dbo.usp_GetUserMaster.
    /// Filters come from the query string; leave them out to get every user.
    /// isActive: 1 = active, 0 = inactive. Password hashes are never returned.
    /// </summary>
    [HttpGet("getUserMaster")]
    public async Task<IActionResult> GetUserMaster([FromQuery] UserMasterQueryDto query)
    {
        var users = (await _userService.GetUserMasterAsync(query)).ToList();

        if (query.UserId.HasValue && users.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"User {query.UserId} not found."));

        return Ok(ApiResponse<IEnumerable<UserMasterDto>>.Ok(users, $"{users.Count} user(s) found."));
    }

    /// <summary>
    /// Searches users using dbo.usp_SearchUserMaster.
    /// HTTP method is QUERY (filters in the JSON body). Every filter is optional.
    /// fromDate/toDate (yyyy-MM-dd) filter on createdOn, both days included.
    /// name, userName, contact, email, address = contains match;
    /// gender, isActive (1/0) and loginType = exact match.
    /// </summary>
    [AcceptVerbs("QUERY", Route = "searchUserMaster")]
    [Consumes("application/json")]
    public async Task<IActionResult> SearchUserMaster(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SearchUserMasterQueryDto? query)
    {
        // Empty body = no filters = all users.
        var users = (await _userService.SearchUserMasterAsync(query ?? new SearchUserMasterQueryDto())).ToList();
        return Ok(ApiResponse<IEnumerable<UserMasterDto>>.Ok(users, $"{users.Count} user(s) found."));
    }

    /// <summary>
    /// Activates or deactivates a user using dbo.usp_UpdateUserStatus.
    /// Both values come from the query string. isActive: 1 = active, 0 = inactive.
    /// </summary>
    [HttpPatch("updateUserMasterStatus")]
    public async Task<IActionResult> UpdateUserStatus([FromQuery] UserStatusUpdateDto request)
    {
        var ipAddress = HttpContext.GetClientIpAddress();
        var updated = await _userService.UpdateUserStatusAsync(request, ipAddress);

        if (!updated)
            return NotFound(ApiResponse<object>.Fail($"User {request.UserId} not found."));

        var status = request.IsActive == 1 ? "activated" : "deactivated";
        return Ok(ApiResponse<object>.Ok(null, $"User {request.UserId} {status} successfully."));
    }

    /// <summary>
    /// Creates or updates a user using dbo.usp_CreateUpdateUserMaster.
    /// Send userId = 0 to create a new user, or an existing userId to update it.
    /// password is required when creating; on update leave it empty to keep the current one
    /// (same for profilePassword). loginType = PickListMaster id (getPickListMaster?fieldName=loginType).
    /// isActive: 1 = active, 0 = inactive.
    /// </summary>
    [HttpPost("createUpdateUserMaster")]
    public async Task<IActionResult> CreateUpdateUserMaster([FromBody] CreateUpdateUserMasterDto request)
    {
        var ipAddress = HttpContext.GetClientIpAddress();
        var result = await _userService.CreateUpdateUserAsync(request, ipAddress);
        var data = new { userId = result.UserId };

        return result.Result switch
        {
            UserSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "User created successfully.")),
            UserSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, $"User {result.UserId} updated successfully.")),
            UserSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"User {request.UserId} not found.")),
            UserSaveStatus.InvalidLoginType => BadRequest(ApiResponse<object>.Fail($"loginType {request.LoginType} is not a valid login type.")),
            UserSaveStatus.PasswordRequired => BadRequest(ApiResponse<object>.Fail("password is required when creating a user.")),
            UserSaveStatus.UnknownCenter => BadRequest(ApiResponse<object>.Fail($"activeInCenters '{request.ActiveInCenters}' has a center that does not exist.")),
            UserSaveStatus.InvalidGender => BadRequest(ApiResponse<object>.Fail($"gender '{request.Gender}' is not a value of the gender pick list.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateUserMaster."))
        };
    }

    /// <summary>
    /// Gets rate lists using dbo.usp_GetRateListMaster.
    /// Filters come from the query string; leave them out to get every rate list.
    /// centerId: only that center's rate lists. isActive: 1 = active, 0 = inactive.
    /// </summary>
    [HttpGet("getRateListMaster")]
    public async Task<IActionResult> GetRateListMaster([FromQuery] RateListMasterQueryDto query)
    {
        var rateLists = (await _rateListService.GetRateListMasterAsync(query)).ToList();

        if (query.RateListId.HasValue && rateLists.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Rate list {query.RateListId} not found."));

        return Ok(ApiResponse<IEnumerable<RateListMasterDto>>.Ok(rateLists, $"{rateLists.Count} rate list(s) found."));
    }

    /// <summary>
    /// Rate list dropdown (e.g. "Follow Rate List" on Panel Master) using dbo.usp_GetRateListDropdown.
    /// Returns only the ACTIVE rate lists of the branch the user logged in to — the branch is read
    /// from the access token (centerId claim), so no parameters are sent.
    /// </summary>
    [HttpGet("getRateListDropdown")]
    public async Task<IActionResult> GetRateListDropdown()
    {
        var rateLists = (await _rateListService.GetActiveBranchRateListsAsync())?.ToList();

        if (rateLists is null)
            return Unauthorized(ApiResponse<object>.Fail("No branch in the access token. Please log in again."));

        return Ok(ApiResponse<IEnumerable<RateListDropdownDto>>.Ok(rateLists, $"{rateLists.Count} rate list(s) found."));
    }

    /// <summary>
    /// Creates or updates a rate list using dbo.usp_CreateUpdateRateListMaster.
    /// Send rateListId = 0 to create a new rate list, or an existing rateListId to update it.
    /// centerId = the center the rate list belongs to (must exist).
    /// rateListName must be unique within that center. isActive: 1 = active, 0 = inactive.
    /// </summary>
    [HttpPost("createUpdateRateListMaster")]
    public async Task<IActionResult> CreateUpdateRateListMaster([FromBody] CreateUpdateRateListMasterDto request)
    {
        var result = await _rateListService.CreateUpdateRateListAsync(request);
        var data = new { rateListId = result.RateListId };

        return result.Result switch
        {
            RateListSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Rate list created successfully.")),
            RateListSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, $"Rate list {result.RateListId} updated successfully.")),
            RateListSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Rate list {request.RateListId} not found.")),
            RateListSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateRateListMaster."))
        };
    }

    /// <summary>
    /// Gets payment modes using dbo.usp_GetPaymentModeMaster.
    /// Filters come from the query string; leave them out to get every payment mode.
    /// centerId: only that center's payment modes. isActive: 1 = active, 0 = inactive.
    /// Each row has paymentModeTypeName (the payModeType pick list text).
    /// </summary>
    [HttpGet("getPaymentModeMaster")]
    public async Task<IActionResult> GetPaymentModeMaster([FromQuery] PaymentModeMasterQueryDto query)
    {
        var paymentModes = (await _paymentModeService.GetPaymentModeMasterAsync(query)).ToList();

        if (query.PaymentModeId.HasValue && paymentModes.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Payment mode {query.PaymentModeId} not found."));

        return Ok(ApiResponse<IEnumerable<PaymentModeMasterDto>>.Ok(paymentModes, $"{paymentModes.Count} payment mode(s) found."));
    }

    /// <summary>
    /// Creates or updates a payment mode using dbo.usp_CreateUpdatePaymentModeMaster.
    /// Send paymentModeId = 0 to create a new payment mode, or an existing paymentModeId to update it.
    /// centerId = the center the payment mode belongs to (must exist).
    /// paymentModeTypeId = PickListMaster id (getPickListMaster?fieldName=payModeType).
    /// paymentModeName must be unique within that center.
    /// isRefundAllowed and isActive: 1 / 0.
    /// </summary>
    [HttpPost("createUpdatePaymentModeMaster")]
    public async Task<IActionResult> CreateUpdatePaymentModeMaster([FromBody] CreateUpdatePaymentModeMasterDto request)
    {
        var result = await _paymentModeService.CreateUpdatePaymentModeAsync(request);
        var data = new { paymentModeId = result.PaymentModeId };

        return result.Result switch
        {
            PaymentModeSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Payment mode created successfully.")),
            PaymentModeSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, $"Payment mode {result.PaymentModeId} updated successfully.")),
            PaymentModeSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Payment mode {request.PaymentModeId} not found.")),
            PaymentModeSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            PaymentModeSaveStatus.InvalidPaymentModeType => BadRequest(ApiResponse<object>.Fail($"paymentModeTypeId {request.PaymentModeTypeId} is not a valid pay type.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdatePaymentModeMaster."))
        };
    }

    /// <summary>
    /// Gets number sequences (UHID, Bill, Receipt, ...) using dbo.usp_GetSequenceMaster.
    /// Filters come from the query string; leave them out to get every sequence.
    /// centerId: only that center's sequences. isActive: 1 = active, 0 = inactive.
    /// </summary>
    [HttpGet("getSequenceMaster")]
    public async Task<IActionResult> GetSequenceMaster([FromQuery] SequenceMasterQueryDto query)
    {
        var sequences = (await _sequenceService.GetSequenceMasterAsync(query)).ToList();

        if (query.SequenceId.HasValue && sequences.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Sequence {query.SequenceId} not found."));

        return Ok(ApiResponse<IEnumerable<SequenceMasterDto>>.Ok(sequences, $"{sequences.Count} sequence(s) found."));
    }

    /// <summary>
    /// Creates or updates a number sequence using dbo.usp_CreateUpdateSequenceMaster.
    /// Send sequenceId = 0 to create a new sequence, or an existing sequenceId to update it.
    /// centerId = the center the sequence belongs to (must exist); name must be unique within that center.
    /// fyFormatId: 0 = none, 1 = year (2027), 2 = session (26-27); fyFormat = that selected value. Separators: "/", "-" or "".
    /// isActive: 1 = active, 0 = inactive. The client IP is saved as ipAddress.
    /// </summary>
    [HttpPost("createUpdateSequenceMaster")]
    public async Task<IActionResult> CreateUpdateSequenceMaster([FromBody] CreateUpdateSequenceMasterDto request)
    {
        var ipAddress = HttpContext.GetClientIpAddress();
        var result = await _sequenceService.CreateUpdateSequenceAsync(request, ipAddress);
        var data = new { sequenceId = result.SequenceId };

        return result.Result switch
        {
            SequenceSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Sequence created successfully.")),
            SequenceSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, $"Sequence {result.SequenceId} updated successfully.")),
            SequenceSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Sequence {request.SequenceId} not found.")),
            SequenceSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateSequenceMaster."))
        };
    }

    /// <summary>
    /// Gets sales persons using dbo.usp_GetSalesMaster.
    /// Filters come from the query string; leave them out to get every sales person.
    /// centerId: only that center's sales persons. isActive: 1 = active, 0 = inactive.
    /// </summary>
    [HttpGet("getSalesMaster")]
    public async Task<IActionResult> GetSalesMaster([FromQuery] SalesMasterQueryDto query)
    {
        var sales = (await _salesService.GetSalesMasterAsync(query)).ToList();

        if (query.SalesId.HasValue && sales.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Sales person {query.SalesId} not found."));

        return Ok(ApiResponse<IEnumerable<SalesMasterDto>>.Ok(sales, $"{sales.Count} sales person(s) found."));
    }

    /// <summary>
    /// Creates or updates a sales person using dbo.usp_CreateUpdateSalesMaster.
    /// Send salesId = 0 to create, or an existing salesId to update.
    /// centerId = the center the sales person belongs to (must exist); salesCode must be unique within that center.
    /// mobile / email are optional; isMobileVerified / isEmailVerified / isActive: 1 / 0
    /// (a verified flag is saved as 0 when its value is empty). The client IP is saved as ipAddress.
    /// </summary>
    [HttpPost("createUpdateSalesMaster")]
    public async Task<IActionResult> CreateUpdateSalesMaster([FromBody] CreateUpdateSalesMasterDto request)
    {
        var ipAddress = HttpContext.GetClientIpAddress();
        var result = await _salesService.CreateUpdateSalesAsync(request, ipAddress);
        var data = new { salesId = result.SalesId };

        return result.Result switch
        {
            SalesSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Sales person created successfully.")),
            SalesSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, $"Sales person {result.SalesId} updated successfully.")),
            SalesSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Sales person {request.SalesId} not found.")),
            SalesSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateSalesMaster."))
        };
    }

    /// <summary>
    /// Gets panels using dbo.usp_GetPanelMaster.
    /// Filters come from the query string; leave them out to get every panel.
    /// centerId: only that center's panels. isActive: 1 = active, 0 = inactive.
    /// allowedPaymentModes / activeInCenters are comma separated ids, e.g. "1,2,3".
    /// </summary>
    [HttpGet("getPanelMaster")]
    public async Task<IActionResult> GetPanelMaster([FromQuery] PanelMasterQueryDto query)
    {
        var panels = (await _panelService.GetPanelMasterAsync(query)).ToList();

        if (query.PanelId.HasValue && panels.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Panel {query.PanelId} not found."));

        return Ok(ApiResponse<IEnumerable<PanelMasterDto>>.Ok(panels, $"{panels.Count} panel(s) found."));
    }

    /// <summary>
    /// Creates or updates a panel using dbo.usp_CreateUpdatePanelMaster.
    /// Send panelId = 0 to create, or an existing panelId to update.
    /// centerId = the center the panel belongs to; panelName and panelCode are unique within it (409).
    /// rateListId = an active rate list of the same center (options from getRateListDropdown; its name is saved as rateListName).
    /// allowedPaymentModes = payment mode ids, activeInCenters = center ids, both comma separated ("1,2,3").
    /// isActive: 1 = active, 0 = inactive.
    /// </summary>
    [HttpPost("createUpdatePanelMaster")]
    public async Task<IActionResult> CreateUpdatePanelMaster([FromBody] CreateUpdatePanelMasterDto request)
    {
        var result = await _panelService.CreateUpdatePanelAsync(request);
        var data = new { panelId = result.PanelId };

        return result.Result switch
        {
            PanelSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Panel created successfully.")),
            PanelSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, $"Panel {result.PanelId} updated successfully.")),
            PanelSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Panel {request.PanelId} not found.")),
            PanelSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            PanelSaveStatus.InvalidRateList => BadRequest(ApiResponse<object>.Fail($"Rate list {request.RateListId} is not an active rate list of center {request.CenterId}.")),
            PanelSaveStatus.UnknownPaymentMode => BadRequest(ApiResponse<object>.Fail($"allowedPaymentModes '{request.AllowedPaymentModes}' has a payment mode that does not exist.")),
            PanelSaveStatus.UnknownActiveCenter => BadRequest(ApiResponse<object>.Fail($"activeInCenters '{request.ActiveInCenters}' has a center that does not exist.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdatePanelMaster."))
        };
    }

    /// <summary>
    /// Gets center settings (Center Settings screen) using dbo.usp_GetCenterSettingsMaster.
    /// Filters come from the query string; leave them out to get every center's settings.
    /// centerId: that center's settings (an empty list when it has none saved yet).
    /// dealDocument is the saved file as a base64 data URL.
    /// </summary>
    [HttpGet("getCenterSetting")]
    public async Task<IActionResult> GetCenterSetting([FromQuery] CenterSettingsMasterQueryDto query)
    {
        var settings = (await _centerSettingsService.GetCenterSettingsAsync(query)).ToList();

        if (query.CenterSettingId.HasValue && settings.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Center setting {query.CenterSettingId} not found."));

        return Ok(ApiResponse<IEnumerable<CenterSettingsMasterDto>>.Ok(settings, $"{settings.Count} center setting(s) found."));
    }

    /// <summary>
    /// Creates or updates a center's settings using dbo.usp_CreateUpdateCenterSettingsMaster.
    /// One row per center, matched by centerId: created the first time, updated after that.
    /// rateTypeId = an active panel of the center or active in it; salesExecutiveId (optional) = a sales person
    /// of the center; settlementTypeId = getPickListMaster?fieldName=settlementType; uhid / bill / receipt
    /// sequence ids = the center's sequences of that type. dealDocument = base64 data URL
    /// (null = keep the saved one, "" = remove it). Flags (is*) are 1 / 0.
    /// </summary>
    [HttpPost("createUpdateCenterSetting")]
    public async Task<IActionResult> CreateUpdateCenterSetting([FromBody] CreateUpdateCenterSettingsMasterDto request)
    {
        var result = await _centerSettingsService.CreateUpdateCenterSettingsAsync(request);
        var data = new { centerSettingId = result.CenterSettingId };

        return result.Result switch
        {
            CenterSettingsSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Center settings saved successfully.")),
            CenterSettingsSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "Center settings updated successfully.")),
            CenterSettingsSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            CenterSettingsSaveStatus.InvalidRateType => BadRequest(ApiResponse<object>.Fail($"Rate type {request.RateTypeId} is not an active panel of center {request.CenterId}.")),
            CenterSettingsSaveStatus.InvalidSalesExecutive => BadRequest(ApiResponse<object>.Fail($"Sales executive {request.SalesExecutiveId} is not a sales person of center {request.CenterId}.")),
            CenterSettingsSaveStatus.InvalidSettlementType => BadRequest(ApiResponse<object>.Fail($"settlementTypeId {request.SettlementTypeId} is not a valid settlement type.")),
            CenterSettingsSaveStatus.InvalidUhidSequence => BadRequest(ApiResponse<object>.Fail($"uhidSequenceId {request.UhidSequenceId} is not a UHID sequence of center {request.CenterId}.")),
            CenterSettingsSaveStatus.InvalidBillSequence => BadRequest(ApiResponse<object>.Fail($"billSequenceId {request.BillSequenceId} is not a Bill sequence of center {request.CenterId}.")),
            CenterSettingsSaveStatus.InvalidReceiptSequence => BadRequest(ApiResponse<object>.Fail($"receiptSequenceId {request.ReceiptSequenceId} is not a Receipt sequence of center {request.CenterId}.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateCenterSettingsMaster."))
        };
    }

    /// <summary>
    /// Gets roles using dbo.usp_GetRoleMaster.
    /// Filters come from the query string; leave them out to get every role.
    /// centerId: roles created in that center or active in it (mappingCenters). isActive: 1 = active, 0 = inactive.
    /// mappingCenters is comma separated center ids, e.g. "1,4"; faIconClass = the icon's image file name.
    /// </summary>
    [HttpGet("getRoleMaster")]
    public async Task<IActionResult> GetRoleMaster([FromQuery] RoleMasterQueryDto query)
    {
        var roles = (await _roleService.GetRoleMasterAsync(query)).ToList();

        if (query.RoleId.HasValue && roles.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Role {query.RoleId} not found."));

        return Ok(ApiResponse<IEnumerable<RoleMasterDto>>.Ok(roles, $"{roles.Count} role(s) found."));
    }

    /// <summary>
    /// Creates or updates a role using dbo.usp_CreateUpdateRoleMaster.
    /// Send roleId = 0 to create, or an existing roleId to update.
    /// centerId = the center the role is created in (kept on update); roleName is unique (409).
    /// mappingCenters = center ids the role is active in ("1,4"); faIconId = an active icon from getFaIconMaster
    /// (its name and class are saved with the role). isActive: 1 = active, 0 = inactive (no separate status API).
    /// </summary>
    [HttpPost("createUpdateRole")]
    public async Task<IActionResult> CreateUpdateRole([FromBody] CreateUpdateRoleMasterDto request)
    {
        var result = await _roleService.CreateUpdateRoleAsync(request);
        var data = new { roleId = result.RoleId };

        return result.Result switch
        {
            RoleSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Role created successfully.")),
            RoleSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, $"Role {result.RoleId} updated successfully.")),
            RoleSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Role {request.RoleId} not found.")),
            RoleSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            RoleSaveStatus.InvalidIcon => BadRequest(ApiResponse<object>.Fail($"faIconId {request.FaIconId} is not an active icon.")),
            RoleSaveStatus.UnknownMappingCenter => BadRequest(ApiResponse<object>.Fail($"mappingCenters '{request.MappingCenters}' has a center that does not exist.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateRoleMaster."))
        };
    }

    /// <summary>
    /// Role icons (Role Master "Role Icon" picker) using dbo.usp_GetFaIconMaster.
    /// faIconClass = the image file name in the frontend (src/assets/roleIcons, webp). isActive: 1 / 0 (optional).
    /// </summary>
    [HttpGet("getFaIconMaster")]
    public async Task<IActionResult> GetFaIconMaster([FromQuery] FaIconMasterQueryDto query)
    {
        var icons = (await _roleService.GetFaIconMasterAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<FaIconMasterDto>>.Ok(icons, $"{icons.Count} icon(s) found."));
    }

    /// <summary>
    /// Doctor specializations (Doctor Master "Specialization" dropdown) using dbo.usp_GetDoctorSpecializationMaster.
    /// Filters are optional: specializationId, isActive (1 = active, 0 = inactive).
    /// </summary>
    [HttpGet("getDoctorSpecializationMaster")]
    public async Task<IActionResult> GetDoctorSpecializationMaster([FromQuery] DoctorSpecializationQueryDto query)
    {
        var rows = (await _doctorOptionService.GetSpecializationsAsync(query)).ToList();

        if (query.SpecializationId.HasValue && rows.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Specialization {query.SpecializationId} not found."));

        return Ok(ApiResponse<IEnumerable<DoctorSpecializationDto>>.Ok(rows, $"{rows.Count} specialization(s) found."));
    }

    /// <summary>
    /// Creates or updates a doctor specialization using dbo.usp_CreateUpdateDoctorSpecializationMaster.
    /// specializationId = 0 creates, &gt; 0 updates (404 unknown). specializationName is unique (409). isActive: 1 / 0.
    /// </summary>
    [HttpPost("createUpdateDoctorSpecialization")]
    public async Task<IActionResult> CreateUpdateDoctorSpecialization([FromBody] CreateUpdateDoctorSpecializationDto request)
    {
        var result = await _doctorOptionService.CreateUpdateSpecializationAsync(request);
        var data = new { specializationId = result.SpecializationId };

        return result.Result switch
        {
            DoctorOptionSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Specialization created successfully.")),
            DoctorOptionSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "Specialization updated successfully.")),
            DoctorOptionSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Specialization {request.SpecializationId} not found.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateDoctorSpecializationMaster."))
        };
    }

    /// <summary>
    /// Doctor departments (Doctor Master "Department" dropdown) using dbo.usp_GetDoctorDepartmentMaster.
    /// Filters are optional: departmentId, isActive (1 = active, 0 = inactive).
    /// </summary>
    [HttpGet("getDoctorDepartmentMaster")]
    public async Task<IActionResult> GetDoctorDepartmentMaster([FromQuery] DoctorDepartmentQueryDto query)
    {
        var rows = (await _doctorOptionService.GetDepartmentsAsync(query)).ToList();

        if (query.DepartmentId.HasValue && rows.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Department {query.DepartmentId} not found."));

        return Ok(ApiResponse<IEnumerable<DoctorDepartmentDto>>.Ok(rows, $"{rows.Count} department(s) found."));
    }

    /// <summary>
    /// Creates or updates a doctor department using dbo.usp_CreateUpdateDoctorDepartmentMaster.
    /// departmentId = 0 creates, &gt; 0 updates (404 unknown). departmentName is unique (409). isActive: 1 / 0.
    /// </summary>
    [HttpPost("createUpdateDoctorDepartment")]
    public async Task<IActionResult> CreateUpdateDoctorDepartment([FromBody] CreateUpdateDoctorDepartmentDto request)
    {
        var result = await _doctorOptionService.CreateUpdateDepartmentAsync(request);
        var data = new { departmentId = result.DepartmentId };

        return result.Result switch
        {
            DoctorOptionSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Department created successfully.")),
            DoctorOptionSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "Department updated successfully.")),
            DoctorOptionSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Department {request.DepartmentId} not found.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateDoctorDepartmentMaster."))
        };
    }

    /// <summary>
    /// "Send Report Copy Via" options (Doctor Master) using dbo.usp_GetSendReportCopyMaster.
    /// Filters are optional: sendReportId, isActive (1 = active, 0 = inactive).
    /// </summary>
    [HttpGet("getSendReportCopyMaster")]
    public async Task<IActionResult> GetSendReportCopyMaster([FromQuery] SendReportCopyQueryDto query)
    {
        var rows = (await _doctorOptionService.GetSendReportCopiesAsync(query)).ToList();

        if (query.SendReportId.HasValue && rows.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Report copy option {query.SendReportId} not found."));

        return Ok(ApiResponse<IEnumerable<SendReportCopyDto>>.Ok(rows, $"{rows.Count} report copy option(s) found."));
    }

    /// <summary>
    /// Creates or updates a "Send Report Copy Via" option using dbo.usp_CreateUpdateSendReportCopyMaster.
    /// sendReportId = 0 creates, &gt; 0 updates (404 unknown). reportName is unique (409). isActive: 1 / 0.
    /// </summary>
    [HttpPost("createUpdateSendReportCopy")]
    public async Task<IActionResult> CreateUpdateSendReportCopy([FromBody] CreateUpdateSendReportCopyDto request)
    {
        var result = await _doctorOptionService.CreateUpdateSendReportCopyAsync(request);
        var data = new { sendReportId = result.SendReportId };

        return result.Result switch
        {
            DoctorOptionSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Report copy option created successfully.")),
            DoctorOptionSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "Report copy option updated successfully.")),
            DoctorOptionSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Report copy option {request.SendReportId} not found.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateSendReportCopyMaster."))
        };
    }

    /// <summary>
    /// Gets doctors (Doctor Master) using dbo.usp_GetDoctorMaster.
    /// Filters are optional: doctorId, centerId (created in or active in that center), isActive (1 / 0).
    /// sendReportCopyVia / activeInCenters are comma separated ids; doctorPhoto / doctorSignature are
    /// base64 data URLs. The password is never returned.
    /// </summary>
    [HttpGet("getDoctorMaster")]
    public async Task<IActionResult> GetDoctorMaster([FromQuery] DoctorMasterQueryDto query)
    {
        var doctors = (await _doctorService.GetDoctorMasterAsync(query)).ToList();

        if (query.DoctorId.HasValue && doctors.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Doctor {query.DoctorId} not found."));

        return Ok(ApiResponse<IEnumerable<DoctorMasterDto>>.Ok(doctors, $"{doctors.Count} doctor(s) found."));
    }

    /// <summary>
    /// Creates or updates a doctor using dbo.usp_CreateUpdateDoctorMaster.
    /// doctorId = 0 creates, &gt; 0 updates (404 unknown). centerId = the logged-in center (kept on update).
    /// titleId = getPickListMaster?fieldName=title; gender = a gender pick-list value; specializationId /
    /// departmentId = their masters (names copied); contact is required (10 digits).
    /// doctorName + contact are unique within the doctor's center (409).
    /// sendReportCopyVia / activeInCenters = comma separated ids. doctorPhoto / doctorSignature = base64.
    /// isCreateLogin 1 needs userName (unique among doctors and users, 409) and a password when the doctor
    /// has none yet; the password is hashed (PBKDF2). Empty password on update = keep it.
    /// isActive / canApproveLabReport / isCreateLogin: 1 / 0 (no separate status API).
    /// </summary>
    [HttpPost("createUpdateDoctorMaster")]
    public async Task<IActionResult> CreateUpdateDoctorMaster([FromBody] CreateUpdateDoctorMasterDto request)
    {
        var result = await _doctorService.CreateUpdateDoctorAsync(request);
        var data = new { doctorId = result.DoctorId };

        return result.Result switch
        {
            DoctorSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Doctor created successfully.")),
            DoctorSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, $"Doctor {result.DoctorId} updated successfully.")),
            DoctorSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Doctor {request.DoctorId} not found.")),
            DoctorSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            DoctorSaveStatus.InvalidTitle => BadRequest(ApiResponse<object>.Fail($"titleId {request.TitleId} is not a value of the title pick list.")),
            DoctorSaveStatus.InvalidGender => BadRequest(ApiResponse<object>.Fail($"gender '{request.Gender}' is not a value of the gender pick list.")),
            DoctorSaveStatus.InvalidSpecialization => BadRequest(ApiResponse<object>.Fail($"specializationId {request.SpecializationId} does not exist.")),
            DoctorSaveStatus.InvalidDepartment => BadRequest(ApiResponse<object>.Fail($"departmentId {request.DepartmentId} does not exist.")),
            DoctorSaveStatus.UnknownSendReportCopy => BadRequest(ApiResponse<object>.Fail($"sendReportCopyVia '{request.SendReportCopyVia}' has an option that does not exist.")),
            DoctorSaveStatus.UnknownActiveCenter => BadRequest(ApiResponse<object>.Fail($"activeInCenters '{request.ActiveInCenters}' has a center that does not exist.")),
            DoctorSaveStatus.PasswordRequired => BadRequest(ApiResponse<object>.Fail("A login needs a user name and a password.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateDoctorMaster."))
        };
    }

    /// <summary>
    /// Gets PROs (Refer Doctor Master "PRO Name" dropdown) using dbo.usp_GetProMaster.
    /// Filters are optional: proId, centerId (that center's PROs), isActive (1 / 0).
    /// </summary>
    [HttpGet("getProMaster")]
    public async Task<IActionResult> GetProMaster([FromQuery] ProMasterQueryDto query)
    {
        var pros = (await _proService.GetProMasterAsync(query)).ToList();

        if (query.ProId.HasValue && pros.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"PRO {query.ProId} not found."));

        return Ok(ApiResponse<IEnumerable<ProMasterDto>>.Ok(pros, $"{pros.Count} PRO(s) found."));
    }

    /// <summary>
    /// Creates or updates a PRO using dbo.usp_CreateUpdateProMaster.
    /// proId = 0 creates, &gt; 0 updates (404 unknown; the PRO keeps its center).
    /// centerId = the logged-in center (must exist); proName is unique within the center (409);
    /// contact is required (10 digits). isActive: 1 / 0.
    /// </summary>
    [HttpPost("createUpdateProMaster")]
    public async Task<IActionResult> CreateUpdateProMaster([FromBody] CreateUpdateProMasterDto request)
    {
        var result = await _proService.CreateUpdateProAsync(request);
        var data = new { proId = result.ProId };

        return result.Result switch
        {
            ProSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "PRO created successfully.")),
            ProSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "PRO updated successfully.")),
            ProSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"PRO {request.ProId} not found.")),
            ProSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateProMaster."))
        };
    }

    /// <summary>
    /// Gets refer doctors (Refer Doctor Master) using dbo.usp_GetReferDoctorMaster.
    /// Filters are optional: referDoctorId, centerId (that center's refer doctors), isActive (1 / 0).
    /// </summary>
    [HttpGet("getReferDoctorMaster")]
    public async Task<IActionResult> GetReferDoctorMaster([FromQuery] ReferDoctorMasterQueryDto query)
    {
        var referDoctors = (await _referDoctorService.GetReferDoctorMasterAsync(query)).ToList();

        if (query.ReferDoctorId.HasValue && referDoctors.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Refer doctor {query.ReferDoctorId} not found."));

        return Ok(ApiResponse<IEnumerable<ReferDoctorMasterDto>>.Ok(referDoctors, $"{referDoctors.Count} refer doctor(s) found."));
    }

    /// <summary>
    /// Creates or updates a refer doctor using dbo.usp_CreateUpdateReferDoctorMaster.
    /// referDoctorId = 0 creates, &gt; 0 updates (404 unknown; keeps its center). centerId = the logged-in center.
    /// titleId = getPickListMaster?fieldName=title (text copied); proId = a PRO of the same center (optional,
    /// name copied). contact optional, 10 digits. doctorName + contact are unique within the center (409).
    /// isActive: 1 / 0 (also the Activate / Deactivate call).
    /// </summary>
    [HttpPost("createUpdateReferDoctorMaster")]
    public async Task<IActionResult> CreateUpdateReferDoctorMaster([FromBody] CreateUpdateReferDoctorMasterDto request)
    {
        var result = await _referDoctorService.CreateUpdateReferDoctorAsync(request);
        var data = new { referDoctorId = result.ReferDoctorId };

        return result.Result switch
        {
            ReferDoctorSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Refer doctor created successfully.")),
            ReferDoctorSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, $"Refer doctor {result.ReferDoctorId} updated successfully.")),
            ReferDoctorSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Refer doctor {request.ReferDoctorId} not found.")),
            ReferDoctorSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            ReferDoctorSaveStatus.InvalidTitle => BadRequest(ApiResponse<object>.Fail($"titleId {request.TitleId} is not a value of the title pick list.")),
            ReferDoctorSaveStatus.InvalidPro => BadRequest(ApiResponse<object>.Fail($"proId {request.ProId} is not a PRO of this center.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateReferDoctorMaster."))
        };
    }

    /// <summary>
    /// Gets user groups (User Group screen) using dbo.usp_GetUserGroupMaster.
    /// Filters are optional: groupId, centerId (that center's groups), isActive (1 / 0).
    /// mappedUserIds = the group's users, comma separated ("1,4"; null = none).
    /// </summary>
    [HttpGet("getUserGroupMaster")]
    public async Task<IActionResult> GetUserGroupMaster([FromQuery] UserGroupMasterQueryDto query)
    {
        var groups = (await _userGroupService.GetUserGroupMasterAsync(query)).ToList();

        if (query.GroupId.HasValue && groups.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"User group {query.GroupId} not found."));

        return Ok(ApiResponse<IEnumerable<UserGroupMasterDto>>.Ok(groups, $"{groups.Count} user group(s) found."));
    }

    /// <summary>
    /// Creates or updates a user group using dbo.usp_CreateUpdateUserGroupMaster.
    /// groupId = 0 creates, &gt; 0 updates (404 unknown; the group keeps its center).
    /// centerId = the logged-in center (must exist); groupName is unique within the center (409).
    /// isActive: 1 / 0 (also the Activate / Deactivate call). Users are mapped with saveUserGroupMapping.
    /// </summary>
    [HttpPost("createUpdateUserGroup")]
    public async Task<IActionResult> CreateUpdateUserGroup([FromBody] CreateUpdateUserGroupDto request)
    {
        var result = await _userGroupService.CreateUpdateUserGroupAsync(request);
        var data = new { groupId = result.GroupId };

        return result.Result switch
        {
            UserGroupSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "User group created successfully.")),
            UserGroupSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "User group updated successfully.")),
            UserGroupSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"User group {request.GroupId} not found.")),
            UserGroupSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateUserGroupMaster."))
        };
    }

    /// <summary>
    /// Maps users to a user group using dbo.usp_SaveUserGroupMapping.
    /// userIds = the group's users after the save, comma separated ("1,4"); it replaces the current
    /// mapping (empty = unmap everyone). Unknown group = 404, unknown user = 400.
    /// </summary>
    [HttpPost("saveUserGroupMapping")]
    public async Task<IActionResult> SaveUserGroupMapping([FromBody] SaveUserGroupMappingDto request)
    {
        var result = await _userGroupService.SaveUserGroupMappingAsync(request);
        var data = new { groupId = result.GroupId };

        return result.Result switch
        {
            UserGroupMappingStatus.Saved => Ok(ApiResponse<object>.Ok(data, "Users mapped successfully.")),
            UserGroupMappingStatus.GroupNotFound => NotFound(ApiResponse<object>.Fail($"User group {request.GroupId} not found.")),
            UserGroupMappingStatus.UnknownUser => BadRequest(ApiResponse<object>.Fail($"userIds '{request.UserIds}' has a user that does not exist.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_SaveUserGroupMapping."))
        };
    }

    /// <summary>
    /// Gets refer (outsource) labs (Refer Lab Master) using dbo.usp_GetReferLabMaster.
    /// Filters are optional: referLabId, centerId (that center's refer labs), isActive (1 / 0).
    /// </summary>
    [HttpGet("getReferLabMaster")]
    public async Task<IActionResult> GetReferLabMaster([FromQuery] ReferLabMasterQueryDto query)
    {
        var labs = (await _referLabService.GetReferLabMasterAsync(query)).ToList();

        if (query.ReferLabId.HasValue && labs.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Refer lab {query.ReferLabId} not found."));

        return Ok(ApiResponse<IEnumerable<ReferLabMasterDto>>.Ok(labs, $"{labs.Count} refer lab(s) found."));
    }

    /// <summary>
    /// Creates or updates a refer lab using dbo.usp_CreateUpdateReferLabMaster.
    /// referLabId = 0 creates, &gt; 0 updates (404 unknown; keeps its center). centerId = the logged-in center.
    /// referLabName is unique within the center (409); contactNumber optional, 10 digit mobile.
    /// isActive: 1 / 0, from the Status field of the form (there is no status API).
    /// </summary>
    [HttpPost("createUpdateReferLabMaster")]
    public async Task<IActionResult> CreateUpdateReferLabMaster([FromBody] CreateUpdateReferLabMasterDto request)
    {
        var result = await _referLabService.CreateUpdateReferLabAsync(request);
        var data = new { referLabId = result.ReferLabId };

        return result.Result switch
        {
            ReferLabSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Refer lab created successfully.")),
            ReferLabSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "Refer lab updated successfully.")),
            ReferLabSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Refer lab {request.ReferLabId} not found.")),
            ReferLabSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateReferLabMaster."))
        };
    }

    /// <summary>
    /// Gets discount approvals (Discount Approval Master) with their mapped centers using
    /// dbo.usp_GetDiscountApprovalMaster. Filters are optional: discountApprovalId,
    /// centerId (the approvals mapped to that center), isActive (1 / 0).
    /// </summary>
    [HttpGet("getDiscountApprovalMaster")]
    public async Task<IActionResult> GetDiscountApprovalMaster([FromQuery] DiscountApprovalMasterQueryDto query)
    {
        var approvals = (await _discountApprovalService.GetDiscountApprovalMasterAsync(query)).ToList();

        if (query.DiscountApprovalId.HasValue && approvals.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Discount approval {query.DiscountApprovalId} not found."));

        return Ok(ApiResponse<IEnumerable<DiscountApprovalMasterDto>>.Ok(
            approvals, $"{approvals.Count} discount approval(s) found."));
    }

    /// <summary>
    /// Creates or updates a discount approval and its center mapping using
    /// dbo.usp_CreateUpdateDiscountApprovalMaster. discountApprovalId = 0 creates, &gt; 0 updates (404 unknown).
    /// discountApprovalName is unique (409). centerIds: at least one existing center (400); it replaces
    /// the mapping. isActive: 1 / 0, from the Status field of the form (there is no status API).
    /// </summary>
    [HttpPost("createUpdateDiscountApprovalMaster")]
    public async Task<IActionResult> CreateUpdateDiscountApprovalMaster(
        [FromBody] CreateUpdateDiscountApprovalMasterDto request)
    {
        var result = await _discountApprovalService.CreateUpdateDiscountApprovalAsync(request);
        var data = new { discountApprovalId = result.DiscountApprovalId };

        return result.Result switch
        {
            DiscountApprovalSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Discount approval created successfully.")),
            DiscountApprovalSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "Discount approval updated successfully.")),
            DiscountApprovalSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Discount approval {request.DiscountApprovalId} not found.")),
            DiscountApprovalSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail("centerIds has a center that does not exist.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateDiscountApprovalMaster."))
        };
    }

    // ---------------- Navigation Pane (as in HIS) ----------------

    /// <summary>
    /// Font Awesome icons for navigation tabs (Navigation Pane > Add / Update Tab) using dbo.usp_GetFaIconList.
    /// iconClass = the "fa-solid fa-..." class. isActive: 1 / 0 (optional). Role icons are getFaIconMaster.
    /// </summary>
    [HttpGet("getFaIconList")]
    public async Task<IActionResult> GetFaIconList([FromQuery] FaIconListQueryDto query)
    {
        var icons = (await _navigationService.GetFaIconListAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<FaIconListDto>>.Ok(icons, $"{icons.Count} icon(s) found."));
    }

    /// <summary>
    /// Navigation tabs (every tab, active or not) in Tab Ordering order using dbo.usp_GetNavigationTabMaster.
    /// Filters are optional: tabId, isActive (1 / 0).
    /// </summary>
    [HttpGet("getNavigationTabMaster")]
    public async Task<IActionResult> GetNavigationTabMaster([FromQuery] NavigationTabQueryDto query)
    {
        var tabs = (await _navigationService.GetTabsAsync(query)).ToList();

        if (query.TabId.HasValue && tabs.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Tab {query.TabId} not found."));

        return Ok(ApiResponse<IEnumerable<NavigationTabDto>>.Ok(tabs, $"{tabs.Count} tab(s) found."));
    }

    /// <summary>
    /// Creates or updates a navigation tab using dbo.usp_CreateUpdateNavigationTabMaster.
    /// tabId = 0 creates (added as the last tab), &gt; 0 updates (404 unknown). tabName max 30, unique (409).
    /// faIconId = an active icon from getFaIconList (400 otherwise; its class is copied). isActive 1 / 0.
    /// The client IP is saved as ipAddress.
    /// </summary>
    [HttpPost("createUpdateNavigationTabMaster")]
    public async Task<IActionResult> CreateUpdateNavigationTabMaster([FromBody] CreateUpdateNavigationTabDto request)
    {
        var result = await _navigationService.CreateUpdateTabAsync(request, HttpContext.GetClientIpAddress());
        var data = new { tabId = result.TabId };

        return result.Result switch
        {
            NavigationTabSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Tab created successfully.")),
            NavigationTabSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "Tab updated successfully.")),
            NavigationTabSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Tab {request.TabId} not found.")),
            NavigationTabSaveStatus.InvalidIcon => BadRequest(ApiResponse<object>.Fail($"faIconId {request.FaIconId} is not an active icon.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateNavigationTabMaster."))
        };
    }

    /// <summary>
    /// Navigation sub menus (every page, active or not) in Tab, then SubMenu Ordering order using
    /// dbo.usp_GetNavigationSubMenuMaster. Filters are optional: subMenuId, tabId, isActive (1 / 0).
    /// </summary>
    [HttpGet("getNavigationSubMenuMaster")]
    public async Task<IActionResult> GetNavigationSubMenuMaster([FromQuery] NavigationSubMenuQueryDto query)
    {
        var subMenus = (await _navigationService.GetSubMenusAsync(query)).ToList();

        if (query.SubMenuId.HasValue && subMenus.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Sub menu {query.SubMenuId} not found."));

        return Ok(ApiResponse<IEnumerable<NavigationSubMenuDto>>.Ok(subMenus, $"{subMenus.Count} sub menu(s) found."));
    }

    /// <summary>
    /// Creates or updates a navigation sub menu (page) using dbo.usp_CreateUpdateNavigationSubMenuMaster.
    /// subMenuId = 0 creates (added as the last page of its tab), &gt; 0 updates (404 unknown; moved to another
    /// tab = added as its last page). tabId must exist (400). subMenuName max 50, unique within the tab (409);
    /// url = the page's route as the browser shows it ("/centerMaster": starts with /, letters, numbers, - _)
    /// max 100, unique (409). isActive 1 / 0.
    /// </summary>
    [HttpPost("createUpdateNavigationSubMenuMaster")]
    public async Task<IActionResult> CreateUpdateNavigationSubMenuMaster([FromBody] CreateUpdateNavigationSubMenuDto request)
    {
        var result = await _navigationService.CreateUpdateSubMenuAsync(request, HttpContext.GetClientIpAddress());
        var data = new { subMenuId = result.SubMenuId };

        return result.Result switch
        {
            NavigationSubMenuSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Sub menu created successfully.")),
            NavigationSubMenuSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "Sub menu updated successfully.")),
            NavigationSubMenuSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Sub menu {request.SubMenuId} not found.")),
            NavigationSubMenuSaveStatus.InvalidTab => BadRequest(ApiResponse<object>.Fail($"Tab {request.TabId} does not exist.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateNavigationSubMenuMaster."))
        };
    }

    /// <summary>
    /// Tab Ordering using dbo.usp_UpdateNavigationTabSequenceNo. tabIds = every tab in the new order
    /// (sequenceNo = position). 400 when a tab is repeated or unknown.
    /// </summary>
    [HttpPatch("updateNavigationTabSequenceNo")]
    public async Task<IActionResult> UpdateNavigationTabSequenceNo([FromBody] UpdateTabSequenceDto request)
    {
        var result = await _navigationService.UpdateTabSequenceAsync(request);
        return result == NavigationSequenceSaveStatus.Saved
            ? Ok(ApiResponse<object>.Ok(null, "Tab order saved successfully."))
            : BadRequest(ApiResponse<object>.Fail("tabIds has a repeated or unknown tab."));
    }

    /// <summary>
    /// SubMenu Ordering using dbo.usp_UpdateNavigationSubMenuSequenceNo. subMenuIds = the tab's pages in the
    /// new order (sequenceNo = position). 404 unknown tab; 400 when a page is repeated or not in the tab.
    /// </summary>
    [HttpPatch("updateNavigationSubMenuSequenceNo")]
    public async Task<IActionResult> UpdateNavigationSubMenuSequenceNo([FromBody] UpdateSubMenuSequenceDto request)
    {
        var result = await _navigationService.UpdateSubMenuSequenceAsync(request);
        return result switch
        {
            NavigationSequenceSaveStatus.Saved => Ok(ApiResponse<object>.Ok(null, "Sub menu order saved successfully.")),
            NavigationSequenceSaveStatus.InvalidTabOrList => NotFound(ApiResponse<object>.Fail($"Tab {request.TabId} not found.")),
            _ => BadRequest(ApiResponse<object>.Fail($"subMenuIds has a repeated sub menu or one that is not in tab {request.TabId}."))
        };
    }

    /// <summary>
    /// Page Mapping: the sub menu ids a role sees in a center, using dbo.usp_GetRoleWiseMenuMapping.
    /// </summary>
    [HttpGet("getRoleWiseMenuMapping")]
    public async Task<IActionResult> GetRoleWiseMenuMapping([FromQuery] RoleMenuMappingQueryDto query)
    {
        var ids = (await _navigationService.GetRoleMenuMappingAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<int>>.Ok(ids, $"{ids.Count} page(s) mapped."));
    }

    /// <summary>
    /// Page Mapping save using dbo.usp_SaveRoleWiseMenuMapping: subMenuIds replaces the role's pages in the
    /// center (empty = none). 400 unknown center / role / sub menu.
    /// </summary>
    [HttpPost("saveUpdateRoleWiseMenuMapping")]
    public async Task<IActionResult> SaveUpdateRoleWiseMenuMapping([FromBody] SaveRoleMenuMappingDto request)
    {
        var result = await _navigationService.SaveRoleMenuMappingAsync(request);
        return result switch
        {
            RoleMenuMappingSaveStatus.Saved => Ok(ApiResponse<object>.Ok(null, "Page mapping saved successfully.")),
            RoleMenuMappingSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            RoleMenuMappingSaveStatus.InvalidRole => BadRequest(ApiResponse<object>.Fail($"Role {request.RoleId} does not exist.")),
            _ => BadRequest(ApiResponse<object>.Fail("subMenuIds has a sub menu that does not exist."))
        };
    }

    // ---------------- User Authorization (as in HIS) ----------------

    /// <summary>The user rights that can be granted, using dbo.usp_GetUserRightMaster. isActive 1 / 0 (optional).</summary>
    [HttpGet("getUserRightMaster")]
    public async Task<IActionResult> GetUserRightMaster([FromQuery] UserRightMasterQueryDto query)
    {
        var rights = (await _userAuthorizationService.GetUserRightsAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<UserRightDto>>.Ok(rights, $"{rights.Count} user right(s) found."));
    }

    /// <summary>
    /// The granted ids of one User Authorization section using dbo.usp_GetUserAuthorization.
    /// section = roles | pageAccess | userRights; typeId 1 = User Wise (targetId = userId),
    /// 2 = Group Wise (targetId = groupId); roleId = the role pageAccess / userRights apply to, 0 or
    /// missing = every role (ignored for roles).
    /// </summary>
    [HttpGet("getUserAuthorization")]
    public async Task<IActionResult> GetUserAuthorization([FromQuery] UserAuthorizationKeyDto query)
    {
        var ids = (await _userAuthorizationService.GetGrantsAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<int>>.Ok(ids, $"{ids.Count} item(s) granted."));
    }

    /// <summary>
    /// Saves one User Authorization section using dbo.usp_SaveUserAuthorization: itemIds (role, sub menu or
    /// user right ids) replaces the grants (empty = none). Same key as getUserAuthorization.
    /// 400 unknown center, user / group (a group must belong to the center), role or item.
    /// </summary>
    [HttpPost("saveUserAuthorization")]
    public async Task<IActionResult> SaveUserAuthorization([FromBody] SaveUserAuthorizationDto request)
    {
        var result = await _userAuthorizationService.SaveGrantsAsync(request);
        return result switch
        {
            UserAuthorizationSaveStatus.Saved => Ok(ApiResponse<object>.Ok(null, "Authorization saved successfully.")),
            UserAuthorizationSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            UserAuthorizationSaveStatus.InvalidTarget => BadRequest(ApiResponse<object>.Fail(request.TypeId == 1
                ? $"User {request.TargetId} does not exist."
                : $"User group {request.TargetId} is not a group of center {request.CenterId}.")),
            UserAuthorizationSaveStatus.InvalidRole => BadRequest(ApiResponse<object>.Fail($"Role {request.RoleId} does not exist.")),
            UserAuthorizationSaveStatus.UnknownItem => BadRequest(ApiResponse<object>.Fail("itemIds has an id that does not exist.")),
            _ => BadRequest(ApiResponse<object>.Fail("Unknown section or typeId."))
        };
    }

    /// <summary>
    /// Gets field boys (Field Boy Master) using dbo.usp_GetFieldBoyMaster.
    /// Filters are optional: fieldBoyId, centerId (that center's field boys), isActive (1 / 0).
    /// servicePincodes = "400601,400602"; shiftStart / shiftEnd = the shift's "HH:mm".
    /// </summary>
    [HttpGet("getFieldBoyMaster")]
    public async Task<IActionResult> GetFieldBoyMaster([FromQuery] FieldBoyMasterQueryDto query)
    {
        var fieldBoys = (await _fieldBoyService.GetFieldBoyMasterAsync(query)).ToList();

        if (query.FieldBoyId.HasValue && fieldBoys.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Field boy {query.FieldBoyId} not found."));

        return Ok(ApiResponse<IEnumerable<FieldBoyMasterDto>>.Ok(fieldBoys, $"{fieldBoys.Count} field boy(s) found."));
    }

    /// <summary>
    /// Creates or updates a field boy using dbo.usp_CreateUpdateFieldBoyMaster (same rules as Sales Master).
    /// fieldBoyId = 0 creates, &gt; 0 updates (404 unknown). centerId = the center the field boy belongs to
    /// (must exist); fieldBoyCode is unique within that center (409). mobile required; email / vehicleNumber
    /// optional; is*Verified 1 / 0 (saved as 0 for an empty value). servicePincodes = 6 digit pincodes,
    /// comma separated; shiftId = getFieldBoyShiftMaster (optional, 400 unknown). isActive 1 / 0, from the
    /// Status field of the form (there is no status API). The client IP is saved as ipAddress.
    /// </summary>
    [HttpPost("createUpdateFieldBoyMaster")]
    public async Task<IActionResult> CreateUpdateFieldBoyMaster([FromBody] CreateUpdateFieldBoyMasterDto request)
    {
        var ipAddress = HttpContext.GetClientIpAddress();
        var result = await _fieldBoyService.CreateUpdateFieldBoyAsync(request, ipAddress);
        var data = new { fieldBoyId = result.FieldBoyId };

        return result.Result switch
        {
            FieldBoySaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Field boy created successfully.")),
            FieldBoySaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, $"Field boy {result.FieldBoyId} updated successfully.")),
            FieldBoySaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Field boy {request.FieldBoyId} not found.")),
            FieldBoySaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            FieldBoySaveStatus.InvalidShift => BadRequest(ApiResponse<object>.Fail($"Shift {request.ShiftId} does not exist.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateFieldBoyMaster."))
        };
    }

    /// <summary>
    /// Field boy shifts (Field Boy Master "Shift" dropdown) using dbo.usp_GetFieldBoyShiftMaster.
    /// Shared by every center. Filters are optional: shiftId, isActive (1 / 0). Times are "HH:mm".
    /// </summary>
    [HttpGet("getFieldBoyShiftMaster")]
    public async Task<IActionResult> GetFieldBoyShiftMaster([FromQuery] FieldBoyShiftQueryDto query)
    {
        var shifts = (await _fieldBoyService.GetShiftsAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<FieldBoyShiftDto>>.Ok(shifts, $"{shifts.Count} shift(s) found."));
    }

    /// <summary>
    /// Creates or updates a field boy shift using dbo.usp_CreateUpdateFieldBoyShiftMaster.
    /// shiftId = 0 creates, &gt; 0 updates (404 unknown). startTime / endTime = "HH:mm" (24 h), different
    /// (400); a start-end pair is unique (409). isActive 1 / 0 (default 1).
    /// </summary>
    [HttpPost("createUpdateFieldBoyShift")]
    public async Task<IActionResult> CreateUpdateFieldBoyShift([FromBody] CreateUpdateFieldBoyShiftDto request)
    {
        var result = await _fieldBoyService.CreateUpdateShiftAsync(request);
        var data = new { shiftId = result.ShiftId };

        return result.Result switch
        {
            FieldBoyShiftSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Shift created successfully.")),
            FieldBoyShiftSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "Shift updated successfully.")),
            FieldBoyShiftSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Shift {request.ShiftId} not found.")),
            FieldBoyShiftSaveStatus.SameStartAndEnd => BadRequest(ApiResponse<object>.Fail("startTime and endTime can't be the same.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateFieldBoyShiftMaster."))
        };
    }

    /// <summary>
    /// Gets home-collection areas (Collection Area &amp; Slot) using dbo.usp_GetCollectionAreaMaster.
    /// Filters are optional: areaId, centerId (that center's areas), isActive (1 / 0).
    /// slotStart / slotEnd = the slot's "HH:mm"; homeVisitCharge in rupees.
    /// </summary>
    [HttpGet("getCollectionAreaMaster")]
    public async Task<IActionResult> GetCollectionAreaMaster([FromQuery] CollectionAreaQueryDto query)
    {
        var areas = (await _collectionAreaService.GetAreasAsync(query)).ToList();

        if (query.AreaId.HasValue && areas.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Collection area {query.AreaId} not found."));

        return Ok(ApiResponse<IEnumerable<CollectionAreaDto>>.Ok(areas, $"{areas.Count} area(s) found."));
    }

    /// <summary>
    /// Creates or updates a home-collection area using dbo.usp_CreateUpdateCollectionAreaMaster.
    /// areaId = 0 creates, &gt; 0 updates (404 unknown). centerId = the center the area belongs to (400 unknown);
    /// pincode (6 digits) + areaName are unique within the center (409); slotId = one of that center's slots
    /// (optional, 400 otherwise). isActive 1 / 0, from the Status field of the form (there is no status API).
    /// </summary>
    [HttpPost("createUpdateCollectionArea")]
    public async Task<IActionResult> CreateUpdateCollectionArea([FromBody] CreateUpdateCollectionAreaDto request)
    {
        var result = await _collectionAreaService.CreateUpdateAreaAsync(request);
        var data = new { areaId = result.AreaId };

        return result.Result switch
        {
            CollectionAreaSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Area created successfully.")),
            CollectionAreaSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "Area updated successfully.")),
            CollectionAreaSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Collection area {request.AreaId} not found.")),
            CollectionAreaSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            CollectionAreaSaveStatus.InvalidSlot => BadRequest(ApiResponse<object>.Fail($"Slot {request.SlotId} is not a slot of center {request.CenterId}.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateCollectionAreaMaster."))
        };
    }

    /// <summary>
    /// Home-collection slots (Collection Area &amp; Slot "Slot" dropdown) using dbo.usp_GetCollectionSlotMaster.
    /// Filters are optional: slotId, centerId (that center's slots), isActive (1 / 0). Times are "HH:mm".
    /// </summary>
    [HttpGet("getCollectionSlotMaster")]
    public async Task<IActionResult> GetCollectionSlotMaster([FromQuery] CollectionSlotQueryDto query)
    {
        var slots = (await _collectionAreaService.GetSlotsAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<CollectionSlotDto>>.Ok(slots, $"{slots.Count} slot(s) found."));
    }

    /// <summary>
    /// Creates or updates a home-collection slot using dbo.usp_CreateUpdateCollectionSlotMaster.
    /// slotId = 0 creates, &gt; 0 updates (404 unknown; keeps its center). centerId must exist (400);
    /// startTime / endTime = "HH:mm" (24 h), different (400); a start-end pair is unique within the center (409).
    /// </summary>
    [HttpPost("createUpdateCollectionSlot")]
    public async Task<IActionResult> CreateUpdateCollectionSlot([FromBody] CreateUpdateCollectionSlotDto request)
    {
        var result = await _collectionAreaService.CreateUpdateSlotAsync(request);
        var data = new { slotId = result.SlotId };

        return result.Result switch
        {
            CollectionSlotSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Slot created successfully.")),
            CollectionSlotSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "Slot updated successfully.")),
            CollectionSlotSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Slot {request.SlotId} not found.")),
            CollectionSlotSaveStatus.SameStartAndEnd => BadRequest(ApiResponse<object>.Fail("startTime and endTime can't be the same.")),
            CollectionSlotSaveStatus.InvalidCenter => BadRequest(ApiResponse<object>.Fail($"Center {request.CenterId} does not exist.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateCollectionSlotMaster."))
        };
    }

    /// <summary>
    /// Gets lab departments (Department Master) using dbo.usp_GetDepartmentMaster. Shared by every center.
    /// Filters are optional: departmentId, isActive (1 / 0).
    /// </summary>
    [HttpGet("getDepartmentMaster")]
    public async Task<IActionResult> GetDepartmentMaster([FromQuery] DepartmentMasterQueryDto query)
    {
        var departments = (await _departmentService.GetDepartmentsAsync(query)).ToList();

        if (query.DepartmentId.HasValue && departments.Count == 0)
            return NotFound(ApiResponse<object>.Fail($"Department {query.DepartmentId} not found."));

        return Ok(ApiResponse<IEnumerable<DepartmentMasterDto>>.Ok(departments, $"{departments.Count} department(s) found."));
    }

    /// <summary>
    /// Creates or updates a lab department using dbo.usp_CreateUpdateDepartmentMaster.
    /// departmentId = 0 creates, &gt; 0 updates (404 unknown). departmentName and departmentCode are unique (409;
    /// the code is saved in upper case). reportFormatId / headId = getDepartmentOptionMaster options of that type
    /// (optional, 400 otherwise; their names are copied). Print flags and isActive are 1 / 0.
    /// </summary>
    [HttpPost("createUpdateDepartmentMaster")]
    public async Task<IActionResult> CreateUpdateDepartmentMaster([FromBody] CreateUpdateDepartmentMasterDto request)
    {
        var result = await _departmentService.CreateUpdateDepartmentAsync(request);
        var data = new { departmentId = result.DepartmentId };

        return result.Result switch
        {
            DepartmentSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Department created successfully.")),
            DepartmentSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, $"Department {result.DepartmentId} updated successfully.")),
            DepartmentSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Department {request.DepartmentId} not found.")),
            DepartmentSaveStatus.InvalidReportFormat => BadRequest(ApiResponse<object>.Fail($"reportFormatId {request.ReportFormatId} is not a report format.")),
            DepartmentSaveStatus.InvalidHead => BadRequest(ApiResponse<object>.Fail($"headId {request.HeadId} is not a department head.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateDepartmentMaster."))
        };
    }

    /// <summary>
    /// Department Master's "Report Format" / "Department Head" options using dbo.usp_GetDepartmentOptionMaster.
    /// Filters are optional: optionId, optionType ("reportFormat" / "head"), isActive (1 / 0).
    /// </summary>
    [HttpGet("getDepartmentOptionMaster")]
    public async Task<IActionResult> GetDepartmentOptionMaster([FromQuery] DepartmentOptionQueryDto query)
    {
        var options = (await _departmentService.GetOptionsAsync(query)).ToList();
        return Ok(ApiResponse<IEnumerable<DepartmentOptionDto>>.Ok(options, $"{options.Count} option(s) found."));
    }

    /// <summary>
    /// Creates or renames a report format / department head using dbo.usp_CreateUpdateDepartmentOptionMaster.
    /// optionId = 0 creates, &gt; 0 renames (404 unknown; the type is kept and departments get the new name).
    /// optionType = "reportFormat" / "head"; optionName is unique per type (409).
    /// </summary>
    [HttpPost("createUpdateDepartmentOption")]
    public async Task<IActionResult> CreateUpdateDepartmentOption([FromBody] CreateUpdateDepartmentOptionDto request)
    {
        var result = await _departmentService.CreateUpdateOptionAsync(request);
        var data = new { optionId = result.OptionId };

        return result.Result switch
        {
            DepartmentOptionSaveStatus.Created => Ok(ApiResponse<object>.Ok(data, "Option created successfully.")),
            DepartmentOptionSaveStatus.Updated => Ok(ApiResponse<object>.Ok(data, "Option updated successfully.")),
            DepartmentOptionSaveStatus.NotFound => NotFound(ApiResponse<object>.Fail($"Option {request.OptionId} not found.")),
            DepartmentOptionSaveStatus.InvalidType => BadRequest(ApiResponse<object>.Fail($"optionType '{request.OptionType}' must be reportFormat or head.")),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail($"Unexpected result {(int)result.Result} from usp_CreateUpdateDepartmentOptionMaster."))
        };
    }

    /// <summary>
    /// Searches lab departments using dbo.usp_SearchDepartmentMaster (shared by every center).
    /// departmentName, departmentCode = contains; reportFormatId, headId, isActive (1/0) = exact.
    /// HTTP method is QUERY (filters in the JSON body). Every filter is optional.
    /// fromDate/toDate (yyyy-MM-dd) filter on createdOn, both days included.
    /// </summary>
    [AcceptVerbs("QUERY", Route = "searchDepartmentMaster")]
    [Consumes("application/json")]
    public async Task<IActionResult> SearchDepartmentMaster(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SearchDepartmentMasterQueryDto? query)
    {
        // Empty body = no filters = everything.
        var rows = (await _departmentService.SearchDepartmentsAsync(query ?? new SearchDepartmentMasterQueryDto())).ToList();
        return Ok(ApiResponse<IEnumerable<DepartmentMasterDto>>.Ok(rows, $"{rows.Count} department(s) found."));
    }

    /// <summary>
    /// Searches doctors using dbo.usp_SearchDoctorMaster. centerId = created in or active in that center.
    /// doctorName, contact, email = contains; gender, specializationId, departmentId, isActive (1/0) = exact.
    /// HTTP method is QUERY (filters in the JSON body). Every filter is optional.
    /// fromDate/toDate (yyyy-MM-dd) filter on createdOn, both days included.
    /// </summary>
    [AcceptVerbs("QUERY", Route = "searchDoctorMaster")]
    [Consumes("application/json")]
    public async Task<IActionResult> SearchDoctorMaster(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SearchDoctorMasterQueryDto? query)
    {
        // Empty body = no filters = everything.
        var rows = (await _doctorService.SearchDoctorsAsync(query ?? new SearchDoctorMasterQueryDto())).ToList();
        return Ok(ApiResponse<IEnumerable<DoctorMasterDto>>.Ok(rows, $"{rows.Count} doctor(s) found."));
    }

    /// <summary>
    /// Searches refer doctors using dbo.usp_SearchReferDoctorMaster. centerId = that center's refer doctors.
    /// doctorName, contact, clinicName = contains; proId, isActive (1/0) = exact.
    /// HTTP method is QUERY (filters in the JSON body). Every filter is optional.
    /// fromDate/toDate (yyyy-MM-dd) filter on createdOn, both days included.
    /// </summary>
    [AcceptVerbs("QUERY", Route = "searchReferDoctorMaster")]
    [Consumes("application/json")]
    public async Task<IActionResult> SearchReferDoctorMaster(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SearchReferDoctorMasterQueryDto? query)
    {
        // Empty body = no filters = everything.
        var rows = (await _referDoctorService.SearchReferDoctorsAsync(query ?? new SearchReferDoctorMasterQueryDto())).ToList();
        return Ok(ApiResponse<IEnumerable<ReferDoctorMasterDto>>.Ok(rows, $"{rows.Count} refer doctor(s) found."));
    }

    /// <summary>
    /// Searches roles using dbo.usp_SearchRoleMaster.
    /// roleName = contains; centerId = created in or active in that center; isActive (1/0) = exact.
    /// HTTP method is QUERY (filters in the JSON body). Every filter is optional.
    /// fromDate/toDate (yyyy-MM-dd) filter on createdOn, both days included.
    /// </summary>
    [AcceptVerbs("QUERY", Route = "searchRoleMaster")]
    [Consumes("application/json")]
    public async Task<IActionResult> SearchRoleMaster(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SearchRoleMasterQueryDto? query)
    {
        // Empty body = no filters = everything.
        var rows = (await _roleService.SearchRolesAsync(query ?? new SearchRoleMasterQueryDto())).ToList();
        return Ok(ApiResponse<IEnumerable<RoleMasterDto>>.Ok(rows, $"{rows.Count} role(s) found."));
    }

    /// <summary>
    /// Searches user groups using dbo.usp_SearchUserGroupMaster. centerId = that center's groups.
    /// groupName = contains; userId = groups the user is mapped to; isActive (1/0) = exact.
    /// HTTP method is QUERY (filters in the JSON body). Every filter is optional.
    /// fromDate/toDate (yyyy-MM-dd) filter on createdOn, both days included.
    /// </summary>
    [AcceptVerbs("QUERY", Route = "searchUserGroupMaster")]
    [Consumes("application/json")]
    public async Task<IActionResult> SearchUserGroupMaster(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SearchUserGroupMasterQueryDto? query)
    {
        // Empty body = no filters = everything.
        var rows = (await _userGroupService.SearchUserGroupsAsync(query ?? new SearchUserGroupMasterQueryDto())).ToList();
        return Ok(ApiResponse<IEnumerable<UserGroupMasterDto>>.Ok(rows, $"{rows.Count} user group(s) found."));
    }
}
