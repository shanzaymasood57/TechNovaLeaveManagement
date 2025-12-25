using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechNovaLeaveManagement.Data;

var builder = WebApplication.CreateBuilder(args);

// =====================
// ADD SERVICES
// =====================

// MVC
builder.Services.AddControllersWithViews();

// DbContext + SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity + Roles
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

// =====================
// SEED ROLES & ADMIN USER
// =====================
await SeedDataAsync(app);

// =====================
// MIDDLEWARE
// =====================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ?? Authentication MUST come before Authorization
app.UseAuthentication();
app.UseAuthorization();

// =====================
// ROUTING
// =====================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); // ?? Required for Identity pages

app.Run();


// =====================
// ASYNC SEED METHOD
// =====================
async Task SeedDataAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;

    try
    {
        // Seed Roles
        await RoleInitializer.SeedRoles(services);

        // Seed Admin User
        await AdminInitializer.SeedAdmin(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding roles/admin.");
    }
}
