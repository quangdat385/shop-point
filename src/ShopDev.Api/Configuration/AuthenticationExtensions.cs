using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using ShopDev.Api.DTOs;
using ShopDev.Application.Shared;

namespace ShopDev.Api.Configuration
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
                {
                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = context =>
                        {
                            var err = context.ErrorDescription ?? context.Error ?? "Authentication required";
                            context.HandleResponse();
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            context.Response.ContentType = "application/json";
                            var payload = JsonSerializer.Serialize(new ErrorResponse<string>(err, "Unauthorized", (int)AppErrorCode.UNAUTHORIZED_ACCESS));
                            return context.Response.WriteAsync(payload);
                        },
                        OnForbidden = context =>
                        {
                            var err = "You don't have permission to access this resource.";
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
                            context.Response.ContentType = "application/json";
                            var payload = JsonSerializer.Serialize(new ErrorResponse<string>(err, "Forbidden", (int)AppErrorCode.FORBIDDEN));
                            return context.Response.WriteAsync(payload);
                        },
                        OnAuthenticationFailed = context =>
                        {
                            var ex = context.Exception;
                            var type = ex.GetType().Name;
                            var err = type switch
                            {
                                "SecurityTokenExpiredException" => "Token has expired.",
                                "SecurityTokenInvalidSignatureException" => "Invalid token signature,",
                                "SecurityTokenInvalidAudienceException" => "INVALID_AUDIENCE",
                                "SecurityTokenInvalidIssuerException" => "INVALID_ISSUER",
                                "SecurityTokenInvalidLifetimeException" => "INVALID_LIFETIME",
                                _ => "Authentication failed due to an unknown error."
                            };
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            context.Response.ContentType = "application/json";
                            int code = err == "Token has expired." ? (int)AppErrorCode.TOKEN_EXPIRED : (int)AppErrorCode.UNAUTHORIZED_ACCESS;
                            var payload = JsonSerializer.Serialize(new ErrorResponse<string>(err, "Unauthorized", code));
                            return context.Response.WriteAsync(payload);
                        }
                    };

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidAudience = configuration["Jwt:Audience"],
                        RoleClaimType = ClaimTypes.Role,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"] ?? "YourDefaultSecretKey12345"))
                    };
                });

            return services;
        }
    }
}
