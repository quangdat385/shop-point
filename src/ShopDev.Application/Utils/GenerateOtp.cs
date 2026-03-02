namespace ShopDev.Application.Utils
{
    using System.Threading.Tasks;
   public static class GenerateOtp
    {
        // Generate a 6-digit OTP
        public static int Generate()
        {
            var random = new Random();
            int otpValue = random.Next(100000, 999999); // Generates a number between 100000 and 999999
            return otpValue;
        }
    }
}
