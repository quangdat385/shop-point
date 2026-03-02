# Hướng dẫn khởi tạo project .NET từ đầu (không clone)

1. **Tạo thư mục project mới:**
```sh
mkdir ShopDev
cd ShopDev
```

2. **Khởi tạo solution và các project con:**
```sh
dotnet new sln -n ShopDev
dotnet new classlib -n ShopDev.Domain -o src/ShopDev.Domain
dotnet new classlib -n ShopDev.Persistence -o src/ShopDev.Persistence
dotnet new webapi -n ShopDev.Api -o src/ShopDev.Api
```

3. **Thêm các project vào solution:**
```sh
dotnet sln add src/ShopDev.Domain/ShopDev.Domain.csproj
dotnet sln add src/ShopDev.Persistence/ShopDev.Persistence.csproj
dotnet sln add src/ShopDev.Api/ShopDev.Api.csproj
```

4. **Thêm reference giữa các project:**
```sh
dotnet add src/ShopDev.Persistence/ShopDev.Persistence.csproj reference src/ShopDev.Domain/ShopDev.Domain.csproj
dotnet add src/ShopDev.Api/ShopDev.Api.csproj reference src/ShopDev.Domain/ShopDev.Domain.csproj
dotnet add src/ShopDev.Api/ShopDev.Api.csproj reference src/ShopDev.Persistence/ShopDev.Persistence.csproj
```

5. **Cài đặt các package cần thiết (ví dụ Entity Framework Core):**
```sh
dotnet add src/ShopDev.Persistence/ShopDev.Persistence.csproj package Microsoft.EntityFrameworkCore
dotnet add src/ShopDev.Persistence/ShopDev.Persistence.csproj package Microsoft.EntityFrameworkCore.Design
dotnet add src/ShopDev.Api/ShopDev.Api.csproj package Microsoft.EntityFrameworkCore
```

6. **Tạo file cấu hình (appsettings.json) trong project API:**
- Tạo file `appsettings.json` và cấu hình chuỗi kết nối database, các thông tin cần thiết.

7. **Tạo các entity, DbContext, migration, controller, v.v.**
 (Tùy theo nghiệp vụ của bạn.)

8. **Chạy migration (nếu dùng EF Core):**
```sh
dotnet ef migrations add InitialCreate --project src/ShopDev.Persistence --startup-project src/ShopDev.Api
dotnet ef database update --project src/ShopDev.Persistence --startup-project src/ShopDev.Api
```

9. **Chạy project:**
```sh
dotnet run --project src/ShopDev.Api
```

---

**Tóm tắt:**
- Tạo solution, project, add reference, cài package, tạo entity, cấu hình, migration, chạy project.
- Có thể mở solution bằng Visual Studio hoặc VS Code để phát triển tiếp.

