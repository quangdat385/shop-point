using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ShopDev.Application.Interfaces;
using Microsoft.Extensions.Configuration;
namespace ShopDev.Application.Services
{
    public class AwsSesEmailService: IAwsSesEmailService
    {
        private readonly ISendMailConfig _emailConfig;

        public AwsSesEmailService(ISendMailConfig config)
        {
            _emailConfig = config;
        }

        public async Task<bool> SendEmailAsync(string to, string subject, string body)
        {
            await _emailConfig.SendEmailAsync(to, subject, body);
            return true;
        }
    }
}
