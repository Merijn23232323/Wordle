using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wordle.Data;
using Wordle.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<WordleContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WordleContext")
        ?? throw new InvalidOperationException("Connection string 'WordleContext' not found.")));

// Voeg Session toe
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // hoe lang de sessie geldig blijft
    options.Cookie.HttpOnly = true;                 // veiliger cookie
    options.Cookie.IsEssential = true;              // noodzakelijk voor werking
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    SeedData.Initialize(services);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Activeer Session vóór Authorization
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Wordcs}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
