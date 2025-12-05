using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TermProject.Data;
using TermProject.Models;
using TermProject.Services;
using Microsoft.AspNetCore.DataProtection;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

/// db: SQLite connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireNonAlphanumeric = false;
}).AddEntityFrameworkStores<ApplicationDbContext>();

// Add framework services
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // REQUIRED so Identity pages (Login/Register) work

// Register application services BEFORE Build()
builder.Services.AddScoped<SnackService>();
builder.Services.AddHttpClient();
builder.Services.AddScoped<OpenFoodFactsService>();

// Swagger for API docs (API Docs button)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "dp_keys")))
    .SetApplicationName("TermProject");

var app = builder.Build();

/// seed db (apply migrations + seed). Also create a dev admin user for testing.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    SeedData.EnsureSeedData(db);

    // --- DEV: create a test user so you can sign in immediately and see authenticated features.
    // Only do this in development; change credentials for production or remove before submission.
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var testEmail = "test@termproject.local";
    var testPassword = "Test123!";
    var existing = await userManager.FindByEmailAsync(testEmail);
    if (existing == null)
    {
        var user = new ApplicationUser { UserName = testEmail, Email = testEmail, EmailConfirmed = true };
        var createResult = await userManager.CreateAsync(user, testPassword);
        // ignore failure here; if creation fails you'll still be able to register manually
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    // Enable swagger in development so "API Docs" link works locally
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "TermProject API V1"));
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Map Identity Razor Pages (login/register)
app.MapRazorPages();

app.Run();
