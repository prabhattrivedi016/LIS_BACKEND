namespace LisBackend.Models.DTOs.PaymentModeMaster;

/// <summary>Outcome codes returned by dbo.usp_CreateUpdatePaymentModeMaster (column "Result").</summary>
public enum PaymentModeSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateName = -2,
    InvalidCenter = -3,
    InvalidPaymentModeType = -4
}

/// <summary>Row returned by dbo.usp_CreateUpdatePaymentModeMaster: Result, PaymentModeId.</summary>
public class PaymentModeSaveResultDto
{
    public PaymentModeSaveStatus Result { get; set; }
    public int PaymentModeId { get; set; }
}
