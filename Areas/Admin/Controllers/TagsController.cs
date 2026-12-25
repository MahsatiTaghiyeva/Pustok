using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using Microsoft.EntityFrameworkCore;using PustokMvcApp.Data;using PustokMvcApp.Models;
namespace PustokMvcApp.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="Admin")] public sealed class TagsController(AppDbContext db):Controller
{
 public async Task<IActionResult> Index()=>View(await db.BookTags.Include(x=>x.Books).OrderBy(x=>x.Name).ToListAsync());
 [HttpGet]public IActionResult Create()=>View("Form",new BookTag());
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Create(BookTag x){if(string.IsNullOrWhiteSpace(x.Name))ModelState.AddModelError(nameof(x.Name),"Name is required.");if(!ModelState.IsValid)return View("Form",x);x.Id=Guid.NewGuid();db.BookTags.Add(x);await db.SaveChangesAsync();TempData["Success"]="Tag created.";return RedirectToAction(nameof(Index));}
 [HttpGet]public async Task<IActionResult>Edit(Guid id){var x=await db.BookTags.FindAsync(id);return x is null?NotFound():View("Form",x);}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Edit(Guid id,BookTag vm){if(id!=vm.Id)return BadRequest();if(string.IsNullOrWhiteSpace(vm.Name))ModelState.AddModelError(nameof(vm.Name),"Name is required.");if(!ModelState.IsValid)return View("Form",vm);var x=await db.BookTags.FindAsync(id);if(x is null)return NotFound();x.Name=vm.Name;await db.SaveChangesAsync();TempData["Success"]="Tag updated.";return RedirectToAction(nameof(Index));}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult>Delete(Guid id){var x=await db.BookTags.Include(t=>t.Books).FirstOrDefaultAsync(t=>t.Id==id);if(x is null)return NotFound();if(x.Books.Count>0){TempData["Error"]="Remove the tag from books before deleting it.";return RedirectToAction(nameof(Index));}db.BookTags.Remove(x);await db.SaveChangesAsync();TempData["Success"]="Tag deleted.";return RedirectToAction(nameof(Index));}
}
