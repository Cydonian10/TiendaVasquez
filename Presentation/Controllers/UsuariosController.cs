using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Infrastructure.Persistence;
using TiendaVasquez.Models;

namespace TiendaVasquez.Controllers;

[Authorize(Roles = "ADMIN")]
public class UsuariosController(ApplicationDbContext db, UserManager<IdentityUser> users) : Controller
{
    public async Task<IActionResult> Index(string? buscar, string? rol, int pagina = 1)
    {
        buscar = buscar?.Trim();
        var query = from u in db.Users
                    join p in db.Personas on u.Id equals p.UsuarioId into personas
                    from p in personas.DefaultIfEmpty()
                    select new { u, p };
        if (!string.IsNullOrEmpty(buscar))
        {
            var term = buscar.ToLower();
            query = query.Where(x => x.u.Email!.ToLower().Contains(term) || (x.p != null && (x.p.Nombre.ToLower().Contains(term) || x.p.ApellidoPaterno.ToLower().Contains(term) || x.p.ApellidoMaterno.ToLower().Contains(term) || x.p.Dni.Contains(term))));
        }
        if (rol is "ADMIN" or "CLIENTE")
            query = query.Where(x => db.UserRoles.Any(ur => ur.UserId == x.u.Id && db.Roles.Any(r => r.Id == ur.RoleId && r.Name == rol)));
        var count = await query.CountAsync();
        int pages = Math.Max(1, (count + 9) / 10);
        pagina = Math.Clamp(pagina, 1, pages);
        var entries = await query.OrderBy(x => x.u.Email).Skip((pagina - 1) * 10).Take(10).ToListAsync();
        var rows = new List<UsuarioFila>();
        foreach (var x in entries)
        {
            var userRoles = await users.GetRolesAsync(x.u);
            rows.Add(new(x.u.Email ?? "", x.p == null ? "Sin datos de persona" : $"{x.p.Nombre} {x.p.ApellidoPaterno} {x.p.ApellidoMaterno}", x.p?.Dni ?? "—", string.Join(", ", userRoles)));
        }
        return View(new UsuariosListado(rows, pagina, pages, buscar, rol));
    }
    public IActionResult Crear() => View(new UsuarioFormulario());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(UsuarioFormulario model)
    {
        if (model.Rol is not ("ADMIN" or "CLIENTE")) ModelState.AddModelError(nameof(model.Rol), "Selecciona un rol válido.");
        if (model.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today)) ModelState.AddModelError(nameof(model.FechaNacimiento), "La fecha no puede estar en el futuro.");
        if (await db.Personas.AnyAsync(x => x.Dni == model.Dni)) ModelState.AddModelError(nameof(model.Dni), "Este DNI ya está registrado.");
        if (!ModelState.IsValid) return View(model);
        await using var transaction = await db.Database.BeginTransactionAsync();
        var user = new IdentityUser { UserName = model.Email.Trim(), Email = model.Email.Trim() };
        var result = await users.CreateAsync(user, model.Password);
        if (!result.Succeeded) { foreach (var error in result.Errors) ModelState.AddModelError("", error.Description); return View(model); }
        var assigned = await users.AddToRoleAsync(user, model.Rol);
        if (!assigned.Succeeded) { foreach (var error in assigned.Errors) ModelState.AddModelError("", error.Description); return View(model); }
        db.Personas.Add(new Persona { UsuarioId = user.Id, Nombre = model.Nombre.Trim(), ApellidoPaterno = model.ApellidoPaterno.Trim(), ApellidoMaterno = model.ApellidoMaterno.Trim(), FechaNacimiento = model.FechaNacimiento!.Value, Dni = model.Dni });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Mensaje"] = "Usuario creado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
