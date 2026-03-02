namespace ShopDev.Infrastructure.ThirdParty
{
    using Amazon;
    using Amazon.SimpleEmail;
    using Amazon.SimpleEmail.Model;
    using SesMessage = Amazon.SimpleEmail.Model.Message;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Interfaces;
    using Microsoft.Extensions.Configuration;
    public class SendMailConfig: ISendMailConfig
    {
        private readonly string _accessKey;
        private readonly string _secretKey;
        private readonly string _region;
        private readonly string _sourceEmail;

        public SendMailConfig(IConfiguration config)
        {
            _accessKey = config["AWS:AccessKey"];
            _secretKey = config["AWS:SecretKey"];
            _region = config["AWS:Region"];
            _sourceEmail = config["AWS:Domain"];
        }
        public async Task<bool> SendEmailAsync(string to, string subject, string body)
        {
            using var client = new AmazonSimpleEmailServiceClient(_accessKey, _secretKey, RegionEndpoint.GetBySystemName(_region));
            var sendRequest = new SendEmailRequest
            {
                Source = _sourceEmail, // Địa chỉ đã verify với SES
                Destination = new Destination { ToAddresses = new List<string> { to } },
                Message = new SesMessage
                {
                    Subject = new Content(subject),
                    Body = new Body { Html = new Content(body) }
                }
            };

            var response = await client.SendEmailAsync(sendRequest);
            return response.HttpStatusCode == System.Net.HttpStatusCode.OK;
        }

    }
}
