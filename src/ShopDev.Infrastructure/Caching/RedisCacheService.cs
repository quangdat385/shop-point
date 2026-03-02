using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using Serilog;
using ShopDev.Application.Interfaces;

namespace ShopDev.Infrastructure.Caching
{
    /// <summary>
    /// Redis Cache Service with Distributed Lock Support
    /// Prevents cache stampede and race conditions
    /// </summary>
    public class RedisCacheService : IRedisCacheService
    {
        private readonly IDistributedCache _cache;
        private readonly IConnectionMultiplexer _connectionMultiplexer;
        private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

        public RedisCacheService(IDistributedCache cache, IConnectionMultiplexer connectionMultiplexer)
        {
            _cache = cache;
            _connectionMultiplexer = connectionMultiplexer;
        }

        // ==================== Cache Operations ====================

        public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
        {
            try
            {
                var bytes = await _cache.GetAsync(key, ct);
                if (bytes is null)
                    return default;
                return JsonSerializer.Deserialize<T>(bytes, JsonOpts);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "⚠️ Error getting cache key: {Key}", key);
                return default;
            }
        }

        public async Task SetAsync<T>(
            string key,
            T value,
            TimeSpan? absoluteExpirationRelativeToNow = null,
            CancellationToken ct = default)
        {
            try
            {
                var bytes = JsonSerializer.SerializeToUtf8Bytes(value, JsonOpts);
                var opts = new DistributedCacheEntryOptions();
                if (absoluteExpirationRelativeToNow.HasValue)
                {
                    opts.AbsoluteExpirationRelativeToNow = absoluteExpirationRelativeToNow;
                }
                await _cache.SetAsync(key, bytes, opts, ct);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "⚠️ Error setting cache key: {Key}", key);
            }
        }

        public async Task<bool> SetResponseAsync<T>(
            string key,
            T value,
            TimeSpan? absoluteExpirationRelativeToNow = null,
            CancellationToken ct = default)
        {
            try
            {
                var bytes = JsonSerializer.SerializeToUtf8Bytes(value, JsonOpts);
                var opts = new DistributedCacheEntryOptions();
                if (absoluteExpirationRelativeToNow.HasValue)
                {
                    opts.AbsoluteExpirationRelativeToNow = absoluteExpirationRelativeToNow;
                }
                await _cache.SetAsync(key, bytes, opts, ct);
                return true;
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "⚠️ Error setting cache response for key: {Key}", key);
                return false;
            }
        }

        public async Task RemoveAsync(string key, CancellationToken ct = default)
        {
            try
            {
                await _cache.RemoveAsync(key, ct);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "⚠️ Error removing cache key: {Key}", key);
            }
        }

        public async Task RefreshAsync(string key, CancellationToken ct = default)
        {
            try
            {
                await _cache.RefreshAsync(key, ct);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "⚠️ Error refreshing cache key: {Key}", key);
            }
        }

        // ==================== Distributed Lock Operations ====================

        /// <summary>
        /// Acquire a distributed lock using Redis SET NX (Set if Not eXists)
        /// </summary>
        public async Task<bool> AcquireLockAsync(
            string lockKey,
            string lockValue,
            TimeSpan lockDuration,
            CancellationToken ct = default)
        {
            try
            {
                if (!_connectionMultiplexer.IsConnected)
                {
                    Log.Warning("⚠️ Redis is not connected, lock acquisition failed");
                    return false;
                }

                var db = _connectionMultiplexer.GetDatabase();

                // ✅ SET lockKey lockValue NX EX duration
                // NX: Only set if not exists (atomic operation)
                // EX: Set expiration in seconds (prevents lock from being held indefinitely)
                var lockAcquired = await db.StringSetAsync(
                    lockKey,
                    lockValue,
                    expiry: lockDuration,
                    when: When.NotExists
                );

                if (lockAcquired)
                {
                    Log.Debug("✅ Lock acquired: {LockKey}", lockKey);
                }
                else
                {
                    Log.Debug("⏳ Lock already held: {LockKey}", lockKey);
                }

                return lockAcquired;
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "❌ Error acquiring lock: {LockKey}", lockKey);
                return false;
            }
        }

        /// <summary>
        /// Release a distributed lock safely using Lua script
        /// Prevents accidental release of locks held by other processes
        /// </summary>
        public async Task<bool> ReleaseLockAsync(
            string lockKey,
            string lockValue,
            CancellationToken ct = default)
        {
            try
            {
                if (!_connectionMultiplexer.IsConnected)
                {
                    Log.Warning("⚠️ Redis is not connected, lock release failed");
                    return false;
                }

                var db = _connectionMultiplexer.GetDatabase();

                // ✅ Lua script ensures atomic read-compare-delete
                // This prevents accidentally deleting locks held by other processes
                const string luaScript = @"
                    if redis.call('get', KEYS[1]) == ARGV[1] then
                        return redis.call('del', KEYS[1])
                    else
                        return 0
                    end
                ";

                var result = await db.ScriptEvaluateAsync(
                    luaScript,
                    new RedisKey[] { lockKey },
                    new RedisValue[] { lockValue }
                );

                var lockReleased = (long)result! > 0;

                if (lockReleased)
                {
                    Log.Debug("✅ Lock released: {LockKey}", lockKey);
                }
                else
                {
                    Log.Warning("⚠️ Lock release failed - lock value mismatch: {LockKey}", lockKey);
                }

                return lockReleased;
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "❌ Error releasing lock: {LockKey}", lockKey);
                return false;
            }
        }

        /// <summary>
        /// Execute an action with automatic lock management
        /// Acquires lock, executes action, releases lock
        /// </summary>
        public async Task<bool> ExecuteWithLockAsync(
            string lockKey,
            Func<CancellationToken, Task> action,
            TimeSpan lockDuration,
            int maxRetries = 3,
            int retryDelayMs = 100,
            CancellationToken ct = default)
        {
            var lockValue = Guid.NewGuid().ToString();
            int retryCount = 0;

            while (retryCount < maxRetries)
            {
                // ✅ Try to acquire lock
                var lockAcquired = await AcquireLockAsync(lockKey, lockValue, lockDuration, ct);

                if (lockAcquired)
                {
                    try
                    {
                        Log.Information("🔒 Lock acquired, executing action: {LockKey}", lockKey);

                        // ✅ Execute the protected action
                        await action(ct);

                        Log.Information("✅ Action executed successfully: {LockKey}", lockKey);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "❌ Error executing action: {LockKey}", lockKey);
                        return false;
                    }
                    finally
                    {
                        // ✅ Always release lock
                        await ReleaseLockAsync(lockKey, lockValue, ct);
                    }
                }
                else
                {
                    retryCount++;
                    if (retryCount < maxRetries)
                    {
                        Log.Debug("⏳ Lock not acquired, retry {Attempt}/{MaxRetries} in {DelayMs}ms",
                            retryCount, maxRetries, retryDelayMs);

                        await Task.Delay(retryDelayMs, ct);
                    }
                    else
                    {
                        Log.Warning("❌ Max retries exceeded for lock: {LockKey}", lockKey);
                        return false;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Execute a function with automatic lock management and return result
        /// </summary>
        public async Task<(bool Success, T? Result)> ExecuteWithLockAsync<T>(
            string lockKey,
            Func<CancellationToken, Task<T>> action,
            TimeSpan lockDuration,
            int maxRetries = 3,
            int retryDelayMs = 100,
            CancellationToken ct = default)
        {
            var lockValue = Guid.NewGuid().ToString();
            int retryCount = 0;

            while (retryCount < maxRetries)
            {
                // ✅ Try to acquire lock
                var lockAcquired = await AcquireLockAsync(lockKey, lockValue, lockDuration, ct);

                if (lockAcquired)
                {
                    try
                    {
                        Log.Information("🔒 Lock acquired, executing action: {LockKey}", lockKey);

                        // ✅ Execute the protected action
                        var result = await action(ct);

                        Log.Information("✅ Action executed successfully: {LockKey}", lockKey);
                        return (true, result);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "❌ Error executing action: {LockKey}", lockKey);
                        return (false, default);
                    }
                    finally
                    {
                        // ✅ Always release lock
                        await ReleaseLockAsync(lockKey, lockValue, ct);
                    }
                }
                else
                {
                    retryCount++;
                    if (retryCount < maxRetries)
                    {
                        Log.Debug("⏳ Lock not acquired, retry {Attempt}/{MaxRetries} in {DelayMs}ms",
                            retryCount, maxRetries, retryDelayMs);

                        await Task.Delay(retryDelayMs, ct);
                    }
                    else
                    {
                        Log.Warning("❌ Max retries exceeded for lock: {LockKey}", lockKey);
                        return (false, default);
                    }
                }
            }

            return (false, default);
        }
    }
}
