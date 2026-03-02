namespace ShopDev.Application.Utils
{
    using System;
    public static class GenerateSpuNo
    {
        public static string NewSpuNo()
        {
            return "SPU-" + Guid.NewGuid().ToString("N").ToUpper();
        }
    }
}
