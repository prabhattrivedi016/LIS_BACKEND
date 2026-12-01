namespace LisBackend.Models.Common;

/// <summary>Standard envelope for every API response.</summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }

    public static ApiResponse<T> Ok(T? data, string? message = null) =>
        new() { Success = true, Data = data, Message = message };

    public static ApiResponse<T> Fail(string message) =>
        new() { Success = false, Message = message };

    /// <summary>A failure that still carries data, e.g. the live sessions behind a 409.</summary>
    public static ApiResponse<T> Fail(string message, T? data) =>
        new() { Success = false, Message = message, Data = data };
}
