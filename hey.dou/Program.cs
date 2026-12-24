using Microsoft.EntityFrameworkCore;
using hey.dou.Models;
using hey.dou.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabanı Bağlantısı
// Bağlantı bilgisi repoda tutulmaz: user-secrets veya ConnectionStrings__DefaultConnection (README, Kurulum).
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("ConnectionStrings:DefaultConnection tanımlı değil. README'deki Kurulum bölümüne bakın.");
}
builder.Services.AddDbContext<HeydouContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Temel Servisler (MVC, Session vb.)
builder.Services.AddControllersWithViews();
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

// 3. Swagger Servisleri
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ 4. AI Danışman Servisi 
builder.Services.AddScoped<IAiDanismanService, AiDanismanService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.MapControllers();

app.Run();
