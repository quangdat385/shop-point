using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ShopDev.Api.Configuration
{
    public static class CorsExtensions
    {
        public static IServiceCollection AddCustomCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("DevCorsPolicy", policy =>
                {
                    policy.WithOrigins(
                        "http://localhost:5220",
                        "https://localhost:7224",
                        "http://localhost:3000",
                        "http://localhost:4200",
                        "http://localhost:5173"
                    )
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
                });

                options.AddPolicy("ProductionCorsPolicy", policy =>
                {
                    policy.WithOrigins(
                    "https://shopdev.com",
                    "https://www.shopdev.com",
                    "https://api.shopdev.com"
                    )
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
                });
            });
            return services;
        }

        public static IServiceCollection AddCustomJsonOptions(this IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                    {
                        var errors = context.ModelState
                            .Where(x => x.Value != null && x.Value.Errors.Count > 0)
                            .ToDictionary(
                                kvp => kvp.Key,
                                kvp => kvp.Value != null ?
                                kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                            : Array.Empty<string>()
                            );

                        return new BadRequestObjectResult(new
                        {
                            message = "Validation failed",
                            errors
                        });
                    };
            }
            );

            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // ✅ Bỏ qua null và default values
                    options.JsonSerializerOptions.DefaultIgnoreCondition =
                        JsonIgnoreCondition.WhenWritingDefault;

                    // ✅ FIX STACK OVERFLOW: Bỏ qua circular references
                    options.JsonSerializerOptions.ReferenceHandler =
                        ReferenceHandler.IgnoreCycles;

                    // ✅ Giới hạn độ sâu để tránh stack overflow
                    options.JsonSerializerOptions.MaxDepth = 32;

                    options.JsonSerializerOptions.WriteIndented = false;

                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                    options.JsonSerializerOptions.Converters.Add(new UtcDateTimeConverter());
                }
                );

            return services;
        }
    }

    public class UtcDateTimeConverter : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var dateString = reader.GetString();
            if (DateTime.TryParse(dateString, out var date))
            {
                return DateTime.SpecifyKind(date, DateTimeKind.Utc);
            }
            return DateTime.UtcNow;
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            var utcValue = value.Kind == DateTimeKind.Utc
                ? value
                : value.ToUniversalTime();

            writer.WriteStringValue(utcValue.ToString("yyyy-MM-ddTHH:mm:ss.ffffffZ"));
        }
    }

    public class UtcNullableDateTimeConverter : JsonConverter<DateTime?>
    {
        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var dateString = reader.GetString();
            if (string.IsNullOrEmpty(dateString))
                return null;

            if (DateTime.TryParse(dateString, out var date))
            {
                return DateTime.SpecifyKind(date, DateTimeKind.Utc);
            }
            return null;
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            var utcValue = value.Value.Kind == DateTimeKind.Utc
                ? value.Value
                : value.Value.ToUniversalTime();

            writer.WriteStringValue(utcValue.ToString("yyyy-MM-ddTHH:mm:ss.ffffffZ"));
        }
    }
}
