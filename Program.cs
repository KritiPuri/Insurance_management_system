using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using InsuranceManagementSystem.Data;
using InsuranceManagementSystem.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register Repositories and Services
builder.Services.AddScoped<InsuranceManagementSystem.Interfaces.ICustomerRepository, InsuranceManagementSystem.Repositories.CustomerRepository>();
builder.Services.AddScoped<InsuranceManagementSystem.Interfaces.ICategoryRepository, InsuranceManagementSystem.Repositories.CategoryRepository>();
builder.Services.AddScoped<InsuranceManagementSystem.Interfaces.IPolicyRepository, InsuranceManagementSystem.Repositories.PolicyRepository>();
builder.Services.AddScoped<InsuranceManagementSystem.Interfaces.IPolicyRecordRepository, InsuranceManagementSystem.Repositories.PolicyRecordRepository>();
builder.Services.AddScoped<InsuranceManagementSystem.Interfaces.IQuestionRepository, InsuranceManagementSystem.Repositories.QuestionRepository>();
builder.Services.AddScoped<InsuranceManagementSystem.Interfaces.IEmailService, InsuranceManagementSystem.Services.EmailService>();

// Database Configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ASP.NET Identity Configuration
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6; // Simple for development
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configure Application Cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

// Seed Database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        DbInitializer.SeedRolesAndAdminAsync(userManager, roleManager).Wait();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// Configure the HTTP request pipeline.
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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
