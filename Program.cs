using Bai2_ASPNetCoreMVC.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký dịch vụ MVC
builder.Services.AddControllersWithViews();

// ============================================================
// Đăng ký Repository (Dependency Injection)
// Dùng Singleton để giữ dữ liệu trong suốt vòng đời ứng dụng
// (MockData lưu trong bộ nhớ, cần Singleton để không mất data)
// ============================================================
builder.Services.AddSingleton<IProductRepository, MockProductRepository>();
builder.Services.AddScoped<ICategoryRepository, MockCategoryRepository>();

var app = builder.Build();

// Cấu hình HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Cho phép phục vụ file tĩnh từ wwwroot

app.UseRouting();
app.UseAuthorization();

// Cấu hình routing mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
