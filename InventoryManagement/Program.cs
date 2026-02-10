//access to AppDbContext
using InventoryManagement.Data;
//Enables Entity Framework Core-->Without these → database code won’t compile.
using Microsoft.EntityFrameworkCore;

//Creates the application builder
var builder = WebApplication.CreateBuilder(args);

//Enables mvc architecture -- access of controllers & views
builder.Services.AddControllersWithViews();

// (Code First) Dependency Injection --> Connects app to sql Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Stores Admin Login information -->keeps logged in for 30minutes
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
});

//Finalizes Configuration
var app = builder.Build();

// Error handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Security + Static Files
app.UseHttpsRedirection();//Redirects HTTP to HTTPS
app.UseStaticFiles();   //  REQUIRED for CSS , JS ,Bootstrap Loading

// Routing
app.UseRouting();

// Session & Authorization
app.UseSession();
app.UseAuthorization();

// Default Route → Admin Login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
