namespace ShopDev.Persistence.Seeders
{
    using ShopDev.Domain.Entities;
    using ShopDev.Persistence;
    using System.Collections.Generic;
    using ShopDev.Application.Utils;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Seeds User data - Initial admin and test users
    /// </summary>
    public static class UserSeeder
    {
        public static async Task SeedUsersAsync(
            AppDbContext context,
            IConfiguration configuration
        )
        {
            string adminEmail = configuration["Admin:Username"];
            string adminPassword = configuration["Admin:Password"]; // This should be a hashed password in production
            // Check if users already exist
            if (context.UserBases.Any())
                return;
            UserVerify adminVerify = new UserVerify
            {
                VerifyType = 1,
                VerifyKey = adminEmail,
                VerifyKeyHash = await GenerateHash.GenerateHashAsync(adminEmail),
                IsVerified = 1,
                VerifyOtp = "",
                IsDeleted = 0,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            await context.UserVerifies.AddAsync(adminVerify);
            await context.SaveChangesAsync();
            UserBase adminUser = new UserBase
            {
                UserAccount = adminEmail,
                UserPassword = PasswordHelper.HashPassword(adminPassword),
                UserSalt = "",
                IsTwoFactorEnabled = 0,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            await context.UserBases.AddAsync(adminUser);
            await context.SaveChangesAsync();
            UserInfo adminInfo = new UserInfo
            {
                UserAccount = adminEmail,
                UserNickname = "Admin",
                UserAvatar = "",
                UserState = 1,
                UserGender = 1,
                UserMobile = "",
                UserBirthday = null,
                UserEmail = adminEmail,
                UserIsAuthentication = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            await context.UserInfos.AddAsync(adminInfo);
            await context.SaveChangesAsync();
            List<UserUserRole> listUserRoles = new List<UserUserRole>()
            {
                new UserUserRole{ UserBase = adminUser, RoleId = 1 },
                new UserUserRole{ UserBase = adminUser, RoleId = 2 },
                new UserUserRole{ UserBase = adminUser, RoleId = 3  },
                new UserUserRole{ UserBase = adminUser, RoleId = 4  },
                new UserUserRole{ UserBase = adminUser, RoleId = 5  },
                new UserUserRole{ UserBase = adminUser, RoleId = 6  },
                new UserUserRole{ UserBase = adminUser, RoleId = 7  }
            };
            await context.UserUserRoles.AddRangeAsync(listUserRoles);
            await context.SaveChangesAsync();
            Shop defaultShop = new Shop
            {
                Id = 1,
                ShopName = "Đạt Nguyễn",
                OwnerId = adminUser.Id,
            };
            await context.Shops.AddAsync(defaultShop);
            await context.SaveChangesAsync();
        }
    }
}
