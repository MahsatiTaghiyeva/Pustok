using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using PustokMvcApp.Data; using PustokMvcApp.Models; using PustokMvcApp.ViewModels.Admin;
namespace PustokMvcApp.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="Admin")] public sealed class SlidersController(AppDbContext db):Controller
{
 public async Task<IActionResult> Index()=>View(await db.Sliders.AsNoTracking().OrderBy(x=>x.Order).ToListAsync());
 public async Task<IActionResult> Details(Guid id){var x=await db.Sliders.FindAsync(id);return x is null?NotFound():View(x);}
 [HttpGet] public IActionResult Create()=>View("Form",new SliderFormVm());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(SliderFormVm vm){if(!ModelState.IsValid)return View("Form",vm); db.Sliders.Add(new Slider{Title=vm.Title,Description=vm.Description,ImageUrl=vm.ImageUrl,ButtonText=vm.ButtonText,ButtonUrl=vm.ButtonUrl,Order=vm.Order});await db.SaveChangesAsync();TempData["Success"]="Slider created.";return RedirectToAction(nameof(Index));}
 [HttpGet] public async Task<IActionResult> Edit(Guid id){var x=await db.Sliders.FindAsync(id);return x is null?NotFound():View("Form",new SliderFormVm{Id=x.Id,Title=x.Title,Description=x.Description,ImageUrl=x.ImageUrl,ButtonText=x.ButtonText,ButtonUrl=x.ButtonUrl,Order=x.Order});}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Edit(Guid id,SliderFormVm vm){if(id!=vm.Id)return BadRequest();if(!ModelState.IsValid)return View("Form",vm);var x=await db.Sliders.FindAsync(id);if(x is null)return NotFound();x.Title=vm.Title;x.Description=vm.Description;x.ImageUrl=vm.ImageUrl;x.ButtonText=vm.ButtonText;x.ButtonUrl=vm.ButtonUrl;x.Order=vm.Order;await db.SaveChangesAsync();TempData["Success"]="Slider updated.";return RedirectToAction(nameof(Index));}
 [HttpGet] public async Task<IActionResult> Delete(Guid id){var x=await db.Sliders.FindAsync(id);return x is null?NotFound():View(x);}
 [HttpPost,ActionName("Delete"),ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(Guid id){var x=await db.Sliders.FindAsync(id);if(x is null)return NotFound();db.Sliders.Remove(x);await db.SaveChangesAsync();TempData["Success"]="Slider deleted.";return RedirectToAction(nameof(Index));}
}
