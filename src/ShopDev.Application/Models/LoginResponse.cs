using ShopDev.Domain.Entities;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
namespace ShopDev.Application.Models
{
    public class LoginResponse
    {
        [DefaultValue("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiY2RkZDRmQHlhaG9vLmNvbSIsImh0dHA6Ly9zY2hlbWFzLm1pY3Jvc29mdC5jb20vd3MvMjAwOC8wNi9pZGVudGl0eS9jbGFpbXMvcm9sZSI6WyJBZG1pbiIsIk1hbmFnZXIiLCJVc2VyIl0sImp0aSI6ImJmNTkyN2M0LTk2MGQtNDIyMy04MjZlLTM3NDFkYjI1MGQyMCIsImV4cCI6MTc2NDM5MjkyMCwiaXNzIjoieW91cl9qd3RfaXNzdWVyIiwiYXVkIjoieW91cl9qd3RfYXVkaWVuY2UifQ.LobUJcJFeoUBKpFxNtvRxrl7qpnffCiaCmdryxDibKo")]
        [JsonPropertyName("access_token")]
        public string Access_Token
        {
            get; set;
        } = string.Empty;
        [DefaultValue("8f3d2f4e-5b6c-4e1a-9f7e-2c3d4e5f6a7b")]
        [JsonPropertyName("refresh_token")]
        public string Refresh_Token
        {
            get; set;
        }= string.Empty;
        [JsonPropertyName("user")]
        public UserLogin User
        {
            get; set;
        }= new ();
    }
}
