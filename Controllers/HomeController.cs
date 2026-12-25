using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokMvcApp.Data;
using PustokMvcApp.Models;
using PustokMvcApp.ViewModels;
using PustokMvcApp.Services.Interfaces;
using PustokMvcApp.Options;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace PustokMvcApp.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;
    private readonly IBookService _bookService;
    private readonly StoreOptions _storeOptions;

    public HomeController(AppDbContext context, IBookService bookService, IOptions<StoreOptions> storeOptions)
    {
        _context = context;
        _bookService = bookService;
        _storeOptions = storeOptions.Value;
    }

 public async Task<IActionResult> Index()
{
    HomeVm homeVm = new HomeVm
    {
        Sliders = await _context.Sliders
            .AsNoTracking()
            .OrderBy(s => s.Order)
            .ToListAsync(),

        FeaturedBooks = await _context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.BookImages)
            .Where(b => b.IsFeatured)
            .OrderBy(b => b.Name)
            .Take(Math.Max(1, _storeOptions.BooksPerPage))
            .ToListAsync(),

        NewBooks = await _context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.BookImages)
            .Where(b => b.IsNew)
            .OrderBy(b => b.Name)
            .Take(Math.Max(1, _storeOptions.BooksPerPage))
            .ToListAsync(),

        DiscountedBooks = await _context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.BookImages)
            .Where(b => b.DiscountPrice > 0
                     && b.DiscountPrice < b.Price)
            .OrderBy(b => b.Name)
            .Take(Math.Max(1, _storeOptions.BooksPerPage))
            .ToListAsync()
    };

    return View(homeVm);
}
    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> BookDetail(Guid id, CancellationToken cancellationToken)
    {
        var book = await _bookService.GetDetailsAsync(id, cancellationToken);
        if (book is null) return NotFound();
        return View(new BookDetailVm { Book = book, Currency = _storeOptions.Currency });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(Guid bookId, string content, CancellationToken cancellationToken)
    {
        var bookExists = await _context.Books.AnyAsync(x => x.Id == bookId, cancellationToken);
        if (!bookExists) return NotFound();
        if (string.IsNullOrWhiteSpace(content) || content.Trim().Length < 2 || content.Trim().Length > 2000)
        {
            TempData["Error"] = "Comments must be between 2 and 2000 characters.";
            return RedirectToAction(nameof(BookDetail), new { id = bookId });
        }
        _context.BookComments.Add(new BookComment { BookId = bookId, UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!, Content = content.Trim() });
        await _context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(BookDetail), new { id = bookId });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteComment(Guid id, CancellationToken cancellationToken)
    {
        var comment = await _context.BookComments.FindAsync([id], cancellationToken);
        if (comment is null) return NotFound();
        if (!User.IsInRole("Admin") && comment.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier)) return Forbid();
        var bookId = comment.BookId;
        _context.BookComments.Remove(comment);
        await _context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(BookDetail), new { id = bookId });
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

