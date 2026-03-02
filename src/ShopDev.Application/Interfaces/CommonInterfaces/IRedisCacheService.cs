namespace ShopDev.Application.Interfaces
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    public interface IRedisCacheService
    {
        // ==================== Cache Operations ====================
        Task<T?> GetAsync<T>(string key, CancellationToken ct = default);
        Task SetAsync<T>(string key, T value, TimeSpan? absoluteExpirationRelativeToNow = null, CancellationToken ct = default);
        Task<bool> SetResponseAsync<T>(string key, T value, TimeSpan? absoluteExpirationRelativeToNow = null, CancellationToken ct = default);
        Task RemoveAsync(string key, CancellationToken ct = default);
        Task RefreshAsync(string key, CancellationToken ct = default);

        // ==================== Distributed Lock Operations ====================
        /// <summary>
        /// Acquire a distributed lock with optional timeout
        /// </summary>
        /// <param name="lockKey">The key to lock</param>
        /// <param name="lockValue">Unique value to identify the lock owner (e.g., process/thread ID)</param>
        /// <param name="lockDuration">How long the lock should be held</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>True if lock was acquired, false if already locked</returns>
        Task<bool> AcquireLockAsync(string lockKey, string lockValue, TimeSpan lockDuration, CancellationToken ct = default);

        /// <summary>
        /// Release a distributed lock
        /// </summary>
        /// <param name="lockKey">The key to unlock</param>
        /// <param name="lockValue">The lock value to verify ownership</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>True if lock was released, false if lock value didn't match</returns>
        Task<bool> ReleaseLockAsync(string lockKey, string lockValue, CancellationToken ct = default);

        /// <summary>
        /// Execute a function with automatic lock management
        /// </summary>
        /// <param name="lockKey">The key to lock</param>
        /// <param name="action">Function to execute while locked</param>
        /// <param name="lockDuration">How long the lock should be held</param>
        /// <param name="maxRetries">Maximum number of retry attempts</param>
        /// <param name="retryDelayMs">Delay between retries in milliseconds</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>True if action executed successfully</returns>
        Task<bool> ExecuteWithLockAsync(
            string lockKey,
            Func<CancellationToken, Task> action,
            TimeSpan lockDuration,
            int maxRetries = 3,
            int retryDelayMs = 100,
            CancellationToken ct = default);

        /// <summary>
        /// Execute a function with automatic lock management and return a value
        /// </summary>
        Task<(bool Success, T? Result)> ExecuteWithLockAsync<T>(
            string lockKey,
            Func<CancellationToken, Task<T>> action,
            TimeSpan lockDuration,
            int maxRetries = 3,
            int retryDelayMs = 100,
            CancellationToken ct = default);
    }
}
