using _FHS_Library_Management.Models;
using Microsoft.EntityFrameworkCore; 
using System.IO.Packaging;

// Đây là các gói cơ bản để Entity Framework Core hoạt động với SQL Server và công cụ Scaffolding.

//# 1. Gói "trình điều khiển" để EF Core nói chuyện được với SQL Server
//Install - Package Microsoft.EntityFrameworkCore.SqlServer - Version 8.0.0

//# 2. Gói cung cấp các lệnh trong Console (như Add-Migration, Update-Database)
//Install - Package Microsoft.EntityFrameworkCore.Tools - Version 8.0.0

//# 3. Gói thiết kế, cần thiết cho lệnh Scaffold-DbContext
//Install - Package Microsoft.EntityFrameworkCore.Design - Version 8.0.0

// Gói Xuất Excel (Chức năng thêm)

//# Thư viện để tạo và xử lý file Excel
//Install - Package ClosedXML

//# Cài đặt lõi của Identity cho EF Core (nếu bạn dùng Identity)
//Install - Package Microsoft.AspNetCore.Identity.EntityFrameworkCore - Version 8.0.0

//# Cài đặt giao diện người dùng (UI) có sẵn cho Identity (nếu bạn dùng Identity)
//Install - Package Microsoft.AspNetCore.Identity.UI - Version 8.0.0

//2.Lệnh Scaffold - DbContext (thêm database hoặc làm mới database)
//Scaffold-DbContext "CHUỖI_KẾT_NỐI_CỦA_BẠN" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context TÊN_DBCONTEXT -Force


namespace _FHS_Library_Management
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            // Đăng ký DbContext (Thêm dòng này nếu chưa có)
            builder.Services.AddDbContext<FHS_DB_LibraryManagementContext>(options =>
                options.UseSqlServer(connectionString));

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // === THÊM CÁC DÒNG NÀY ĐỂ BẬT SESSION ===
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            builder.Services.AddHttpContextAccessor(); 
            // =====================================

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // === THÊM DÒNG NÀY ĐỂ SỬ DỤNG SESSION ===
            app.UseSession(); 
                              

            app.UseAuthorization(); 

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}