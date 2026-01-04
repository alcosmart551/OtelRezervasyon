using Microsoft.EntityFrameworkCore;
using OtelRezervasyonProject.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabaný Baðlantýsý
builder.Services.AddDbContext<OtelRezervasyonDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. MVC ve Session Desteði
builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // 30 dakika sonra oturum düþer
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 3. HttpContext Accessor (View'larda session kullanmak için)
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// 4. Hata Yönetimi ve HTTPS
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// --- KRÝTÝK SIRALAMA: Önce Session sonra Auth ---
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// 5. Yönlendirme Kurallarý (Routing)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();