namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    public interface IAwsSesEmailService
    {
        Task<bool> SendEmailAsync(string to, string subject, string body);
    }
}
