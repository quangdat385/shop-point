# 🔐 HỆ THỐNG ROLES VÀ PERMISSIONS - SHOPDEV PLATFORM

## 📋 MỤC LỤC
1. [Tổng Quan](#tổng-quan)
2. [Các Roles Trong Hệ Thống](#các-roles-trong-hệ-thống)
3. [Chi Tiết Permissions](#chi-tiết-permissions)
4. [Role-Permission Mapping](#role-permission-mapping)
5. [Cấu Trúc Database](#cấu-trúc-database)
6. [Triển Khai Code](#triển-khai-code)
7. [Use Cases](#use-cases)

---

## 📌 TỔNG QUAN

ShopDev là một nền tảng e-commerce đa shop (multi-tenant marketplace) với hệ thống phân quyền phân cấp cho phép:
- Quản trị nền tảng tập trung
- Quản lý nhiều shop độc lập
- Phân quyền linh hoạt cho nhân viên shop
- Bảo mật và cách ly dữ liệu giữa các shop

### Nguyên Tắc Thiết Kế
✅ **Principle of Least Privilege**: Mỗi role chỉ có quyền tối thiểu cần thiết  
✅ **Separation of Concerns**: Tách biệt rõ ràng giữa platform admin và shop management  
✅ **Data Isolation**: Mỗi shop chỉ truy cập được dữ liệu của chính mình  
✅ **Scalability**: Dễ dàng mở rộng thêm roles và permissions mới  

---

## 🎭 CÁC ROLES TRONG HỆ THỐNG

### 1. **SystemAdmin** (Super Administrator)
**Cấp độ**: Cao nhất  
**Mô tả**: Quản trị viên hệ thống với quyền tối cao

#### Trách nhiệm
- Quản lý toàn bộ hệ thống và cấu hình
- Quản lý tất cả admins và roles
- Xử lý các vấn đề nghiêm trọng
- Truy cập database và logs
- Quản lý cấu hình bảo mật

#### Quyền Truy Cập
```
✅ Full CRUD trên tất cả entities
✅ Quản lý system settings
✅ Xem audit logs và activity logs
✅ Quản lý tất cả users (bao gồm Admins)
✅ Approve/Reject/Suspend shops
✅ Truy cập financial data (tất cả shops)
✅ Emergency system controls
✅ Database management tools
```

#### Hạn Chế
```
❌ Không nên thực hiện các tác vụ vận hành hàng ngày
❌ Chỉ nên can thiệp khi cần thiết
```

---

### 2. **Admin** (Platform Administrator)
**Cấp độ**: Cao  
**Mô tả**: Quản trị viên nền tảng, điều hành platform

#### Trách nhiệm
- Quản lý users (không bao gồm SystemAdmin)
- Duyệt và quản lý shops
- Quản lý categories và locations
- Xử lý disputes và reports
- Tạo platform-wide discounts
- Xem analytics và reports

#### Quyền Truy Cập
```
✅ UserBase, UserInfo, UserRole (CRUD - không bao gồm SystemAdmin)
✅ Shop (Read, Approve, Suspend, Reject)
✅ Category, Location (Full CRUD)
✅ ProductDiscount (Platform-wide promotions)
✅ Order (View all, Manage disputes)
✅ Store (Read all)
✅ Messages, Notifications (Moderate)
✅ View platform analytics
✅ Manage user reports
```

#### Hạn Chế
```
❌ Không thể xóa hoặc sửa SystemAdmin
❌ Không truy cập financial details của shops
❌ Không can thiệp vào vận hành nội bộ shop (trừ vi phạm)
❌ Không thể thay đổi system settings
```

---

### 3. **ShopOwner** (Chủ Shop)
**Cấp độ**: Shop Level (Cao nhất trong shop)  
**Mô tả**: Người sở hữu và chịu trách nhiệm chính về shop

#### Trách nhiệm
- Tạo và quản lý shop
- Quản lý toàn bộ sản phẩm của shop
- Quản lý kho hàng (inventory)
- Tuyển dụng và quản lý nhân viên (Managers, Sellers)
- Xử lý đơn hàng và hoàn tiền
- Tạo và quản lý khuyến mãi
- Xem báo cáo tài chính và doanh thu

#### Quyền Truy Cập
```
✅ Shop (Own shops - Full CRUD)
✅ Store (Own shops - Full CRUD)
✅ SdProduct, ProductSku, ProductMedia (Own products - Full CRUD)
✅ SkuInventory (Own products - Full CRUD)
✅ ProductDiscount (Own products - Full CRUD)
✅ Order (Own shop orders - Read, Update status, Refund)
✅ Cart (View for support purposes)
✅ UserBase (Shop staff - Create, Read, Update)
✅ Messages (Manage customer communications)
✅ Shop analytics and reports
✅ Financial dashboard
```

#### Hạn Chế
```
❌ Không truy cập dữ liệu của shops khác
❌ Không tạo platform-wide discounts
❌ Không thay đổi platform settings
❌ Không xem dữ liệu customers của shops khác
```

---

### 4. **ShopManager** (Quản Lý Shop)
**Cấp độ**: Shop Level (Cao)  
**Mô tả**: Quản lý vận hành shop, được ShopOwner ủy quyền

#### Trách nhiệm
- Quản lý sản phẩm và kho hàng
- Xử lý đơn hàng
- Quản lý nhân viên bán hàng (Sellers)
- Tạo báo cáo vận hành
- Tạo khuyến mãi (cần approval)
- Hỗ trợ khách hàng

#### Quyền Truy Cập
```
✅ SdProduct, ProductSku (Assigned shop - Full CRUD)
✅ SkuInventory (Assigned shop - Update)
✅ Order (Assigned shop - Read, Update status)
✅ ProductDiscount (Assigned shop - Create with approval)
✅ Store (Assigned shop - Read)
✅ Messages (Customer support)
✅ UserBase (Sellers only - Create, Read, Update)
✅ View operational reports
```

#### Hạn Chế
```
❌ Không xóa shop
❌ Không quản lý ShopOwner hoặc ShopManagers khác
❌ Không xem full financial reports
❌ Không approve refunds > limit
❌ Không truy cập shops khác
```

---

### 5. **Seller** (Nhân Viên Bán Hàng)
**Cấp độ**: Shop Level (Thấp)  
**Mô tả**: Nhân viên xử lý đơn hàng và hỗ trợ khách

#### Trách nhiệm
- Xử lý đơn hàng hàng ngày
- Cập nhật trạng thái đơn hàng
- Hỗ trợ khách hàng qua chat
- Kiểm tra inventory
- Tạo báo cáo bán hàng cơ bản

#### Quyền Truy Cập
```
✅ SdProduct, ProductSku (Assigned shop - Read only)
✅ SkuInventory (Assigned shop - Read only)
✅ Order (Assigned shop - Read, Update status)
✅ Cart (View for support)
✅ Messages (Customer support)
✅ Create basic sales reports
```

#### Hạn Chế
```
❌ Không tạo/sửa/xóa products
❌ Không quản lý discounts
❌ Không xem financial reports
❌ Không quản lý users
❌ Không process refunds
❌ Không truy cập inventory management
```

---

### 6. **Customer** (Khách Hàng)
**Cấp độ**: User Level  
**Mô tả**: Người dùng mua hàng trên platform

#### Trách nhiệm
- Duyệt và mua sản phẩm
- Quản lý giỏ hàng
- Đặt và theo dõi đơn hàng
- Đánh giá sản phẩm
- Quản lý địa chỉ giao hàng

#### Quyền Truy Cập
```
✅ SdProduct, ProductSku (Read only - public data)
✅ Shop, Store (Read only - public info)
✅ Category, Location (Read only)
✅ Cart (Own cart - Full CRUD)
✅ Order (Own orders - Read, Cancel)
✅ Address (Own addresses - Full CRUD)
✅ UserInfo (Own profile - Read, Update)
✅ Messages (Send to shops)
✅ Notifications (Receive)
✅ Reviews (Create, Edit own reviews)
```

#### Hạn Chế
```
❌ Không truy cập dữ liệu users khác
❌ Không quản lý products
❌ Không truy cập admin features
❌ Không xem inventory levels
❌ Không truy cập financial data
```

---

### 7. **Guest** (Khách Vãng Lai)
**Cấp độ**: Anonymous  
**Mô tả**: Người dùng chưa đăng ký/đăng nhập

#### Quyền Truy Cập
```
✅ SdProduct, ProductSku (Read only - limited)
✅ Shop, Store (Read only - public info)
✅ Category (Read only)
✅ Search products
✅ View product details
✅ Register account
```

#### Hạn Chế
```
❌ Không thêm vào cart
❌ Không đặt hàng
❌ Không liên hệ support
❌ Không xem full product details
❌ Không đánh giá/review
```

---

## 🔑 CHI TIẾT PERMISSIONS

### User Management Permissions
| Permission | Code | SystemAdmin | Admin | ShopOwner | ShopManager | Seller | Customer |
|-----------|------|:-----------:|:-----:|:---------:|:-----------:|:------:|:--------:|
| View All Users | `Permissions.Users.View.All` | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| View User | `Permissions.Users.View` | ✅ | ✅ | ✅* | ✅* | ❌ | ❌ |
| Create User | `Permissions.Users.Create` | ✅ | ✅ | ✅* | ✅** | ❌ | ❌ |
| Update User | `Permissions.Users.Update` | ✅ | ✅ | ✅* | ✅* | ❌ | ❌ |
| Delete User | `Permissions.Users.Delete` | ✅ | ✅ | ✅* | ❌ | ❌ | ❌ |
| Manage Roles | `Permissions.Users.ManageRoles` | ✅ | ✅ | ✅* | ❌ | ❌ | ❌ |

*\*Chỉ trong phạm vi shop của mình*  
*\*\*Chỉ có thể tạo Seller*

### Shop Management Permissions
| Permission | Code | SystemAdmin | Admin | ShopOwner | ShopManager | Seller | Customer |
|-----------|------|:-----------:|:-----:|:---------:|:-----------:|:------:|:--------:|
| View All Shops | `Permissions.Shops.View.All` | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| View Own Shop | `Permissions.Shops.View.Own` | ✅ | ✅ | ✅ | ✅ | ✅ | ❌ |
| Create Shop | `Permissions.Shops.Create` | ✅ | ✅ | ✅ | ❌ | ❌ | ❌ |
| Update Shop | `Permissions.Shops.Update` | ✅ | ✅ | ✅ | ❌ | ❌ | ❌ |
| Delete Shop | `Permissions.Shops.Delete` | ✅ | ✅ | ✅ | ❌ | ❌ | ❌ |
| Approve Shop | `Permissions.Shops.Approve` | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| Suspend Shop | `Permissions.Shops.Suspend` | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |

### Product Management Permissions
| Permission | Code | SystemAdmin | Admin | ShopOwner | ShopManager | Seller | Customer |
|-----------|------|:-----------:|:-----:|:---------:|:-----------:|:------:|:--------:|
| View All Products | `Permissions.Products.View.All` | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| View Own Products | `Permissions.Products.View.Own` | ✅ | ✅ | ✅ | ✅ | ✅ | ❌ |
| View Public Products | `Permissions.Products.View.Public` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| Create Product | `Permissions.Products.Create` | ✅ | ❌ | ✅ | ✅ | ❌ | ❌ |
| Update Product | `Permissions.Products.Update` | ✅ | ❌ | ✅ | ✅ | ❌ | ❌ |
| Delete Product | `Permissions.Products.Delete` | ✅ | ❌ | ✅ | ✅ | ❌ | ❌ |
| Manage Inventory | `Permissions.Products.ManageInventory` | ✅ | ❌ | ✅ | ✅ | ❌ | ❌ |

### Order Management Permissions
| Permission | Code | SystemAdmin | Admin | ShopOwner | ShopManager | Seller | Customer |
|-----------|------|:-----------:|:-----:|:---------:|:-----------:|:------:|:--------:|
| View All Orders | `Permissions.Orders.View.All` | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| View Shop Orders | `Permissions.Orders.View.Shop` | ✅ | ✅ | ✅ | ✅ | ✅ | ❌ |
| View Own Orders | `Permissions.Orders.View.Own` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| Create Order | `Permissions.Orders.Create` | ✅ | ❌ | ❌ | ❌ | ❌ | ✅ |
| Process Order | `Permissions.Orders.Process` | ✅ | ❌ | ✅ | ✅ | ✅ | ❌ |
| Cancel Order | `Permissions.Orders.Cancel` | ✅ | ✅ | ✅ | ✅ | ❌ | ✅* |
| Refund Order | `Permissions.Orders.Refund` | ✅ | ✅ | ✅ | ✅** | ❌ | ❌ |

*\*Chỉ có thể cancel đơn hàng của chính mình trong thời gian cho phép*  
*\*\*Có thể có limit về số tiền*

### Discount Management Permissions
| Permission | Code | SystemAdmin | Admin | ShopOwner | ShopManager | Seller | Customer |
|-----------|------|:-----------:|:-----:|:---------:|:-----------:|:------:|:--------:|
| Create Platform Discount | `Permissions.Discounts.Create.Platform` | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| Create Shop Discount | `Permissions.Discounts.Create.Shop` | ✅ | ❌ | ✅ | ✅* | ❌ | ❌ |
| Update Discount | `Permissions.Discounts.Update` | ✅ | ✅ | ✅ | ✅ | ❌ | ❌ |
| Delete Discount | `Permissions.Discounts.Delete` | ✅ | ✅ | ✅ | ❌ | ❌ | ❌ |
| View Discounts | `Permissions.Discounts.View` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |

*\*Cần approval từ ShopOwner*

### Category & Location Permissions
| Permission | Code | SystemAdmin | Admin | ShopOwner | ShopManager | Seller | Customer |
|-----------|------|:-----------:|:-----:|:---------:|:-----------:|:------:|:--------:|
| Manage Categories | `Permissions.Categories.Manage` | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| View Categories | `Permissions.Categories.View` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| Manage Locations | `Permissions.Locations.Manage` | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| View Locations | `Permissions.Locations.View` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |

### Reports & Analytics Permissions
| Permission | Code | SystemAdmin | Admin | ShopOwner | ShopManager | Seller | Customer |
|-----------|------|:-----------:|:-----:|:---------:|:-----------:|:------:|:--------:|
| View Platform Reports | `Permissions.Reports.View.Platform` | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| View Shop Reports | `Permissions.Reports.View.Shop` | ✅ | ❌ | ✅ | ✅ | ❌ | ❌ |
| View Sales Reports | `Permissions.Reports.View.Sales` | ✅ | ❌ | ✅ | ✅ | ✅ | ❌ |
| Export Reports | `Permissions.Reports.Export` | ✅ | ✅ | ✅ | ✅ | ❌ | ❌ |

### Communication Permissions
| Permission | Code | SystemAdmin | Admin | ShopOwner | ShopManager | Seller | Customer |
|-----------|------|:-----------:|:-----:|:---------:|:-----------:|:------:|:--------:|
| Moderate Messages | `Permissions.Messages.Moderate` | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| Manage Messages | `Permissions.Messages.Manage` | ✅ | ❌ | ✅ | ✅ | ✅ | ❌ |
| Send Messages | `Permissions.Messages.Send` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| View Messages | `Permissions.Messages.View` | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |

### System Permissions
| Permission | Code | SystemAdmin | Admin | ShopOwner | ShopManager | Seller | Customer |
|-----------|------|:-----------:|:-----:|:---------:|:-----------:|:------:|:--------:|
| Manage System Settings | `Permissions.System.Settings` | ✅ | ❌ | ❌ | ❌ | ❌ | ❌ |
| View Audit Logs | `Permissions.System.AuditLogs` | ✅ | ✅ | ❌ | ❌ | ❌ | ❌ |
| Manage Database | `Permissions.System.Database` | ✅ | ❌ | ❌ | ❌ | ❌ | ❌ |
| Emergency Controls | `Permissions.System.Emergency` | ✅ | ❌ | ❌ | ❌ | ❌ | ❌ |

---

## 🗂️ CẤU TRÚC DATABASE

### Table: user_role
```sql
CREATE TABLE user_role (
    id BIGINT PRIMARY KEY AUTO_INCREMENT,
    role_name VARCHAR(100) NOT NULL UNIQUE,
    role_description VARCHAR(255),
    user_created BIGINT NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_role_name (role_name)
);
```

### Table: user_user_role (Many-to-Many)
```sql
CREATE TABLE user_user_role (
    id BIGINT PRIMARY KEY AUTO_INCREMENT,
    user_id BIGINT NOT NULL,
    role_id BIGINT NOT NULL,
    shop_id BIGINT NULL, -- NULL for platform roles, specific shop_id for shop roles
    granted_by BIGINT NULL,
    granted_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
expires_at TIMESTAMP NULL,
    is_active BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (user_id) REFERENCES user_base(id) ON DELETE CASCADE,
    FOREIGN KEY (role_id) REFERENCES user_role(id) ON DELETE CASCADE,
    FOREIGN KEY (shop_id) REFERENCES shop(id) ON DELETE CASCADE,
    UNIQUE KEY unique_user_role_shop (user_id, role_id, shop_id),
    INDEX idx_user_id (user_id),
    INDEX idx_role_id (role_id),
    INDEX idx_shop_id (shop_id)
);
```

### Table: role_permission (Optional - for dynamic permissions)
```sql
CREATE TABLE role_permission (
 id BIGINT PRIMARY KEY AUTO_INCREMENT,
    role_id BIGINT NOT NULL,
  permission_code VARCHAR(100) NOT NULL,
    permission_name VARCHAR(255),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (role_id) REFERENCES user_role(id) ON DELETE CASCADE,
    UNIQUE KEY unique_role_permission (role_id, permission_code),
  INDEX idx_role_id (role_id),
    INDEX idx_permission_code (permission_code)
);
```

### SQL Script: Insert Default Roles
```sql
-- Insert default roles
INSERT INTO user_role (role_name, role_description, user_created, created_at, updated_at)
VALUES
 ('SystemAdmin', 'Super Administrator with full system access', 1, NOW(), NOW()),
    ('Admin', 'Platform Administrator who manages the marketplace', 1, NOW(), NOW()),
    ('ShopOwner', 'Shop Owner who can manage their shops and staff', 1, NOW(), NOW()),
    ('ShopManager', 'Shop Manager who manages shop operations', 1, NOW(), NOW()),
    ('Seller', 'Sales staff who process orders and support customers', 1, NOW(), NOW()),
    ('Customer', 'Regular customer who can browse and purchase products', 1, NOW(), NOW()),
    ('Guest', 'Anonymous visitor with limited access', 1, NOW(), NOW());
```

### SQL Script: Sample Permissions (Optional)
```sql
-- Get role IDs
SET @system_admin_id = (SELECT id FROM user_role WHERE role_name = 'SystemAdmin');
SET @admin_id = (SELECT id FROM user_role WHERE role_name = 'Admin');
SET @shop_owner_id = (SELECT id FROM user_role WHERE role_name = 'ShopOwner');
SET @shop_manager_id = (SELECT id FROM user_role WHERE role_name = 'ShopManager');
SET @seller_id = (SELECT id FROM user_role WHERE role_name = 'Seller');
SET @customer_id = (SELECT id FROM user_role WHERE role_name = 'Customer');

-- Insert permissions for SystemAdmin (all permissions)
INSERT INTO role_permission (role_id, permission_code, permission_name) VALUES
(@system_admin_id, 'Permissions.Users.View.All', 'View All Users'),
(@system_admin_id, 'Permissions.Users.Create', 'Create User'),
(@system_admin_id, 'Permissions.Shops.View.All', 'View All Shops'),
(@system_admin_id, 'Permissions.System.Settings', 'Manage System Settings');
-- ... add more permissions

-- Insert permissions for Admin
INSERT INTO role_permission (role_id, permission_code, permission_name) VALUES
(@admin_id, 'Permissions.Users.View.All', 'View All Users'),
(@admin_id, 'Permissions.Shops.Approve', 'Approve Shop'),
(@admin_id, 'Permissions.Categories.Manage', 'Manage Categories');
-- ... add more permissions
```

---

## 💻 TRIỂN KHAI CODE

### 1. AppRoles.cs - Định nghĩa Roles
```csharp
// File: src/ShopDev.Application/Shared/AppRoles.cs
namespace ShopDev.Application.Shared
{
    public static class AppRoles
    {
        public const string SystemAdmin = "SystemAdmin";
public const string Admin = "Admin";
        public const string ShopOwner = "ShopOwner";
   public const string ShopManager = "ShopManager";
        public const string Seller = "Seller";
        public const string Customer = "Customer";
        public const string Guest = "Guest";

        public static readonly List<string> AllRoles = new()
        {
            SystemAdmin, Admin, ShopOwner, ShopManager, Seller, Customer, Guest
  };

        public static readonly List<string> PlatformRoles = new()
        {
         SystemAdmin, Admin
      };

   public static readonly List<string> ShopRoles = new()
     {
            ShopOwner, ShopManager, Seller
        };

public static bool IsPlatformRole(string role) => PlatformRoles.Contains(role);
        public static bool IsShopRole(string role) => ShopRoles.Contains(role);
 }
}
```

### 2. AppPermissions.cs - Định nghĩa Permissions
```csharp
// File: src/ShopDev.Application/Shared/AppPermissions.cs
namespace ShopDev.Application.Shared
{
    public static class AppPermissions
    {
        // User Management
        public const string ViewAllUsers = "Permissions.Users.View.All";
        public const string ViewUser = "Permissions.Users.View";
    public const string CreateUser = "Permissions.Users.Create";
        public const string UpdateUser = "Permissions.Users.Update";
    public const string DeleteUser = "Permissions.Users.Delete";
 public const string ManageUserRoles = "Permissions.Users.ManageRoles";

      // Shop Management
        public const string ViewAllShops = "Permissions.Shops.View.All";
  public const string ViewOwnShop = "Permissions.Shops.View.Own";
  public const string CreateShop = "Permissions.Shops.Create";
        public const string UpdateShop = "Permissions.Shops.Update";
  public const string DeleteShop = "Permissions.Shops.Delete";
        public const string ApproveShop = "Permissions.Shops.Approve";
        public const string SuspendShop = "Permissions.Shops.Suspend";

        // Product Management
        public const string ViewAllProducts = "Permissions.Products.View.All";
        public const string ViewOwnProducts = "Permissions.Products.View.Own";
        public const string ViewPublicProducts = "Permissions.Products.View.Public";
  public const string CreateProduct = "Permissions.Products.Create";
        public const string UpdateProduct = "Permissions.Products.Update";
        public const string DeleteProduct = "Permissions.Products.Delete";
        public const string ManageInventory = "Permissions.Products.ManageInventory";

    // Order Management
        public const string ViewAllOrders = "Permissions.Orders.View.All";
        public const string ViewShopOrders = "Permissions.Orders.View.Shop";
        public const string ViewOwnOrders = "Permissions.Orders.View.Own";
        public const string CreateOrder = "Permissions.Orders.Create";
        public const string ProcessOrder = "Permissions.Orders.Process";
        public const string CancelOrder = "Permissions.Orders.Cancel";
        public const string RefundOrder = "Permissions.Orders.Refund";

        // Discount Management
        public const string CreatePlatformDiscount = "Permissions.Discounts.Create.Platform";
        public const string CreateShopDiscount = "Permissions.Discounts.Create.Shop";
        public const string UpdateDiscount = "Permissions.Discounts.Update";
        public const string DeleteDiscount = "Permissions.Discounts.Delete";
        public const string ViewDiscounts = "Permissions.Discounts.View";

        // Category & Location
      public const string ManageCategories = "Permissions.Categories.Manage";
        public const string ViewCategories = "Permissions.Categories.View";
        public const string ManageLocations = "Permissions.Locations.Manage";
        public const string ViewLocations = "Permissions.Locations.View";

        // Reports & Analytics
        public const string ViewPlatformReports = "Permissions.Reports.View.Platform";
        public const string ViewShopReports = "Permissions.Reports.View.Shop";
        public const string ViewSalesReports = "Permissions.Reports.View.Sales";
        public const string ExportReports = "Permissions.Reports.Export";

     // Communication
        public const string ModerateMessages = "Permissions.Messages.Moderate";
        public const string ManageMessages = "Permissions.Messages.Manage";
        public const string SendMessages = "Permissions.Messages.Send";
        public const string ViewMessages = "Permissions.Messages.View";

        // System
        public const string ManageSystemSettings = "Permissions.System.Settings";
        public const string ViewAuditLogs = "Permissions.System.AuditLogs";
        public const string ManageDatabase = "Permissions.System.Database";
        public const string EmergencyControls = "Permissions.System.Emergency";
    }
}
```

### 3. AppRolePermissions.cs - Role-Permission Mapping
```csharp
// File: src/ShopDev.Application/Shared/AppRolePermissions.cs
namespace ShopDev.Application.Shared
{
    public static class AppRolePermissions
    {
      public static readonly Dictionary<string, List<string>> RolePermissionMap = new()
 {
            {
     AppRoles.SystemAdmin, new List<string>
           {
      // Full access - all permissions
        AppPermissions.ViewAllUsers,
     AppPermissions.CreateUser,
      AppPermissions.UpdateUser,
  AppPermissions.DeleteUser,
    AppPermissions.ManageUserRoles,
       AppPermissions.ViewAllShops,
    AppPermissions.ApproveShop,
    AppPermissions.SuspendShop,
    AppPermissions.ViewAllProducts,
        AppPermissions.ViewAllOrders,
          AppPermissions.ManageSystemSettings,
    AppPermissions.ViewAuditLogs,
        AppPermissions.ManageDatabase,
    AppPermissions.EmergencyControls,
           // Add all other permissions...
       }
         },
            {
             AppRoles.Admin, new List<string>
             {
    AppPermissions.ViewAllUsers,
         AppPermissions.CreateUser,
           AppPermissions.UpdateUser,
              AppPermissions.ManageUserRoles,
AppPermissions.ViewAllShops,
         AppPermissions.ApproveShop,
            AppPermissions.SuspendShop,
AppPermissions.ViewAllProducts,
        AppPermissions.ViewAllOrders,
              AppPermissions.ManageCategories,
           AppPermissions.ManageLocations,
       AppPermissions.CreatePlatformDiscount,
               AppPermissions.ViewPlatformReports,
                AppPermissions.ModerateMessages,
       }
      },
    {
            AppRoles.ShopOwner, new List<string>
    {
     AppPermissions.ViewOwnShop,
    AppPermissions.CreateShop,
   AppPermissions.UpdateShop,
           AppPermissions.DeleteShop,
     AppPermissions.ViewOwnProducts,
  AppPermissions.CreateProduct,
    AppPermissions.UpdateProduct,
  AppPermissions.DeleteProduct,
           AppPermissions.ManageInventory,
           AppPermissions.ViewShopOrders,
           AppPermissions.ProcessOrder,
        AppPermissions.RefundOrder,
        AppPermissions.CreateShopDiscount,
         AppPermissions.UpdateDiscount,
    AppPermissions.DeleteDiscount,
     AppPermissions.ViewShopReports,
      AppPermissions.ManageMessages,
      }
            },
            {
    AppRoles.ShopManager, new List<string>
          {
               AppPermissions.ViewOwnShop,
      AppPermissions.ViewOwnProducts,
          AppPermissions.CreateProduct,
    AppPermissions.UpdateProduct,
         AppPermissions.ManageInventory,
    AppPermissions.ViewShopOrders,
        AppPermissions.ProcessOrder,
   AppPermissions.CreateShopDiscount,
   AppPermissions.ViewShopReports,
        AppPermissions.ManageMessages,
 }
        },
       {
  AppRoles.Seller, new List<string>
            {
          AppPermissions.ViewOwnProducts,
        AppPermissions.ViewShopOrders,
         AppPermissions.ProcessOrder,
        AppPermissions.ViewSalesReports,
     AppPermissions.SendMessages,
  }
         },
            {
          AppRoles.Customer, new List<string>
         {
                 AppPermissions.ViewPublicProducts,
     AppPermissions.CreateOrder,
    AppPermissions.ViewOwnOrders,
       AppPermissions.CancelOrder,
     AppPermissions.SendMessages,
         AppPermissions.ViewCategories,
 AppPermissions.ViewLocations,
           }
},
       {
 AppRoles.Guest, new List<string>
       {
     AppPermissions.ViewPublicProducts,
     AppPermissions.ViewCategories,
    }
       }
      };

        public static List<string> GetPermissionsForRole(string role)
   {
   return RolePermissionMap.TryGetValue(role, out var permissions)
  ? permissions
  : new List<string>();
        }

        public static bool HasPermission(string role, string permission)
        {
            return RolePermissionMap.TryGetValue(role, out var permissions)
                && permissions.Contains(permission);
        }

        public static bool HasAnyPermission(IEnumerable<string> roles, string permission)
  {
  return roles.Any(role => HasPermission(role, permission));
        }

        public static List<string> GetAllPermissionsForUser(IEnumerable<string> roles)
        {
            return roles.SelectMany(role => GetPermissionsForRole(role))
         .Distinct()
              .ToList();
 }
    }
}
```

### 4. ClaimsPrincipalExtensions.cs - Extension Methods
```csharp
// File: src/ShopDev.Api/Extensions/ClaimsPrincipalExtensions.cs
using System.Security.Claims;
using ShopDev.Application.Shared;

namespace ShopDev.Api.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static long? GetUserId(this ClaimsPrincipal user)
     {
     var userIdClaim = user.FindFirst("userId")
     ?? user.FindFirst("sub")
      ?? user.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim != null && long.TryParse(userIdClaim.Value, out var userId))
{
             return userId;
      }
            return null;
        }

  public static string? GetUsername(this ClaimsPrincipal user)
        {
          return user.FindFirst("username")?.Value
 ?? user.FindFirst(ClaimTypes.Name)?.Value;
        }

        public static string? GetEmail(this ClaimsPrincipal user)
        {
  return user.FindFirst("email")?.Value
      ?? user.FindFirst(ClaimTypes.Email)?.Value;
        }

        public static List<string> GetRoles(this ClaimsPrincipal user)
        {
     return user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        }

        public static bool HasRole(this ClaimsPrincipal user, string role)
        {
        return user.IsInRole(role);
        }

        public static bool HasAnyRole(this ClaimsPrincipal user, params string[] roles)
        {
    return roles.Any(role => user.IsInRole(role));
   }

    public static string? GetClaim(this ClaimsPrincipal user, string claimType)
        {
      return user.FindFirst(claimType)?.Value;
    }

        public static bool HasPermission(this ClaimsPrincipal user, string permission)
        {
     var roles = user.GetRoles();
   return AppRolePermissions.HasAnyPermission(roles, permission);
        }

        public static List<string> GetPermissions(this ClaimsPrincipal user)
        {
            var roles = user.GetRoles();
            return AppRolePermissions.GetAllPermissionsForUser(roles);
}

   public static long? GetShopId(this ClaimsPrincipal user)
        {
         var shopIdClaim = user.FindFirst("shopId");
            if (shopIdClaim != null && long.TryParse(shopIdClaim.Value, out var shopId))
        {
         return shopId;
 }
          return null;
        }

public static bool IsSystemAdmin(this ClaimsPrincipal user)
  {
            return user.IsInRole(AppRoles.SystemAdmin);
        }

        public static bool IsAdmin(this ClaimsPrincipal user)
        {
      return user.HasAnyRole(AppRoles.SystemAdmin, AppRoles.Admin);
        }

        public static bool IsShopOwner(this ClaimsPrincipal user)
        {
            return user.IsInRole(AppRoles.ShopOwner);
     }

        public static bool IsShopStaff(this ClaimsPrincipal user)
   {
   return user.HasAnyRole(AppRoles.ShopOwner, AppRoles.ShopManager, AppRoles.Seller);
        }
    }
}
```

### 5. BaseApiController.cs - Base Controller với User Context
```csharp
// File: src/ShopDev.Api/Controllers/BaseApiController.cs
using Microsoft.AspNetCore.Mvc;
using ShopDev.Api.Extensions;

namespace ShopDev.Api.Controllers
{
    [ApiController]
  public abstract class BaseApiController : ControllerBase
    {
  protected long? CurrentUserId => User.GetUserId();
        protected string? CurrentUsername => User.GetUsername();
        protected string? CurrentEmail => User.GetEmail();
        protected List<string> CurrentUserRoles => User.GetRoles();
     protected long? CurrentShopId => User.GetShopId();

        protected bool IsAuthenticated => User.Identity?.IsAuthenticated ?? false;
        protected bool IsSystemAdmin => User.IsSystemAdmin();
        protected bool IsAdmin => User.IsAdmin();
        protected bool IsShopOwner => User.IsShopOwner();
        protected bool IsShopStaff => User.IsShopStaff();

        protected IActionResult UnauthorizedUser(string message = "User not authenticated")
        {
     return Unauthorized(new { message });
        }

        protected IActionResult ForbiddenAccess(string message = "Access forbidden")
    {
       return StatusCode(403, new { message });
        }

        protected bool HasPermission(string permission)
        {
return User.HasPermission(permission);
        }

    protected List<string> GetCurrentPermissions()
        {
     return User.GetPermissions();
        }
    }
}
```

### 6. Authorization Configuration in Program.cs
```csharp
// File: src/ShopDev.Api/Program.cs
using ShopDev.Application.Shared;

// Add Authorization Policies
builder.Services.AddAuthorization(options =>
{
    // Role-based policies
    options.AddPolicy("RequireSystemAdmin", policy =>
   policy.RequireRole(AppRoles.SystemAdmin));

    options.AddPolicy("RequireAdmin", policy =>
        policy.RequireRole(AppRoles.SystemAdmin, AppRoles.Admin));

    options.AddPolicy("RequireShopOwner", policy =>
        policy.RequireRole(AppRoles.SystemAdmin, AppRoles.Admin, AppRoles.ShopOwner));

    options.AddPolicy("RequireShopStaff", policy =>
        policy.RequireRole(AppRoles.SystemAdmin, AppRoles.Admin,
           AppRoles.ShopOwner, AppRoles.ShopManager, AppRoles.Seller));

    options.AddPolicy("RequireCustomer", policy =>
        policy.RequireRole(AppRoles.Customer));

 // Permission-based policies
  options.AddPolicy("CanManageProducts", policy =>
        policy.RequireAssertion(context =>
   context.User.HasPermission(AppPermissions.CreateProduct) ||
            context.User.HasPermission(AppPermissions.UpdateProduct)));

    options.AddPolicy("CanViewAllOrders", policy =>
   policy.RequireAssertion(context =>
            context.User.HasPermission(AppPermissions.ViewAllOrders)));

    options.AddPolicy("CanApproveShop", policy =>
        policy.RequireAssertion(context =>
  context.User.HasPermission(AppPermissions.ApproveShop)));
});
```

### 7. Example Controller Usage
```csharp
// File: src/ShopDev.Api/Controllers/Admin/ShopAdminController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopDev.Application.Interfaces;
using ShopDev.Application.Shared;

namespace ShopDev.Api.Controllers.Admin
{
  [Route("api/admin/shops")]
    [Authorize(Policy = "RequireAdmin")]
    public class ShopAdminController : BaseApiController
    {
     private readonly IShopService _shopService;

        public ShopAdminController(IShopService shopService)
        {
        _shopService = shopService;
        }

   [HttpGet]
public async Task<IActionResult> GetAllShops()
    {
  if (!HasPermission(AppPermissions.ViewAllShops))
  {
       return ForbiddenAccess("You don't have permission to view all shops");
        }

         var shops = await _shopService.GetAllShopsAsync();
     return Ok(shops);
        }

        [HttpPost("{id}/approve")]
    [Authorize(Policy = "CanApproveShop")]
        public async Task<IActionResult> ApproveShop(long id)
     {
            var result = await _shopService.ApproveShopAsync(id, CurrentUserId.Value);
            return Ok(result);
        }

        [HttpPost("{id}/suspend")]
  public async Task<IActionResult> SuspendShop(long id, [FromBody] string reason)
 {
 if (!HasPermission(AppPermissions.SuspendShop))
 {
            return ForbiddenAccess();
            }

        var result = await _shopService.SuspendShopAsync(id, reason, CurrentUserId.Value);
            return Ok(result);
  }
    }
}
```

```csharp
// File: src/ShopDev.Api/Controllers/Shop/ProductController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopDev.Application.Interfaces;
using ShopDev.Application.Shared;

namespace ShopDev.Api.Controllers.Shop
{
 [Route("api/shop/products")]
    [Authorize(Policy = "RequireShopStaff")]
    public class ProductController : BaseApiController
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

  [HttpPost]
  public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
         if (!HasPermission(AppPermissions.CreateProduct))
            {
      return ForbiddenAccess("You don't have permission to create products");
  }

            // Check if user belongs to the shop
     if (CurrentShopId == null || CurrentShopId != dto.ShopId)
  {
                return ForbiddenAccess("You can only create products for your own shop");
     }

 var result = await _productService.CreateProductAsync(dto, CurrentUserId.Value);
   return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(long id, [FromBody] UpdateProductDto dto)
     {
            if (!HasPermission(AppPermissions.UpdateProduct))
   {
      return ForbiddenAccess();
  }

            // Verify ownership
            var product = await _productService.GetProductByIdAsync(id);
            if (product.ShopId != CurrentShopId && !IsAdmin)
         {
    return ForbiddenAccess("You can only update products in your own shop");
            }

            var result = await _productService.UpdateProductAsync(id, dto, CurrentUserId.Value);
            return Ok(result);
        }
    }
}
```

---

## 🎯 USE CASES

### Use Case 1: Platform Admin Approves New Shop
**Actors**: Admin  
**Preconditions**: 
- Admin is logged in
- Shop application exists and is pending

**Flow**:
1. Admin logs in with credentials
2. System authenticates and generates JWT with `Admin` role
3. Admin navigates to pending shops page
4. System checks `ViewAllShops` permission ✅
5. Admin clicks "Approve" on a shop
6. System checks `ApproveShop` permission ✅
7. Shop status changes to "Approved"
8. Shop owner receives notification

**Code Example**:
```csharp
[HttpPost("shops/{id}/approve")]
[Authorize(Policy = "RequireAdmin")]
public async Task<IActionResult> ApproveShop(long id)
{
    if (!User.HasPermission(AppPermissions.ApproveShop))
      return Forbid();
    
    await _shopService.ApproveShopAsync(id, User.GetUserId().Value);
    return Ok();
}
```

---

### Use Case 2: Shop Owner Adds Product Manager
**Actors**: ShopOwner  
**Preconditions**:
- ShopOwner is logged in
- Shop exists and is approved

**Flow**:
1. ShopOwner logs in
2. JWT contains `ShopOwner` role + `shopId` claim
3. ShopOwner navigates to "Staff Management"
4. System checks `ViewOwnShop` permission ✅
5. ShopOwner invites new manager via email
6. System checks `CreateUser` permission (within shop scope) ✅
7. System creates user with `ShopManager` role
8. Links user to shop via `user_user_role` table with `shop_id`
9. New manager receives invitation email

**Code Example**:
```csharp
[HttpPost("staff/invite")]
[Authorize(Roles = "ShopOwner")]
public async Task<IActionResult> InviteStaff([FromBody] InviteStaffDto dto)
{
    if (!User.HasPermission(AppPermissions.CreateUser))
        return Forbid();
    
    var shopId = User.GetShopId();
    if (shopId == null || dto.ShopId != shopId)
        return Forbid("You can only add staff to your own shop");
    
    await _userService.CreateShopStaffAsync(dto, shopId.Value);
    return Ok();
}
```

---

### Use Case 3: Seller Processes Customer Order
**Actors**: Seller  
**Preconditions**:
- Seller is logged in
- Seller is assigned to a shop
- Order exists for that shop

**Flow**:
1. Seller logs in
2. JWT contains `Seller` role + `shopId` claim
3. Seller views orders page
4. System checks `ViewShopOrders` permission ✅
5. System filters orders by `shopId` from JWT
6. Seller clicks "Mark as Shipped" on order
7. System checks `ProcessOrder` permission ✅
8. System verifies order belongs to seller's shop ✅
9. Order status updated
10. Customer receives notification

**Code Example**:
```csharp
[HttpPut("orders/{id}/ship")]
[Authorize(Roles = "Seller,ShopManager,ShopOwner")]
public async Task<IActionResult> ShipOrder(long id)
{
    if (!User.HasPermission(AppPermissions.ProcessOrder))
   return Forbid();
    
  var order = await _orderService.GetOrderAsync(id);
    var shopId = User.GetShopId();
    
    if (order.ShopId != shopId && !User.IsAdmin())
        return Forbid("You can only process orders for your shop");
    
    await _orderService.UpdateOrderStatusAsync(id, "Shipped");
    return Ok();
}
```

---

### Use Case 4: Customer Places Order
**Actors**: Customer  
**Preconditions**:
- Customer is logged in
- Products are in cart

**Flow**:
1. Customer logs in
2. JWT contains `Customer` role
3. Customer reviews cart
4. Customer clicks "Place Order"
5. System checks `CreateOrder` permission ✅
6. System validates cart items
7. System creates order with `userId` from JWT
8. Customer redirected to payment
9. Shop receives order notification

**Code Example**:
```csharp
[HttpPost("orders")]
[Authorize(Roles = "Customer")]
public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
{
    if (!User.HasPermission(AppPermissions.CreateOrder))
        return Forbid();
    
    var userId = User.GetUserId();
    var order = await _orderService.CreateOrderAsync(dto, userId.Value);
    return Ok(order);
}
```

---

### Use Case 5: System Admin Views Platform Analytics
**Actors**: SystemAdmin  
**Preconditions**:
- SystemAdmin is logged in

**Flow**:
1. SystemAdmin logs in
2. JWT contains `SystemAdmin` role
3. SystemAdmin navigates to analytics dashboard
4. System checks `ViewPlatformReports` permission ✅
5. System loads data from all shops
6. Dashboard displays:
   - Total revenue across all shops
   - Active users
- Top performing shops
   - System health metrics

**Code Example**:
```csharp
[HttpGet("analytics/platform")]
[Authorize(Roles = "SystemAdmin")]
public async Task<IActionResult> GetPlatformAnalytics()
{
    if (!User.HasPermission(AppPermissions.ViewPlatformReports))
        return Forbid();
 
    var analytics = await _analyticsService.GetPlatformAnalyticsAsync();
    return Ok(analytics);
}
```

---

## 🔒 SECURITY BEST PRACTICES

### 1. JWT Token Structure
```json
{
  "userId": "123",
  "username": "john.doe",
  "email": "john@example.com",
  "roles": ["ShopOwner"],
  "shopId": "456",
  "permissions": [
  "Permissions.Products.Create",
    "Permissions.Orders.Process"
  ],
  "exp": 1640995200,
  "iss": "ShopDev",
  "aud": "ShopDevUsers"
}
```

### 2. Always Verify Ownership
```csharp
// BAD: Don't trust client input directly
public async Task<IActionResult> UpdateProduct(long id, UpdateProductDto dto)
{
    await _productService.UpdateAsync(id, dto);
    return Ok();
}

// GOOD: Verify ownership
public async Task<IActionResult> UpdateProduct(long id, UpdateProductDto dto)
{
    var product = await _productService.GetAsync(id);
    var shopId = User.GetShopId();
    
    if (product.ShopId != shopId && !User.IsAdmin())
        return Forbid();
    
    await _productService.UpdateAsync(id, dto);
    return Ok();
}
```

### 3. Use Policy-Based Authorization
```csharp
// Instead of checking roles manually
if (User.IsInRole("Admin") || User.IsInRole("ShopOwner"))
{
    // Do something
}

// Use policy
[Authorize(Policy = "RequireShopOwner")]
public async Task<IActionResult> ManageShop() { }
```

### 4. Implement Row-Level Security
```csharp
// Filter data based on user's shop
public async Task<List<Product>> GetShopProducts()
{
    var shopId = User.GetShopId();
    
    if (User.IsAdmin())
        return await _context.Products.ToListAsync();
    
    return await _context.Products
        .Where(p => p.ShopId == shopId)
        .ToListAsync();
}
```

### 5. Log Security Events
```csharp
_logger.LogWarning(
    "User {UserId} with role {Role} attempted to access unauthorized resource {Resource}",
    User.GetUserId(),
    User.GetRoles(),
    HttpContext.Request.Path
);
```

---

## 📊 ROLE HIERARCHY DIAGRAM

```
┌─────────────────────────────────────────────────────────────┐
│       SystemAdmin          │
│  (Full system access, emergency controls, all permissions)  │
└─────────────────────────────────────────────────────────────┘
   │
         ▼
┌─────────────────────────────────────────────────────────────┐
│      Admin          │
│     (Platform management, shop approval, user management)   │
└─────────────────────────────────────────────────────────────┘
     │
 ┌───────────────┴───────────────┐
    ▼              ▼
┌────────────────────────┐       ┌────────────────────────┐
│   ShopOwner    │       │      Customer│
│  (Shop management)     │     │   (Browse & Buy)    │
└────────────────────────┘       └────────────────────────┘
            │
    ┌───────┴───────┐
    ▼         ▼
┌─────────┐   ┌─────────┐
│ Manager │   │ Seller  │
└─────────┘   └─────────┘
```

---

## 🚀 GETTING STARTED

### Step 1: Create Default Roles
```bash
dotnet ef migrations add AddRolesAndPermissions --project src/ShopDev.Persistence --startup-project src/ShopDev.Api
dotnet ef database update --project src/ShopDev.Persistence --startup-project src/ShopDev.Api
```

### Step 2: Seed Default Roles
Run the SQL script in "Cấu Trúc Database" section

### Step 3: Create First SystemAdmin
```csharp
var adminUser = new UserBase
{
    UserAccount = "admin@shopdev.com",
    UserPassword = BCrypt.Net.BCrypt.HashPassword("SecurePassword123!"),
    CreatedAt = DateTime.UtcNow
};

await _context.UserBases.AddAsync(adminUser);
await _context.SaveChangesAsync();

// Assign SystemAdmin role
var systemAdminRole = await _context.UserRoles
    .FirstAsync(r => r.RoleName == AppRoles.SystemAdmin);

await _context.UserUserRoles.AddAsync(new UserUserRole
{
    UserId = adminUser.Id,
    RoleId = systemAdminRole.Id,
    GrantedAt = DateTime.UtcNow
});

await _context.SaveChangesAsync();
```

### Step 4: Configure JWT with Roles
```csharp
// When generating JWT token
var claims = new List<Claim>
{
    new Claim("userId", user.Id.ToString()),
    new Claim("username", user.UserAccount),
    new Claim(ClaimTypes.Email, user.UserAccount),
};

// Add roles
var userRoles = await GetUserRolesAsync(user.Id);
foreach (var role in userRoles)
{
    claims.Add(new Claim(ClaimTypes.Role, role.RoleName));
}

// Add shop context for shop roles
if (userRoles.Any(r => AppRoles.IsShopRole(r.RoleName)))
{
  var shopId = await GetUserShopIdAsync(user.Id);
    if (shopId.HasValue)
        claims.Add(new Claim("shopId", shopId.Value.ToString()));
}
```

---

## 📝 NOTES

### Multi-Shop Support
- Một user có thể có roles khác nhau ở các shops khác nhau
- Sử dụng `shop_id` trong `user_user_role` table để phân biệt
- JWT token chỉ chứa shop context của shop hiện tại user đang làm việc

### Role Assignment Rules
1. **SystemAdmin** chỉ được tạo bởi SystemAdmin khác
2. **Admin** được tạo bởi SystemAdmin
3. **ShopOwner** tự đăng ký hoặc được Admin tạo
4. **ShopManager** được tạo bởi ShopOwner
5. **Seller** được tạo bởi ShopOwner hoặc ShopManager
6. **Customer** tự đăng ký

### Permission Inheritance
- SystemAdmin có tất cả permissions
- Admin có nhiều permissions nhưng không có system-level permissions
- Shop roles chỉ có permissions trong phạm vi shop của mình

---

## 📞 CONTACT & SUPPORT

Nếu có thắc mắc về hệ thống roles và permissions, vui lòng liên hệ:
- Technical Lead: [technical-lead@shopdev.com]
- Security Team: [security@shopdev.com]

---

**Last Updated**: 2024
**Version**: 1.0
**Author**: ShopDev Development Team
