using Microsoft.EntityFrameworkCore;
using TransportRegistrator.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Настраиваем кодировку для поддержки русских символов
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseSqlite("Data Source=transport.db"));
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = "TransportSession";
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationContext>();
        context.Database.EnsureCreated();
        InitializeData(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Произошла ошибка при инициализации базы данных");
    }
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

void InitializeData(ApplicationContext context)
{
    if (!context.Users.Any())
    {
        var admin = new User
        {
            Username = "admin",
            Password = "admin123",
            IsAdmin = true
        };
        context.Users.Add(admin);

        var testUser = new User
        {
            Username = "user1",
            Password = "user123",
            IsAdmin = false
        };
        context.Users.Add(testUser);

        // Добавляем тестового пользователя с русским именем
        var russianUser = new User
        {
            Username = "иван",
            Password = "иван123",
            IsAdmin = false
        };
        context.Users.Add(russianUser);

        context.SaveChanges();

        context.Transports.Add(new Transport
        {
            Brand = "Toyota Camry",
            FuelTankCapacity = 60,
            FuelConsumption = 8.5,
            Speed = 180,
            FuelType = "Бензин",
            Weight = 1500,
            UserId = testUser.Id
        });

        context.Transports.Add(new Transport
        {
            Brand = "BMW X5",
            FuelTankCapacity = 85,
            FuelConsumption = 12.0,
            Speed = 220,
            FuelType = "Бензин",
            Weight = 2100,
            UserId = admin.Id
        });

        context.Transports.Add(new Transport
        {
            Brand = "Лада Гранта",
            FuelTankCapacity = 50,
            FuelConsumption = 7.5,
            Speed = 160,
            FuelType = "Бензин",
            Weight = 1150,
            UserId = russianUser.Id
        });

        context.Lanes.Add(new Lane
        {
            Name = "Легковая полоса",
            MaxWeight = 3500,
            Length = 10
        });

        context.Lanes.Add(new Lane
        {
            Name = "Грузовая полоса",
            MaxWeight = 20000,
            Length = 5
        });

        context.SaveChanges();
    }
}