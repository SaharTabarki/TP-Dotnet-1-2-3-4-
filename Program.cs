
using MongoDB.Driver;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

using ASPCoreFirstApp.Settings;
using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Services;
using ASPCoreFirstApp.Repositories;
using ASPCoreFirstApp.Models;

var builder = WebApplication.CreateBuilder(args);

// ========================================
// 1. MVC
// ========================================

builder.Services.AddControllersWithViews();

// ========================================
// 2. MongoDB
// ========================================

builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp
        .GetRequiredService<IOptions<MongoDbSettings>>()
        .Value;

    return new MongoClient(settings.ConnectionString);
});

builder.Services.AddScoped<ReviewService>();

// ========================================
// 3. Entity Framework Core
// ========================================

// Catalogue
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Locations
builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection2")));

// Identity
builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("IdentityConnection")));

// ========================================
// 4. Repositories
// ========================================

builder.Services.AddScoped(
    typeof(IGenericRepository<,>),
    typeof(GenericRepository<,>));

builder.Services.AddScoped<IMovieRepository, MovieRepository>();

// ========================================
// 5. Services
// ========================================

builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<RentalService>();

// ========================================
// 6. ASP.NET Core Identity
// ========================================

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppIdentityDbContext>();

// Password policy
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
});

builder.Services.AddRazorPages();

// ========================================
// 7. Build
// ========================================

var app = builder.Build();

// ========================================
// 8. HTTP Request Pipeline
// ========================================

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

// ========================================
// 9. Routes
// ========================================

app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
