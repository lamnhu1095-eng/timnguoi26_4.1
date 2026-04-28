using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using DaNangSafeMap.Data;
using DaNangSafeMap.Repositories;
using DaNangSafeMap.Services.Implementations;
using DaNangSafeMap.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ─── 1. KẾT NỐI MYSQL ────────────────────────────────────────────────────────
// Đọc connection string từ appsettings.json và kết nối MySQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    )
);

// ─── 2. JWT AUTHENTICATION ────────────────────────────────────────────────────
// Cấu hình xác thực bằng JWT Bearer token
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
        )
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            if (context.Request.Cookies.ContainsKey("jwtToken"))
            {
                context.Token = context.Request.Cookies["jwtToken"];
            }
            return Task.CompletedTask;
        }
    };
});

// ─── 3. ĐĂNG KÝ SERVICES (Dependency Injection) ──────────────────────────────
// Khi controller cần IAuthService, ASP.NET tự inject AuthService vào
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMissingPersonService, MissingPersonService>();
builder.Services.AddScoped<ClueService>();      // Chức năng 3: Manh mối
builder.Services.AddScoped<MpChatService>();    // Chức năng 4: Chatbox
builder.Services.AddScoped<DaNangSafeMap.Services.Interfaces.IReportService, DaNangSafeMap.Services.Implementations.ReportService>(); // Chức năng 6: Báo cáo

// ─── 4. MVC + API ─────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();

// Cho phép API trả về JSON
builder.Services.AddEndpointsApiExplorer();

// ─── 5. CORS (cho phép frontend gọi API) ─────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ─── SEED DỮ LIỆU GIẢ (chỉ chạy nếu bảng missingpersons trống) ──────────────
// Cho phép tắt bằng cấu hình "Seed:Enabled": false trong appsettings.json
if (builder.Configuration.GetValue<bool>("Seed:Enabled", true))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        await DataSeeder.SeedMissingPersonsAsync(db, logger);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "[DataSeeder] Lỗi khi seed dữ liệu giả cho missingpersons");
    }
}

// ─── MIDDLEWARE PIPELINE ──────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("AllowAll");

// Thứ tự quan trọng: Authentication trước, Authorization sau
app.UseAuthentication();
app.UseAuthorization();

// Route cho API controllers
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
