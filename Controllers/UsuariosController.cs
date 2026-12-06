using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BumburysRestaurant.Models;

namespace BumburysRestaurant.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly BumburysRestaurantDbContext _context;

        public UsuariosController(BumburysRestaurantDbContext context)
        {
            _context = context;
        }

        // 1. LEER Y BUSCAR
        public async Task<IActionResult> Index(string? buscar)
        {
            var query = _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                string termino = buscar.Trim().ToLower();
                query = query.Where(u => u.NombreCompleto.ToLower().Contains(termino) ||
                                        u.NombreUsuario.ToLower().Contains(termino) ||
                                        (u.IdRolNavigation != null && u.IdRolNavigation.NombreRol.ToLower().Contains(termino)));
            }

            ViewBag.BuscarActual = buscar;
            return View(await query.OrderBy(u => u.IdUsuario).ToListAsync());
        }

        // 2. INSERTAR - GET
        public async Task<IActionResult> Crear()
        {
            ViewBag.Roles = new SelectList(await _context.Roles.ToListAsync(), "IdRol", "NombreRol");
            return View(new Usuario { Activo = true });
        }

        // 2. INSERTAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear([Bind("NombreCompleto,NombreUsuario,Contrasena,IdRol")] Usuario usuario)
        {
            ModelState.Remove(nameof(Usuario.IdRolNavigation));
            ModelState.Remove(nameof(Usuario.Ordenes));

            if (string.IsNullOrWhiteSpace(usuario.NombreCompleto))
                ModelState.AddModelError("NombreCompleto", "El nombre completo es obligatorio.");
            else
                usuario.NombreCompleto = usuario.NombreCompleto.Trim();

            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
            {
                ModelState.AddModelError("NombreUsuario", "El nombre de usuario es obligatorio.");
            }
            else
            {
                usuario.NombreUsuario = usuario.NombreUsuario.Trim();
                if (await _context.Usuarios.AnyAsync(u => u.NombreUsuario.ToLower() == usuario.NombreUsuario.ToLower()))
                {
                    ModelState.AddModelError("NombreUsuario", "El nombre de usuario ya está en uso por otra persona.");
                }
            }

            if (string.IsNullOrWhiteSpace(usuario.Contrasena) || usuario.Contrasena.Length < 4)
            {
                ModelState.AddModelError("Contrasena", "La contraseña debe tener al menos 4 caracteres.");
            }

            if (usuario.IdRol <= 0 || !await _context.Roles.AnyAsync(r => r.IdRol == usuario.IdRol))
            {
                ModelState.AddModelError("IdRol", "Debe seleccionar un rol válido.");
            }

            if (ModelState.IsValid)
            {
                usuario.Activo = true;
                usuario.FechaCreacion = DateTime.Now;

                _context.Add(usuario);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"¡Usuario '{usuario.NombreUsuario}' registrado correctamente!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Roles = new SelectList(await _context.Roles.ToListAsync(), "IdRol", "NombreRol", usuario.IdRol);
            return View(usuario);
        }

        // 3. ACTUALIZAR - GET
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            ViewBag.Roles = new SelectList(await _context.Roles.ToListAsync(), "IdRol", "NombreRol", usuario.IdRol);
            return View(usuario);
        }

        // 3. ACTUALIZAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("IdUsuario,NombreCompleto,NombreUsuario,Contrasena,IdRol,Activo")] Usuario usuario)
        {
            if (id != usuario.IdUsuario) return NotFound();

            ModelState.Remove(nameof(Usuario.IdRolNavigation));
            ModelState.Remove(nameof(Usuario.Ordenes));

            var usuarioDb = await _context.Usuarios.FindAsync(id);
            if (usuarioDb == null) return NotFound();

            if (string.IsNullOrWhiteSpace(usuario.NombreCompleto))
                ModelState.AddModelError("NombreCompleto", "El nombre completo es obligatorio.");
            else
                usuario.NombreCompleto = usuario.NombreCompleto.Trim();

            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
            {
                ModelState.AddModelError("NombreUsuario", "El nombre de usuario es obligatorio.");
            }
            else
            {
                usuario.NombreUsuario = usuario.NombreUsuario.Trim();
                if (await _context.Usuarios.AnyAsync(u => u.NombreUsuario.ToLower() == usuario.NombreUsuario.ToLower() && u.IdUsuario != id))
                {
                    ModelState.AddModelError("NombreUsuario", "El nombre de usuario ya está en uso.");
                }
            }

            if (usuario.IdRol <= 0 || !await _context.Roles.AnyAsync(r => r.IdRol == usuario.IdRol))
            {
                ModelState.AddModelError("IdRol", "Debe seleccionar un rol válido.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    usuarioDb.NombreCompleto = usuario.NombreCompleto;
                    usuarioDb.NombreUsuario = usuario.NombreUsuario;
                    usuarioDb.IdRol = usuario.IdRol;
                    usuarioDb.Activo = usuario.Activo;

                    if (!string.IsNullOrWhiteSpace(usuario.Contrasena))
                    {
                        usuarioDb.Contrasena = usuario.Contrasena;
                    }

                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"¡Usuario '{usuarioDb.NombreUsuario}' actualizado correctamente!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Usuarios.AnyAsync(e => e.IdUsuario == usuario.IdUsuario))
                        return NotFound();
                    throw;
                }
            }

            ViewBag.Roles = new SelectList(await _context.Roles.ToListAsync(), "IdRol", "NombreRol", usuario.IdRol);
            return View(usuario);
        }

        // 4. ELIMINAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(claimId, out int idActual) && idActual == id)
            {
                TempData["Error"] = "No puedes eliminar tu propio usuario mientras tienes la sesión iniciada.";
                return RedirectToAction(nameof(Index));
            }

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                bool tieneOrdenes = await _context.Ordenes.AnyAsync(o => o.IdUsuario == id);
                if (tieneOrdenes)
                {
                    TempData["Error"] = "No se puede eliminar este usuario porque ya tiene órdenes registradas. Puedes editarlo y desactivarlo.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
                TempData["Exito"] = "¡Usuario eliminado correctamente!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}