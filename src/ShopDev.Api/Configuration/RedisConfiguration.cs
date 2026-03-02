using StackExchange.Redis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace ShopDev.Api.Configuration
{
    /// <summary>
    /// Redis Cache Configuration
    /// </summary>
    public static class RedisConfiguration
    {
        /// <summary>
        /// Add Redis Distributed Cache Services
        /// </summary>
        public static IServiceCollection AddRedisConfiguration(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            try
            {
                var redisConnection = configuration.GetConnectionString("Redis")
                    ?? "localhost:6379";

                Log.Information("🔴 Initializing Redis Connection: {RedisConnection}", MaskPassword(redisConnection));

                // ✅ Parse Redis Connection String
                ConfigurationOptions redisOptions;

                if (redisConnection.StartsWith("redis://", StringComparison.OrdinalIgnoreCase) || 
                    redisConnection.StartsWith("rediss://", StringComparison.OrdinalIgnoreCase))
                {
                    Log.Information("📝 Detected redis:// URI format - Using manual parsing");
                    redisOptions = ParseRedisUri(redisConnection);
                }
                else
                {
                    Log.Information("📝 Detected simple host:port format");
                    redisOptions = ConfigurationOptions.Parse(redisConnection);
                }

                // ✅ Configure connection options
                redisOptions.AbortOnConnectFail = false;
                redisOptions.ConnectTimeout = 15000;  // 15 seconds
                redisOptions.SyncTimeout = 15000;
                redisOptions.DefaultDatabase = 0;
                redisOptions.AllowAdmin = false;

                Log.Information("🔵 Redis Options:");
                Log.Information("   - Endpoints: {Endpoints}", 
                    string.Join(", ", redisOptions.EndPoints.Select(ep => ep.ToString())));
                Log.Information("   - Default DB: {DB}", redisOptions.DefaultDatabase);
                Log.Information("   - Connect Timeout: {Timeout}ms", redisOptions.ConnectTimeout);
                Log.Information("   - Password Required: {HasPassword}", !string.IsNullOrEmpty(redisOptions.Password));

                // ✅ Add Redis Connection Multiplexer (Singleton)
                services.AddSingleton<IConnectionMultiplexer>(sp =>
                {
                    IConnectionMultiplexer? connection = null;
                    try
                    {
                        Log.Information("📡 Attempting to connect to Redis...");
                        connection = ConnectionMultiplexer.Connect(redisOptions);

                        if (connection == null)
                        {
                            Log.Error("❌ ConnectionMultiplexer.Connect returned null");
                            throw new InvalidOperationException("Redis connection multiplexer is null");
                        }

                        Log.Information("✅ Connection object created. IsConnected: {IsConnected}", connection.IsConnected);

                        if (connection.IsConnected)
                        {
                            Log.Information("✅ Redis Connection Established Successfully");

                            // Log connection details
                            var endpoints = connection.GetEndPoints();
                            foreach (var endpoint in endpoints)
                            {
                                Log.Information("   - Connected to: {Endpoint}", endpoint);
                            }

                            return connection;
                        }
                        else
                        {
                            Log.Warning("⚠️ Connection created but IsConnected = false");
                            return connection;
                        }
                    }
                    catch (RedisConnectionException ex)
                    {
                        Log.Error(ex, "❌ Redis Connection Failed - {ErrorMessage}", ex.Message);
                        
                        if (connection != null)
                        {
                            try { connection.Dispose(); } catch { }
                        }
                        
                        throw;
                    }
                    catch (TimeoutException ex)
                    {
                        Log.Error(ex, "❌ Redis Connection Timeout - {ErrorMessage}", ex.Message);
                        Log.Error("   - Possible causes: Network unreachable, Redis server down, Firewall blocking connection");
                        
                        if (connection != null)
                        {
                            try { connection.Dispose(); } catch { }
                        }
                        
                        throw;
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "❌ Unexpected error connecting to Redis - {ErrorType}: {ErrorMessage}", 
                            ex.GetType().Name, ex.Message);
                        
                        if (connection != null)
                        {
                            try { connection.Dispose(); } catch { }
                        }
                        
                        throw;
                    }
                });

                // ✅ Add Distributed Redis Cache
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisConnection;
                    options.InstanceName = "ShopDev:";
                });

                Log.Information("🟢 Redis Configuration Completed");

                return services;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Failed to configure Redis - Using Memory Cache as Fallback");
                Log.Error("   - Exception Details: {ErrorMessage}", ex.Message);

                // Fallback to Memory Cache
                services.AddMemoryCache();

                return services;
            }
        }

        /// <summary>
        /// Test Redis Connection
        /// </summary>
        public static async Task TestRedisConnectionAsync(IApplicationBuilder app)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                try
                {
                    var connection = scope.ServiceProvider.GetService<IConnectionMultiplexer>();

                    Log.Information("🧪 Testing Redis Connection...");
                    
                    if (connection == null)
                    {
                        Log.Warning("⚠️ IConnectionMultiplexer is null - Redis is not configured");
                        return;
                    }

                    if (connection.IsConnected)
                    {
                        Log.Information("✅ Redis is connected");

                        var endpoints = connection.GetEndPoints();
                        if (endpoints == null || endpoints.Length == 0)
                        {
                            Log.Warning("⚠️ Redis server endpoint not found");
                            return;
                        }

                        var endpoint = endpoints.FirstOrDefault();
                        if (endpoint == null)
                        {
                            Log.Warning("⚠️ Redis server endpoint is null");
                            return;
                        }

                        var server = connection.GetServer(endpoint);
                        if (server == null)
                        {
                            Log.Warning("⚠️ Redis server instance is null");
                            return;
                        }

                        // ✅ Test PING command (doesn't require admin)
                        try
                        {
                            var ping = await server.PingAsync();
                            Log.Information("✅ Redis Ping Response: {PingTime}ms", ping.TotalMilliseconds);
                        }
                        catch (Exception ex)
                        {
                            Log.Warning(ex, "⚠️ Redis PING failed");
                        }

                        // ✅ Test simple SET/GET (doesn't require admin)
                        try
                        {
                            var db = connection.GetDatabase();
                            var testKey = "ShopDev:HealthCheck";
                            var testValue = Guid.NewGuid().ToString();
                            
                            // SET
                            var setResult = await db.StringSetAsync(testKey, testValue, expiry: TimeSpan.FromSeconds(10));
                            if (setResult)
                            {
                                Log.Information("✅ Redis SET command successful");
                            }
                            
                            // GET
                            var getValue = await db.StringGetAsync(testKey);
                            if (getValue == testValue)
                            {
                                Log.Information("✅ Redis GET command successful");
                            }
                            
                            // CLEANUP
                            await db.KeyDeleteAsync(testKey);
                        }
                        catch (Exception ex)
                        {
                            Log.Warning(ex, "⚠️ Redis SET/GET test failed");
                        }

                        // ✅ Try INFO command only if admin mode is enabled
                        try
                        {
                            // Check if admin mode is enabled by attempting INFO
                            var info = await server.InfoAsync();
                            if (info != null && info.Length > 0)
                            {
                                var serverSection = info[0];
                                if (serverSection != null)
                                {
                                    Log.Information("📊 Redis Server Info:");
                                    PrintRedisInfo(serverSection, "connected_clients", "Connected Clients");
                                    PrintRedisInfo(serverSection, "used_memory_human", "Used Memory");
                                    PrintRedisInfo(serverSection, "total_commands_processed", "Total Commands");
                                    PrintRedisInfo(serverSection, "uptime_in_seconds", "Uptime");
                                    PrintRedisInfo(serverSection, "redis_version", "Redis Version");
                                }
                            }
                        }
                        catch (RedisCommandException ex) when (ex.Message.Contains("admin mode"))
                        {
                            Log.Information("ℹ️ Admin mode is disabled (for security) - INFO command not available");
                        }
                        catch (Exception ex)
                        {
                            Log.Warning(ex, "⚠️ Could not retrieve Redis server info");
                        }

                        Log.Information("🟢 Redis is ready for caching operations");
                    }
                    else
                    {
                        Log.Warning("⚠️ Redis is not connected - Application will use Memory Cache");
                        Log.Warning("   - Check Redis server status, network connectivity, and credentials");
                    }
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "⚠️ Redis Connection Test Failed");
                }
            }
        }

        // ==================== PRIVATE HELPER METHODS ====================

        /// <summary>
        /// Parse redis:// URI format connection strings
        /// Format: redis://:password@host:port/db
        /// </summary>
        private static ConfigurationOptions ParseRedisUri(string uri)
        {
            try
            {
                Log.Information("🔍 Parsing Redis URI manually...");
                
                // ✅ Remove the scheme
                var schemeIndex = uri.IndexOf("://");
                if (schemeIndex < 0)
                    throw new ArgumentException("Invalid Redis URI format");

                var uriWithoutScheme = uri.Substring(schemeIndex + 3);
                Log.Information("   - URI without scheme: {Uri}", MaskPassword(uriWithoutScheme));

                // ✅ Split by @
                string? password = null;
                string hostPortDb;

                var atIndex = uriWithoutScheme.LastIndexOf("@");
                if (atIndex > 0)
                {
                    // Has authentication
                    var authPart = uriWithoutScheme.Substring(0, atIndex);
                    hostPortDb = uriWithoutScheme.Substring(atIndex + 1);

                    // Extract password (format: :password)
                    if (authPart.StartsWith(":"))
                    {
                        password = authPart.Substring(1);
                        Log.Information("   - Password found");
                    }
                }
                else
                {
                    hostPortDb = uriWithoutScheme;
                }

                // ✅ Parse host:port/db
                var slashIndex = hostPortDb.IndexOf("/");
                string hostPort;
                int db = 0;

                if (slashIndex > 0)
                {
                    hostPort = hostPortDb.Substring(0, slashIndex);
                    var dbPart = hostPortDb.Substring(slashIndex + 1);
                    
                    if (int.TryParse(dbPart, out var parsedDb))
                    {
                        db = parsedDb;
                    }
                }
                else
                {
                    hostPort = hostPortDb;
                }

                // ✅ Split host and port
                var colonIndex = hostPort.LastIndexOf(":");
                if (colonIndex <= 0)
                    throw new ArgumentException("Invalid host:port format");

                var host = hostPort.Substring(0, colonIndex);
                var portString = hostPort.Substring(colonIndex + 1);

                if (!int.TryParse(portString, out var port))
                    throw new ArgumentException($"Invalid port: {portString}");

                Log.Information("   - Parsed: Host={Host}, Port={Port}, DB={DB}, HasPassword={HasPassword}",
                    host, port, db, !string.IsNullOrEmpty(password));

                // ✅ Create ConfigurationOptions
                var options = new ConfigurationOptions
                {
                    DefaultDatabase = db,
                    AbortOnConnectFail = false,
                    ConnectTimeout = 15000,
                    SyncTimeout = 15000
                };

                options.EndPoints.Add(host, port);

                if (!string.IsNullOrEmpty(password))
                {
                    options.Password = password;
                }

                Log.Information("✅ Successfully parsed Redis URI");
                Log.Information("   - Endpoints: {Endpoints}", 
                    string.Join(", ", options.EndPoints.Select(ep => ep.ToString())));

                return options;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "❌ Failed to parse Redis URI: {Uri}", MaskPassword(uri));
                throw;
            }
        }

        /// <summary>
        /// Mask password in connection string for logging
        /// </summary>
        private static string MaskPassword(string connectionString)
        {
            if (string.IsNullOrEmpty(connectionString))
                return connectionString;

            if (connectionString.Contains("@"))
            {
                var parts = connectionString.Split("@");
                return parts[0].Substring(0, Math.Min(10, parts[0].Length)) + ":****@" + parts[1];
            }

            return connectionString;
        }

        /// <summary>
        /// Helper method to print Redis info
        /// </summary>
        private static void PrintRedisInfo(IGrouping<string, KeyValuePair<string, string>> serverSection, string key, string label)
        {
            try
            {
                var item = serverSection.FirstOrDefault(kvp => kvp.Key == key);
                if (!string.IsNullOrEmpty(item.Value))
                {
                    Log.Information("   - {Label}: {Value}", label, item.Value);
                }
            }
            catch
            {
                // Silently skip if key not found
            }
        }
    }
}
