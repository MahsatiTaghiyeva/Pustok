using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Models;
namespace PustokMvcApp.Data;
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration, IHostEnvironment environment)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var role in new[] { "Admin", "User" }) if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
        if (environment.IsDevelopment())
        {
            var email = configuration["SeedAdmin:Email"];
            var password = configuration["SeedAdmin:Password"];
            if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password) && await users.FindByEmailAsync(email) is null)
            {
                var admin = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
                var result = await users.CreateAsync(admin, password);
                if (result.Succeeded) await users.AddToRoleAsync(admin, "Admin");
            }
        }
        var author = await db.Authors.OrderBy(x => x.FullName).FirstOrDefaultAsync();
        if (author is null)
        {
            author = new Author { FullName = "Jane Austen", Description = "Classic English novelist." };
            db.Authors.Add(author);
        }
        var tags = await db.BookTags.OrderBy(x => x.Name).Take(3).ToListAsync();
        if (tags.Count == 0)
        {
            tags = [new BookTag { Name = "Classic" }, new BookTag { Name = "Fiction" }, new BookTag { Name = "New" }];
            db.BookTags.AddRange(tags);
        }
        if (!await db.Books.AnyAsync())
        {
            db.Books.AddRange(
                new Book { Name = "Pride and Prejudice", Description = "A beloved novel of manners, family, and first impressions.", Code = "PUS-001", Price = 18.99m, DiscountPrice = 14.99m, InStock = true, IsFeatured = true, Author = author, BookTags = tags.Take(2).ToList() },
                new Book { Name = "Sense and Sensibility", Description = "Two sisters navigate love and hardship.", Code = "PUS-002", Price = 16.50m, InStock = true, IsNew = true, Author = author, BookTags = tags.Take(1).ToList() });
        }
        if (!await db.Sliders.AnyAsync())
            db.Sliders.Add(new Slider { Title = "Stories worth keeping", Description = "Find your next favorite book at Pustok.", ImageUrl = "/image/bg-images/home-slider-1-ai.png", ButtonText = "Browse books", ButtonUrl = "/", Order = 1 });
        await db.SaveChangesAsync();
    }
}
