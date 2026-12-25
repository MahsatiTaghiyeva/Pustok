using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PustokMvcApp.Models;
using PustokMvcApp.ViewModels;
namespace PustokMvcApp.Controllers;
public sealed class AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, RoleManager<IdentityRole> roles) : Controller
{
    [HttpGet] public IActionResult Register() => View(new RegisterVm());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Register(RegisterVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var user = new ApplicationUser { UserName = vm.UserName, Email = vm.Email };
        var result = await users.CreateAsync(user, vm.Password);
        if (!result.Succeeded) { foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description); return View(vm); }
        if (!await roles.RoleExistsAsync("User")) await roles.CreateAsync(new IdentityRole("User"));
        await users.AddToRoleAsync(user, "User"); await signIn.SignInAsync(user, false);
        return RedirectToAction("Index", "Home");
    }
    [HttpGet] public IActionResult Login(string? returnUrl = null) => View(new LoginVm { ReturnUrl = returnUrl });
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Login(LoginVm vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var user = await users.FindByEmailAsync(vm.UserNameOrEmail) ?? await users.FindByNameAsync(vm.UserNameOrEmail);
        if (user is null) { ModelState.AddModelError(string.Empty, "Invalid username/email or password."); return View(vm); }
        var result = await signIn.PasswordSignInAsync(user, vm.Password, vm.RememberMe, true);
        if (!result.Succeeded) { ModelState.AddModelError(string.Empty, "Invalid username/email or password."); return View(vm); }
        if (await users.IsInRoleAsync(user, "Admin")) return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        return Url.IsLocalUrl(vm.ReturnUrl) ? LocalRedirect(vm.ReturnUrl!) : RedirectToAction("Index", "Home");
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Logout() { await signIn.SignOutAsync(); return RedirectToAction("Index", "Home"); }
    [HttpGet, Microsoft.AspNetCore.Authorization.Authorize] public IActionResult Account() => View();
}
