using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;
using PustokMvcApp.Options;
using PustokMvcApp.Services;
using PustokMvcApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Check database connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Configure ConnectionStrings__DefaultConnection through User Secrets or an environment variable.");
}

// Register services
builder.Services.AddControllersWithViews();
builder.Services.Configure<PustokMvcApp.Options.StoreOptions>(builder.Configuration.GetSection("Store"));
// Classroom lifetime examples: singleton metadata has no scoped dependencies; database service is scoped; formatter is stateless and transient.
builder.Services.AddSingleton<StoreMetadata>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddTransient<PriceFormatter>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});

var app = builder.Build();

if (app.Configuration.GetValue<bool>("Database:SeedOnStartup"))
{
    await DbInitializer.InitializeAsync(app.Services, app.Configuration, app.Environment);
}

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
