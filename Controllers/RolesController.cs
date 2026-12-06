using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BumburysRestaurant.Models;

namespace BumburysRestaurant.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class RolesController : Controller
    {
        private readonly BumburysRestaurantDbContext _context;

        // Roles críticos del sistema que no deben eliminarse ni renombrarse
        private static readonly string[] RolesSistema =
            { "Administrador", "Recepcion", "Mesero", "Cajero", "Cocina" };

        public RolesController(BumburysRestaurantDbContext context)
        {
            _context = context;
        }

        // 1. LEER Y BUSCAR
        public async Task<IActionResult> Index(string? buscar)
        {
            var query = _context.Roles
                .Include(r => r.Usuarios)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                string termino = buscar.Trim().ToLower();
                query = query.Where(r => r.NombreRol.ToLower().Contains(termino) ||
                                        (r.Descripcion != null && r.Descripcion.ToLower().Contains(termino)));
            }

            ViewBag.BuscarActual = buscar;
            return View(await query.OrderBy(r => r.IdRol).ToListAsync());
        }

        // 2. CREAR - GET
        public IActionResult Crear()
        {
            return View();
        }

        // 2. CREAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear([Bind("NombreRol,Descripcion")] Role role)
        {
            if (string.IsNullOrWhiteSpace(role.NombreRol))
            {
                ModelState.AddModelError("NombreRol", "El nombre del rol es obligatorio.");
            }
            else
            {
                role.NombreRol = role.NombreRol.Trim();
                if (role.NombreRol.Length < 3 || role.NombreRol.Length > 50)
                {
                    ModelState.AddModelError("NombreRol", "El nombre debe tener entre 3 y 50 caracteres.");
                }

                bool existe = await _context.Roles
                    .AnyAsync(r => r.NombreRol.ToLower() == role.NombreRol.ToLower());
                if (existe)
                {
                    ModelState.AddModelError("NombreRol", "Ya existe un rol registrado con ese nombre.");
                }
            }

            if (!string.IsNullOrWhiteSpace(role.Descripcion))
            {
                role.Descripcion = role.Descripcion.Trim();
                if (role.Descripcion.Length > 150)
                {
                    ModelState.AddModelError("Descripcion", "La descripción no puede superar los 150 caracteres.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Add(role);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"¡Rol '{role.NombreRol}' registrado correctamente!";
                return RedirectToAction(nameof(Index));
            }

            return View(role);
        }

        // 3. EDITAR - GET
        public async Task<IActionResult> Editar(short? id)
        {
            if (id == null) return NotFound();

            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();

            ViewBag.EsRolSistema = RolesSistema.Contains(role.NombreRol);
            return View(role);
        }

        // 3. EDITAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(short id, [Bind("IdRol,NombreRol,Descripcion")] Role role)
        {
            if (id != role.IdRol) return NotFound();

            var rolOriginal = await _context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.IdRol == id);
            if (rolOriginal == null) return NotFound();

            bool esRolSistema = RolesSistema.Contains(rolOriginal.NombreRol);
            ViewBag.EsRolSistema = esRolSistema;

            if (esRolSistema)
            {
                // Mantener intacto el identificador de seguridad del rol del sistema
                role.NombreRol = rolOriginal.NombreRol;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(role.NombreRol))
                {
                    ModelState.AddModelError("NombreRol", "El nombre del rol es obligatorio.");
                }
                else
                {
                    role.NombreRol = role.NombreRol.Trim();
                    bool duplicado = await _context.Roles
                        .AnyAsync(r => r.NombreRol.ToLower() == role.NombreRol.ToLower() && r.IdRol != id);
                    if (duplicado)
                    {
                        ModelState.AddModelError("NombreRol", "Ya existe otro rol con ese nombre.");
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(role.Descripcion))
            {
                role.Descripcion = role.Descripcion.Trim();
                if (role.Descripcion.Length > 150)
                {
                    ModelState.AddModelError("Descripcion", "La descripción no puede superar los 150 caracteres.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Update(role);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"¡Rol '{role.NombreRol}' actualizado correctamente!";
                return RedirectToAction(nameof(Index));
            }

            return View(role);
        }

        // 4. ELIMINAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(short id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                TempData["Error"] = "El rol seleccionado no existe.";
                return RedirectToAction(nameof(Index));
            }

            if (RolesSistema.Contains(role.NombreRol))
            {
                TempData["Error"] = $"El rol '{role.NombreRol}' es un rol operativo base del sistema y no puede eliminarse.";
                return RedirectToAction(nameof(Index));
            }

            bool tieneUsuarios = await _context.Usuarios.AnyAsync(u => u.IdRol == id);
            if (tieneUsuarios)
            {
                TempData["Error"] = $"No se puede eliminar '{role.NombreRol}' porque tiene usuarios asignados.";
                return RedirectToAction(nameof(Index));
            }

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            TempData["Exito"] = $"¡Rol '{role.NombreRol}' eliminado correctamente!";
            return RedirectToAction(nameof(Index));
        }
    }
}