using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PF_LAB3_BSIT31A1_Gerry_Vilda.Data;

var builder = WebApplication.CreateBuilder(args);

// -------------------------
// Database contexts
// -------------------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<GreedDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("GreedDb")));

// -------------------------
// Identity (if using individual auth)
// -------------------------
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
        options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// -------------------------
// MVC + Razor Pages
// -------------------------
builder.Services.AddControllersWithViews();  // MVC controllers + views
builder.Services.AddRazorPages();            // Razor Pages (Identity UI etc.)

var app = builder.Build();

// -------------------------
// HTTP request pipeline
// -------------------------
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

// MVC route: default to Cards/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cards}/{action=Index}/{id?}");

// Razor Pages route (Identity UI etc.)
app.MapRazorPages();

app.Run();
