using Microsoft.EntityFrameworkCore;
using Serilog;
using ShopDev.Api.Configuration;
using ShopDev.Api.Middlewares;
using ShopDev.Api.Filers;
using ShopDev.Persistence;
using Microsoft.AspNetCore.SignalR;
using ShopDev.Api.Hubs;
using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.ResponseCompression;
using System.IO.Compression;

var builder = WebApplication.CreateBuilder(args);
// Thêm ở đầu builder.Services
builder.Services.AddResponseCompression(options =>
{
    options.Providers.Add<GzipCompressionProvider>();
    options.Providers.Add<BrotliCompressionProvider>();
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
        new[] { "application/json", "text/json" }
    );
    options.EnableForHttps = true;
});

builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;  // ⚡ Nhanh hơn Optimal
});
// ==================== LOGGING ====================
builder.Services.AddLogging(loggingBuilder =>
{
    loggingBuilder.ClearProviders();
    loggingBuilder.AddSerilog(dispose: true);
});
builder.Host.UseSerilog((ctx, lc) => lc.ReadFrom.Configuration(ctx.Configuration));

// ==================== DATABASE ====================
builder.Services.AddDatabaseConfiguration(builder.Configuration);

// ==================== REDIS CACHE ====================
builder.Services.AddRedisConfiguration(builder.Configuration);

// ==================== SERVICES & REPOSITORIES ====================
builder.Services.AddApplicationServices();
builder.Services.AddRepositories();
builder.Services.AddCachingServices();

// ==================== HTTP CLIENT ====================
builder.Services.AddHttpClientPolicies();

// ==================== CORS & JSON ====================
builder.Services.AddCustomCors();
builder.Services.AddCustomJsonOptions();

// ==================== AUTHENTICATION & AUTHORIZATION ====================
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddCustomAuthorization();

// ==================== SWAGGER ====================
builder.Services.AddSwaggerConfiguration();

// ==================== RATE LIMITING ====================
builder.Services.AddRateLimitingPolicies();

// ✅ Add SignalR với custom configuration
builder.Services.AddCustomSignalR();

// ✅ Hoặc sử dụng Redis cho scaling (optional):
// builder.Services.AddCustomSignalRWithRedis("localhost:6379");

// ✅ Add Hub Filters (logging, rate limiting)
builder.Services.AddSingleton<IHubFilter, LoggingHubFilter>();
builder.Services.AddSingleton<IHubFilter, RateLimitingHubFilter>();

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressMapClientErrors = false;
    });

// ==================== BUILD APP ====================
var app = builder.Build();

// ==================== MIDDLEWARE PIPELINE ====================
if (app.Environment.IsDevelopment())
{
    app.UseResponseCompression();
    app.UseSwaggerConfiguration();
}

app.UseHttpsRedirection();

// Cấu hình Static Files cho uploads
var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "uploads");
if (!Directory.Exists(uploadsPath))
{
    Directory.CreateDirectory(uploadsPath);
}

app.UseStaticFiles(); // Serve wwwroot mặc định

// Serve uploads với tất cả loại file
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/api/v1/uploads",
    ServeUnknownFileTypes = true, // Cho phép serve tất cả loại file
    DefaultContentType = "application/octet-stream" // MIME type mặc định
});

app.UseRouting();

app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseCors("DevCorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.UseRateLimitingPolicies();
app.MapHub<ChatHub>("/api/v1/hubs/chats");
app.MapHub<NotificationHub>("/api/v1/hubs/notifications");

app.MapControllers();

// ==================== DATABASE MIGRATION & SEEDING ====================
await app.UseDatabaseMigrationAndSeeding();

// ==================== REDIS CONNECTION TEST ====================
await RedisConfiguration.TestRedisConnectionAsync(app);

// ==================== RUN APP ====================
Log.Information("🚀 ShopDev API is starting...");
app.Run();
Log.Information("🛑 ShopDev API has stopped.");
