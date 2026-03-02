using Polly;
using Polly.Extensions.Http;

namespace ShopDev.Api.Configuration
{
    public static class HttpClientExtensions
    {
        public static IServiceCollection AddHttpClientPolicies(this IServiceCollection services)
        {
            services.AddHttpClient("Downstream")
                .AddPolicyHandler(HttpPolicyExtensions
                .HandleTransientHttpError()
                .OrResult(r => (int)r.StatusCode == 429)
                .CircuitBreakerAsync(
                    handledEventsAllowedBeforeBreaking: 5,
                    durationOfBreak: TimeSpan.FromSeconds(30)))
                .AddPolicyHandler(HttpPolicyExtensions
                .HandleTransientHttpError()
                .OrResult(r => (int)r.StatusCode == 429)
                .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt))));

            return services;
        }
    }
}
