using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TiendaVasquez.Models;

namespace TiendaVasquez.Controllers;

[AllowAnonymous]
public sealed class AccountController(SignInManager<IdentityUser> signInManager) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View("~/Presentation/Views/Home/Index.cshtml", model);

        var result = await signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
            return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : (await signInManager.UserManager.IsInRoleAsync((await signInManager.UserManager.FindByNameAsync(model.Email))!, "ADMIN") ? Url.Action("Index", "Usuarios")! : Url.Action("Index", "Tareas")!));

        ModelState.AddModelError(string.Empty, "El correo o la contraseña no son correctos.");
        return View("~/Presentation/Views/Home/Index.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
