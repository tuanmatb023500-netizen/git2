using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QLCuaHangQuanAo.DAL;

// Cho phép DateTime.Now hoạt động mượt với PostgreSQL timestamp without time zone
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình Connection String: hỗ trợ trực tiếp Neon PostgreSQL URI (postgresql://...) hoặc SQL Server local
static string NormalizePostgresConnection(string raw)
{
    raw = raw.Trim();
    if (!raw.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
        !raw.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
    {
        return raw;
    }

    var uri = new Uri(raw);
    var userInfo = uri.UserInfo.Split(':', 2);
    var csb = new NpgsqlConnectionStringBuilder
    {
        Host = uri.Host,
        Port = uri.Port > 0 ? uri.Port : 5432,
        Database = uri.AbsolutePath.TrimStart('/'),
        Username = Uri.UnescapeDataString(userInfo[0]),
        Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty,
        SslMode = SslMode.Require
    };
    return csb.ConnectionString;
}

var rawConn = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? "Server=localhost;Database=QLCuaHangQuanAo;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

bool usePostgres = rawConn.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
    || rawConn.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase)
    || rawConn.Contains("Host=", StringComparison.OrdinalIgnoreCase);

var connectionString = usePostgres ? NormalizePostgresConnection(rawConn) : rawConn;

builder.Services.AddDbContext<QLCuaHangQuanAoDbContext>(options =>
{
    if (usePostgres)
        options.UseNpgsql(connectionString);
    else
        options.UseSqlServer(connectionString);
});

// 2. Đăng ký các lớp DAL và Helper
builder.Services.AddSingleton(new DatabaseHelper(connectionString));
builder.Services.AddScoped<NguoiDungDAL>();
builder.Services.AddScoped<DanhMucDAL>();
builder.Services.AddScoped<SanPhamDAL>();
builder.Services.AddScoped<KhachHangDAL>();
builder.Services.AddScoped<BanHangDAL>();
builder.Services.AddScoped<ThongKeDAL>();

// 3. Cấu hình Cookie Authentication & Authorization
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

// 4. Cấu hình Session, Memory Cache & Forwarded Headers cho Render Reverse Proxy
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// 5. Tự động tạo 9 bảng & nạp đủ dữ liệu mẫu khi khởi động trên Neon PostgreSQL
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<QLCuaHangQuanAoDbContext>();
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
app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
else
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseStatusCodePagesWithReExecute("/Home/NotFoundPage");

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Health check endpoint cho Render
app.MapGet("/health", () => Results.Ok(new { status = "ok", app = "ShopViet Online" }));

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Shop}/{action=Index}/{id?}");

app.Run();
