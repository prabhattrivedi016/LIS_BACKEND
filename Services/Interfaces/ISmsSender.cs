namespace LisBackend.Services.Interfaces;

/// <summary>Sends text messages through the SMS gateway (settings: "Sms" section).</summary>
public interface ISmsSender
{
    /// <summary>True when the gateway accepted the message.</summary>
    Task<bool> SendAsync(string contactNumber, string message, CancellationToken cancellationToken = default);
}
