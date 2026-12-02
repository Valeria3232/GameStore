using Microsoft.EntityFrameworkCore;
using GameStore.Data;
using GameStore.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Автозаполнение базы (заглушки для Алины)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Categories.Any())
    {
        var cat1 = new GameStore.Models.Category { Name = "Экшен" };
        var cat2 = new GameStore.Models.Category { Name = "Стратегии" };
        db.Categories.AddRange(cat1, cat2);
        db.SaveChanges();

        db.Products.AddRange(
            new GameStore.Models.Product { Name = "Игра 1", Description = "Крутая игра", Price = 1500, CategoryId = cat1.Id, ImageUrl = "https://masterpiecer-images.s3.yandex.net/5f8f7ff2f191f09:upscaled" },
            new GameStore.Models.Product { Name = "Игра 2", Description = "Очень крутая игра", Price = 2500, CategoryId = cat1.Id, ImageUrl = "https://masterpiecer-images.s3.yandex.net/5f8f7ff2f191f09:upscaled" },
            new GameStore.Models.Product { Name = "Игра 3", Description = "Стратегия века", Price = 1000, CategoryId = cat2.Id, ImageUrl = "https://masterpiecer-images.s3.yandex.net/5f8f7ff2f191f09:upscaled" }
        );
        db.SaveChanges();
    }
}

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
    pattern: "{controller=Product}/{action=Index}/{id?}");

app.Run();