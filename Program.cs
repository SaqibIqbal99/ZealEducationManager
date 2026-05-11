// Required namespaces for Identity, Entity Framework, and Database
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Areas.Identity.Data;
using ZealEducationManager.Data;
using ZealEducationManager.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Add MVC services (Controllers + Views)
builder.Services.AddControllersWithViews();

// 2. Database Connection - Using the DbContext from Areas/Identity/Data
builder.Services.AddDbContext<ZealEducationManagerIdentityDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// Add Email Service
builder.Services.AddScoped<IEmailService, EmailService>();

// 3. Identity Configuration (Login, Register, Roles)
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    // Disable email confirmation for simplicity
    options.SignIn.RequireConfirmedAccount = false;

    // Simple password requirements for testing
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 3;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddRoles<IdentityRole>()                      // Enable Roles (Admin, Staff)
.AddEntityFrameworkStores<ZealEducationManagerIdentityDbContext>(); // Use Areas DbContext

var app = builder.Build();

// Seed Roles
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    // Seed Roles
    string[] roles = { "Admin", "Staff", "Student" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Seed Admin User
    var adminEmail = "admin@zealedu.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new ApplicationUser { UserName = adminEmail, Email = adminEmail };
        await userManager.CreateAsync(adminUser, "Admin@123");
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}

// 4. Development vs Production error handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts(); // HTTP Strict Transport Security
}

// 5. Middleware pipeline (order matters!)
app.UseHttpsRedirection();  // Redirect HTTP to HTTPS
app.UseStaticFiles();       // Serve static files (CSS, JS, Images)
app.UseRouting();           // Enable routing

app.UseAuthentication();    // IMPORTANT: Identity authentication (Login)
app.UseAuthorization();     // IMPORTANT: Role-based authorization

// 6. Default route mapping
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 7. Enable Razor Pages (needed for Identity UI)
app.MapRazorPages();

// 8. Run the application
app.Run();