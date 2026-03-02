using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Reflection;

namespace ShopDev.Api.Configuration
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "ShopDev API",
                    Version = "v1",
                    Description = "E-commerce Multi-Shop Platform API",
                    Contact = new OpenApiContact
                    {
                        Name = "ShopDev Team",
                        Email = "support@shopdev.com"
                    }
                });

                // ✅ FIX 1: Enable caching of schema with custom operation IDs
                c.CustomOperationIds(apiDesc =>
                    apiDesc.TryGetMethodInfo(out MethodInfo method)
                        ? method.Name
                        : null);

                // ✅ FIX 2: XML Comments - Enable only if file exists
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
                }

                // ✅ FIX 3: JWT Bearer Authentication
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer {token}'",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new List<string>()
                    }
                });

                // ✅ FIX 4: Ignore deprecated/obsolete endpoints
                c.IgnoreObsoleteActions();
                c.IgnoreObsoleteProperties();

                // ✅ FIX 5: Schema filter for optimization
                c.SchemaFilter<SchemaOptimizationFilter>();

                // ✅ FIX 6: Operation filter for performance
                c.OperationFilter<AuthorizeOperationFilter>();

                // ✅ FIX 7: Allow ReferencedSchemas only (reduce duplicate definitions)
                c.UseAllOfForInheritance();
            });

            return services;
        }

        public static IApplicationBuilder UseSwaggerConfiguration(this IApplicationBuilder app)
        {
            // ✅ Swagger middleware (without SerializeAsV2 - not supported in 9.x)
            app.UseSwagger();

            // ✅ Swagger UI configuration
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "ShopDev API V1");

                // ✅ FIX 8: UI Optimization (Swashbuckle 9.x compatible)
                c.DocExpansion(DocExpansion.None);      // ⚡ Don't expand endpoints by default
                c.DefaultModelsExpandDepth(1);         // ⚡ Collapse model definitions
                c.DefaultModelExpandDepth(0);          // ⚡ Don't expand individual schemas
                c.DisplayOperationId();                // Show operation ID
                c.ShowExtensions();                    // Show OpenAPI extensions
                c.EnableValidator();                   // Enable online validator
                c.EnablePersistAuthorization();        // Keep auth token between browser sessions
                
                // ✅ FIX 9: Custom Swagger UI resources
                c.InjectStylesheet("https://cdnjs.cloudflare.com/ajax/libs/swagger-ui/4.15.5/swagger-ui.min.css");
                
                // ✅ FIX 10: Disable presets that cause slowness
                c.ConfigObject.AdditionalItems.Clear();
            });

            return app;
        }
    }

    /// <summary>
    /// Custom filter to optimize schema generation
    /// Removes empty properties to reduce schema size
    /// </summary>
    public class SchemaOptimizationFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (schema?.Properties == null || schema.Properties.Count == 0)
                return;

            // ✅ Remove null/empty properties to reduce JSON size
            var keysToRemove = new List<string>();
            
            foreach (var property in schema.Properties)
            {
                // Skip if property has actual content
                if (property.Value?.Properties?.Count > 0)
                    continue;

                // Mark empty properties for removal
                if (property.Value?.Description == null && 
                    property.Value?.Type == null &&
                    property.Value?.Reference == null)
                {
                    keysToRemove.Add(property.Key);
                }
            }

            // Remove marked properties
            foreach (var key in keysToRemove)
            {
                schema.Properties.Remove(key);
            }
        }
    }

    /// <summary>
    /// Custom filter to add Authorize security requirement to protected endpoints
    /// Improves performance by handling auth in a single filter
    /// </summary>
    public class AuthorizeOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var hasAuthorize = context.MethodInfo?
                .GetCustomAttributes(true)
                .OfType<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>()
                .Any() ?? false;

            var hasAllowAnonymous = context.MethodInfo?
                .GetCustomAttributes(true)
                .OfType<Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute>()
                .Any() ?? false;

            // Add security requirement only for protected endpoints
            if (!hasAllowAnonymous && hasAuthorize)
            {
                if (operation.Security == null)
                    operation.Security = new List<OpenApiSecurityRequirement>();

                var bearerScheme = new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                };

                operation.Security.Add(new OpenApiSecurityRequirement
                {
                    { bearerScheme, new List<string>() }
                });
            }
        }
    }
}
