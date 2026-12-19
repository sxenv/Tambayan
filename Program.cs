using Microsoft.AspNetCore.Identity;
using Tambayan.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Tambayan.Data;
using Tambayan.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Register MVC, EF Core, Authentication, Authorization, and Domain Services
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

builder.Services.AddAuthorization();
builder.Services.AddScoped<IVenuePulseService, VenuePulseService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// Login protection (counts failed log ins; see Services/LoginAttemptTracker.cs)
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ILoginAttemptTracker, LoginAttemptTracker>();

// Forgot password (see Controllers/PasswordResetController.cs, settings under "Email" in appsettings)
builder.Services.AddPasswordReset(builder.Configuration);

var app = builder.Build();

// 2. Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// 3. Map default controller route to Venues/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Venues}/{action=Index}/{id?}");

// Creates the first admin account from configuration (if it doesn't exist yet)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (app.Environment.IsDevelopment())
        db.Database.Migrate();   // dev only: creates/updates the local database

    var adminEmail = app.Configuration["SeedAdmin:Email"]?.Trim().ToLowerInvariant();   // same format the login form uses
    var adminPassword = app.Configuration["SeedAdmin:Password"];

    if (!string.IsNullOrWhiteSpace(adminEmail) &&
        !string.IsNullOrWhiteSpace(adminPassword) &&
        !db.Users.Any(u => u.Email == adminEmail))
    {
        var admin = new User
        {
            FullName = "Tambayan Admin",
            Email = adminEmail,
            Role = Roles.Admin
        };
        admin.PasswordHash = new PasswordHasher<User>().HashPassword(admin, adminPassword);
        db.Users.Add(admin);
        db.SaveChanges();
    }
}

app.Run();