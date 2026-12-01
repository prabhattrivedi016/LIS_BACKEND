namespace LisBackend.Services.Interfaces;

/// <summary>Simple JSON cache on top of Redis.</summary>
public interface ICacheService
{
    Task<T?> GetAsync<T>(string key);
    Task SetAsync<T>(string key, T value, TimeSpan? expiry = null);
    Task RemoveAsync(string key);

    /// <summary>Returns the cached value, or runs <paramref name="factory"/> and caches its result.</summary>
    Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiry = null);
}
