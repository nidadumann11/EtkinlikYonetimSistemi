using System;
using Microsoft.EntityFrameworkCore;
using EtkinlikYonetim.DataAccess.Context;
using EtkinlikYonetim.Business.Services;

var builder = WebApplication.CreateBuilder(args);

// DbContext Kaydı
builder.Services.AddDbContext<EtkinlikDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Servis Kayıtları (Dependency Injection)
builder.Services.AddScoped<KullaniciServisi>();
builder.Services.AddScoped<IEtkinlikServisi, EtkinlikServisi>();
builder.Services.AddScoped<EtkinlikServisi>(); // YonetimController doğrudan sınıf talep ettiği için eklendi

// Session ve HTTP Context
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseSession();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Hesap}/{action=GirisYap}/{id?}");

app.Run();