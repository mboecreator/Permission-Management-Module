using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
// Add HttpClient to call the API project
builder.Services.AddHttpClient("PermissionsApi", client =>
{
    // Api app default URL (adjust if you run API on a different port)
    client.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"] ?? "http://localhost:5001");
});

// Add session support for profile switching
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
});

// Register ApiClient
builder.Services.AddSingleton<PermissionsModule.Web.Services.ApiClient>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Add authorization policies for permissions management
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("OwnerPermission", policy => policy.RequireClaim("role", "Owner"));
    options.AddPolicy("CanManageUsers", policy => policy.RequireClaim("permission", "ManageUsers"));
    options.AddPolicy("CanManageRoles", policy => policy.RequireClaim("permission", "ManageRoles"));
    options.AddPolicy("CanAssignRoles", policy => policy.RequireClaim("permission", "AssignRoles"));
    // Additional policies can be added for Agent/POA, Admin, etc.
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
