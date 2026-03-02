namespace ShopDev.Application.Interfaces
{
    using System.Threading.Tasks;
    public interface ISendMailConfig
    {
        Task<bool> SendEmailAsync(string to, string subject, string body);
    }
}
