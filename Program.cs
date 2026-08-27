using ESOP.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Register MVC Controllers and Razor Views
builder.Services.AddControllersWithViews();

// Register In-Memory StaffService Interface & Implementation (Singleton for state persistence)
builder.Services.AddSingleton<IStaffService, StaffService>();

// Configure Distributed Cache & Session State Management
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Configure Cookie-Based Administrator Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Access/Login";
        options.AccessDeniedPath = "/Access/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Serve Static Assets (CSS, JS, Bootstrap)
app.UseStaticFiles();


// Enable Endpoint Routing
app.UseRouting();

// Enable Session State Middleware
app.UseSession();

// Enable Authentication Middleware (Verifies Admin Identity)
app.UseAuthentication();

// Enable Authorization Middleware (Enforces [Authorize] Restrictions)
app.UseAuthorization();

// Configure Default MVC Endpoint Route Mapping
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Execute Application
app.Run();
