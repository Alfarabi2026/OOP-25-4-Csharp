using WitcherWorld.Infrastructure.Email;
using WitcherWorld.Application.Factories;
using WitcherWorld.Application.Interfaces.Factories;
using WitcherWorld.Application.Interfaces.Strategies;
using WitcherWorld.Application.Strategies;
using Microsoft.EntityFrameworkCore;
using WitcherWorld.Application.Interfaces.Repositories;
using WitcherWorld.Application.Interfaces.Services;
using WitcherWorld.Application.Services;
using WitcherWorld.Infrastructure.Data;
using WitcherWorld.Infrastructure.Data.Seed;
using WitcherWorld.Infrastructure.Repositories;
var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddScoped<IEmailSender, EmailSender>();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Dependency Injection
// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICharacterRepository, CharacterRepository>();
builder.Services.AddScoped<IWeaponRepository, WeaponRepository>();
builder.Services.AddScoped<IMonsterRepository, MonsterRepository>();
builder.Services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();


// Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICharacterService, CharacterService>();
builder.Services.AddScoped<IWeaponService, WeaponService>();
builder.Services.AddScoped<IPasswordResetService, PasswordResetService>();
// Strategy Pattern
builder.Services.AddScoped<IWeaponEffectivenessStrategy, SilverWeaponStrategy>();
builder.Services.AddScoped<IWeaponEffectivenessStrategy, SteelWeaponStrategy>();
builder.Services.AddScoped<IWeaponEffectivenessStrategy, DefaultWeaponStrategy>();

// Factory Pattern
builder.Services.AddScoped<
    IWeaponEffectivenessStrategyFactory,
    WeaponEffectivenessStrategyFactory>();

// Weapon Effectiveness Service
builder.Services.AddScoped<WeaponEffectivenessService>();

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<WitcherWorldDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Заполнение базы начальными данными
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<WitcherWorldDbContext>();

    await WitcherWorldSeeder.SeedAsync(context);
}


app.Run();
