using LisBackend.Extensions;
using LisBackend.Models.Common;
using LisBackend.Models.DTOs.CenterMaster;
using LisBackend.Models.DTOs.PaymentModeMaster;
using LisBackend.Models.DTOs.RateListMaster;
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

    public AdminController(
        ICenterMasterService centerService,
        IUserMasterService userService,
        IRateListMasterService rateListService,
        IPaymentModeMasterService paymentModeService)
    {
        _centerService = centerService;
        _userService = userService;
        _rateListService = rateListService;
        _paymentModeService = paymentModeService;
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
}
