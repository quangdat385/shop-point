namespace ShopDev.Application.Utils
{
    using System.Threading.Tasks;
    public static class GenerateHash
    {
        public static async Task<string> GenerateHashAsync(string input)
        {
            return await Task.Run(() =>
            {
                using (var sha256 = System.Security.Cryptography.SHA256.Create())
                {
                    var bytes = System.Text.Encoding.UTF8.GetBytes(input);
                    var hashBytes = sha256.ComputeHash(bytes);
                    return Convert.ToBase64String(hashBytes);
                }
            });
        }
    }
}
