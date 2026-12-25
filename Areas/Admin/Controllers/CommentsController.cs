using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using Microsoft.EntityFrameworkCore;using PustokMvcApp.Data;
namespace PustokMvcApp.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="Admin")]public sealed class CommentsController(AppDbContext db):Controller
{
 public async Task<IActionResult> Index()=>View(await db.BookComments.AsNoTracking().Include(x=>x.Book).Include(x=>x.User).OrderByDescending(x=>x.CreatedAt).ToListAsync());
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Delete(Guid id){var x=await db.BookComments.FindAsync(id);if(x is null)return NotFound();db.BookComments.Remove(x);await db.SaveChangesAsync();TempData["Success"]="Comment deleted.";return RedirectToAction(nameof(Index));}
}
