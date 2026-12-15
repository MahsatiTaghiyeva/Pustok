using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;
using PustokMvcApp.ViewModels;

namespace PustokMvcApp.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        HomeVm homeVm = new HomeVm
        {
            Sliders = await _context.Sliders.ToListAsync(),
            
            FeaturedBooks = await _context.Books
            .Include(b => b.Author)
                .Where(b => b.IsFeatured)
                .ToListAsync(),

            NewBooks = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookImages)
                .Where(b => b.IsNew)
                .ToListAsync(),

            DiscountedBooks = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookImages)
                .Where(b => b.DiscountPrice > 0 && b.DiscountPrice < b.Price)
                .ToListAsync()
        };

        return View(homeVm);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}