using Microsoft.AspNetCore.Authentication.Cookies;
using QuanLyCuaHangQuanAo.DAL;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký dịch vụ MVC Controllers with Views
builder.Services.AddControllersWithViews();

// Đăng ký Dependency Injection cho các lớp DAL
builder.Services.AddTransient<UserDAL>();
builder.Services.AddTransient<CategoryDAL>();
builder.Services.AddTransient<ProductDAL>();

// ==========================================
// BÀI 1 (4 ĐIỂM): CẤU HÌNH XÁC THỰC VÀ PHÂN QUYỀN
// ==========================================

// Xác thực: dựa trên Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Login";
        options.AccessDeniedPath = "/Home/AccessDenied";
        // Xác định thời gian tồn tại của cookie là 24 giờ
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
    });

// Phân quyền: các policy cho vai trò người dùng
builder.Services.AddAuthorization(options =>
{
    // Policy cho phép cả Employee và Manager (dùng khi chấp nhận một trong hai)
    options.AddPolicy("EmployeeOrManager", policy => policy.RequireRole("Employee", "Manager"));

    // Policy chỉ cho phép Quản lý (Manager)
    options.AddPolicy("ManagerOnly", policy => policy.RequireRole("Manager"));
});

var app = builder.Build();

// Cấu hình pipeline xử lý HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // Giá trị HSTS mặc định là 30 ngày
    //app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// QUAN TRỌNG: Xác thực (Authentication) phải được gọi trước Phân quyền (Authorization)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
