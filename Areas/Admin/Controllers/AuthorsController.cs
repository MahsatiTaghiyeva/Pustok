using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using PustokMvcApp.Data; using PustokMvcApp.Models; using PustokMvcApp.ViewModels.Admin;
namespace PustokMvcApp.Areas.Admin.Controllers;
[Area("Admin"), Authorize(Roles="Admin")] public sealed class AuthorsController(AppDbContext db) : Controller
{
 public async Task<IActionResult> Index()=>View(await db.Authors.AsNoTracking().Include(x=>x.Books).OrderBy(x=>x.FullName).ToListAsync());
 public async Task<IActionResult> Details(Guid id){var x=await db.Authors.AsNoTracking().Include(a=>a.Books).FirstOrDefaultAsync(a=>a.Id==id); return x is null?NotFound():View(x);}
 [HttpGet] public IActionResult Create()=>View("Form",new AuthorFormVm());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(AuthorFormVm vm){if(!ModelState.IsValid)return View("Form",vm); db.Authors.Add(new Author{FullName=vm.FullName.Trim(),Description=vm.Description,ImageUrl=vm.ImageUrl}); await db.SaveChangesAsync(); TempData["Success"]="Author created."; return RedirectToAction(nameof(Index));}
 [HttpGet] public async Task<IActionResult> Edit(Guid id){var x=await db.Authors.FindAsync(id); return x is null?NotFound():View("Form",new AuthorFormVm{Id=x.Id,FullName=x.FullName,Description=x.Description,ImageUrl=x.ImageUrl});}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Edit(Guid id,AuthorFormVm vm){if(id!=vm.Id)return BadRequest(); if(!ModelState.IsValid)return View("Form",vm); var x=await db.Authors.FindAsync(id); if(x is null)return NotFound(); x.FullName=vm.FullName.Trim(); x.Description=vm.Description; x.ImageUrl=vm.ImageUrl; await db.SaveChangesAsync(); TempData["Success"]="Author updated."; return RedirectToAction(nameof(Index));}
 [HttpGet] public async Task<IActionResult> Delete(Guid id){var x=await db.Authors.AsNoTracking().Include(a=>a.Books).FirstOrDefaultAsync(a=>a.Id==id); return x is null?NotFound():View(x);}
 [HttpPost,ActionName("Delete"),ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(Guid id){var x=await db.Authors.Include(a=>a.Books).FirstOrDefaultAsync(a=>a.Id==id); if(x is null)return NotFound(); if(x.Books.Count>0){TempData["Error"]="Reassign or remove this author's books before deleting the author."; return RedirectToAction(nameof(Index));} db.Authors.Remove(x); await db.SaveChangesAsync(); TempData["Success"]="Author deleted."; return RedirectToAction(nameof(Index));}
}
