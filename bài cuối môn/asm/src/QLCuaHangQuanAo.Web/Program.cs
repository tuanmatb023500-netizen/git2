using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using QLCuaHangQuanAo.DAL;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình Connection String và DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=localhost;Database=QLCuaHangQuanAo;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

builder.Services.AddDbContext<QLCuaHangQuanAoDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Đăng ký các lớp DAL và Helper (Mục tiêu G3)
builder.Services.AddSingleton(new DatabaseHelper(connectionString));
builder.Services.AddScoped<NguoiDungDAL>();
builder.Services.AddScoped<DanhMucDAL>();
builder.Services.AddScoped<SanPhamDAL>();
builder.Services.AddScoped<KhachHangDAL>();
builder.Services.AddScoped<BanHangDAL>();
builder.Services.AddScoped<ThongKeDAL>();

// 3. Cấu hình Cookie Authentication & Authorization (Mục tiêu G4)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name = "QLCuaHangQuanAo.AuthCookie";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

// 4. Cấu hình Session & Memory Cache tăng tốc tải trang
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// 5. Tự động kiểm tra kết nối CSDL khi khởi động
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<QLCuaHangQuanAoDbContext>();
        // Đảm bảo CSDL được kết nối, đủ 140+ sản phẩm và 100% ảnh không trùng lặp
        context.Database.EnsureCreated();
        await CatalogExpanderSeeder.EnsureMinimum20PerCategoryAsync(context, app.Environment.WebRootPath);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Lỗi kiểm tra cơ sở dữ liệu khi khởi động ứng dụng.");
    }
}

// 6. Cấu hình HTTP Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseStatusCodePagesWithReExecute("/Home/NotFoundPage");

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Shop}/{action=Index}/{id?}");

app.Run();
