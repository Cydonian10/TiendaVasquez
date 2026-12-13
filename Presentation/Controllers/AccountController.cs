using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Models;

namespace TiendaVasquez.Controllers;

public sealed class AccountController(
    SignInManager<IdentityUser> signInManager,
    IUsuarioRepository usuarios
) : Controller
{
    [AllowAnonymous]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", User.IsInRole("ADMIN") ? "Dashboard" : "Tienda");

        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View("~/Presentation/Views/Home/Index.cshtml", model);

        var usuario = await signInManager.UserManager.FindByNameAsync(model.Email);
        if (
            usuario is null
            || !(await signInManager.PasswordSignInAsync(
                usuario, model.Password, model.RememberMe, lockoutOnFailure: true
            )).Succeeded
        )
        {
            ModelState.AddModelError(string.Empty, "El correo o la contraseña no son correctos.");
            return View("~/Presentation/Views/Home/Index.cshtml", model);
        }

        if (!await usuarios.EstaActivoAsync(usuario.Id, HttpContext.RequestAborted))
        {
            await signInManager.SignOutAsync();
            ModelState.AddModelError(string.Empty, "Esta cuenta está desactivada.");
            return View("~/Presentation/Views/Home/Index.cshtml", model);
        }

        if (!await signInManager.UserManager.IsInRoleAsync(usuario, "ADMIN"))
            return RedirectToAction("Index", "Tienda");

        return Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl!)
            : RedirectToAction("Index", "Dashboard");
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
