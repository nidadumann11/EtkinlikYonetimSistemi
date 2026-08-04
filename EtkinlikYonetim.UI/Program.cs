using System;
using Microsoft.EntityFrameworkCore;
using EtkinlikYonetim.DataAccess.Context;
using EtkinlikYonetim.Business.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<EtkinlikDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<KullaniciServisi>();
builder.Services.AddScoped<EtkinlikServisi>();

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