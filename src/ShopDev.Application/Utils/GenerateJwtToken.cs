using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Cryptography;

namespace ShopDev.Application.Utils
{
    public static class JwtTokenHelper
    {
        public static string GenerateJwtToken(string username,long userId, string[] roles, string key, string issuer, string audience, string jti, long[] shopIds)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, username),
                new Claim("userId", userId.ToString()),
                new Claim("username", username),
                new Claim("email", username),
            };
            if (shopIds.Length > 0)
            {
                foreach (var shopId in shopIds)
                {
                    claims.Add(new Claim("shopId", shopId.ToString()));
                }
            }
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, jti));

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(15),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // Generate a cryptographically secure refresh token (Base64Url-safe)
        public static string GenerateRefreshToken(int size = 64)
        {
            var bytes = new byte[size];
            RandomNumberGenerator.Fill(bytes);
            var base64 = Convert.ToBase64String(bytes);
            // Make the string URL-safe (optional) by stripping padding and replacing characters
            return base64.Replace("+", "-").Replace("/", "_").Replace("=", string.Empty);
        }
    }
}
