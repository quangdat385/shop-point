namespace ShopDev.Application.Models
{
    /// <summary>
    /// Connection information model
    /// </summary>
    public class ConnectionInfo
    {
        public long UserId
        {
            get; set;
        }
        public string ConnectionId { get; set; } = string.Empty;
        public string? DeviceId
        {
            get; set;
        }
        public string? DeviceType
        {
            get; set;
        }
        public string? UserAgent
        {
            get; set;
        }
        public string? IpAddress
        {
            get; set;
        }
    }
}
