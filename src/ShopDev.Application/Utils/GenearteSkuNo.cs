namespace ShopDev.Application.Utils
{
    using System;
    public static class GenerateSkuNo
    {
        public static string NewSkuNo()
        {
            return "SKU-" + Guid.NewGuid().ToString("N").ToUpper();
        }
    }
}
