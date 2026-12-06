using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BumburysRestaurant.Models;

namespace BumburysRestaurant.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class MesasController : Controller
    {
        private readonly BumburysRestaurantDbContext _context;
        private static readonly string[] EstadosValidos = { "Disponible", "Ocupada", "Sucia" };

        public MesasController(BumburysRestaurantDbContext context)
        {
            _context = context;
        }

        // 1. LEER Y BUSCAR
        public async Task<IActionResult> Index(string? buscar, string? estado)
        {
            var query = _context.Mesas.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                string termino = buscar.Trim().ToLower();
                query = query.Where(m => m.NumeroMesa.ToLower().Contains(termino) ||
                                        m.Capacidad.ToString().Contains(termino));
            }

            if (!string.IsNullOrWhiteSpace(estado) && EstadosValidos.Contains(estado))
            {
                query = query.Where(m => m.EstadoMesa == estado);
            }

            ViewBag.BuscarActual = buscar;
            ViewBag.EstadoActual = estado;
            return View(await query.OrderBy(m => m.IdMesa).ToListAsync());
        }

        // 2. CREAR - GET
        public IActionResult Crear()
        {
            return View(new Mesa { Capacidad = 4, EstadoMesa = "Disponible" });
        }

        // 2. CREAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear([Bind("NumeroMesa,Capacidad,EstadoMesa")] Mesa mesa)
        {
            if (string.IsNullOrWhiteSpace(mesa.NumeroMesa))
            {
                ModelState.AddModelError("NumeroMesa", "El nombre o número de mesa es obligatorio.");
            }
            else
            {
                mesa.NumeroMesa = mesa.NumeroMesa.Trim();
                if (mesa.NumeroMesa.Length > 20)
                {
                    ModelState.AddModelError("NumeroMesa", "Máximo 20 caracteres.");
                }

                bool existe = await _context.Mesas
                    .AnyAsync(m => m.NumeroMesa.ToLower() == mesa.NumeroMesa.ToLower());
                if (existe)
                {
                    ModelState.AddModelError("NumeroMesa", "Ya existe una mesa registrada con ese nombre o número.");
                }
            }

            if (mesa.Capacidad < 1 || mesa.Capacidad > 30)
            {
                ModelState.AddModelError("Capacidad", "La capacidad debe estar entre 1 y 30 personas.");
            }

            if (string.IsNullOrWhiteSpace(mesa.EstadoMesa) || !EstadosValidos.Contains(mesa.EstadoMesa))
            {
                ModelState.AddModelError("EstadoMesa", "Seleccione un estado inicial válido.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(mesa);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"¡{mesa.NumeroMesa} registrada correctamente!";
                return RedirectToAction(nameof(Index));
            }

            return View(mesa);
        }

        // 3. EDITAR - GET
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null) return NotFound();

            var mesa = await _context.Mesas.FindAsync(id);
            if (mesa == null) return NotFound();

            return View(mesa);
        }

        // 3. EDITAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("IdMesa,NumeroMesa,Capacidad,EstadoMesa")] Mesa mesa)
        {
            if (id != mesa.IdMesa) return NotFound();

            if (string.IsNullOrWhiteSpace(mesa.NumeroMesa))
            {
                ModelState.AddModelError("NumeroMesa", "El nombre o número de mesa es obligatorio.");
            }
            else
            {
                mesa.NumeroMesa = mesa.NumeroMesa.Trim();
                bool duplicada = await _context.Mesas
                    .AnyAsync(m => m.NumeroMesa.ToLower() == mesa.NumeroMesa.ToLower() && m.IdMesa != id);
                if (duplicada)
                {
                    ModelState.AddModelError("NumeroMesa", "Ya existe otra mesa con ese nombre o número.");
                }
            }

            if (mesa.Capacidad < 1 || mesa.Capacidad > 30)
            {
                ModelState.AddModelError("Capacidad", "La capacidad debe estar entre 1 y 30 personas.");
            }

            if (string.IsNullOrWhiteSpace(mesa.EstadoMesa) || !EstadosValidos.Contains(mesa.EstadoMesa))
            {
                ModelState.AddModelError("EstadoMesa", "Seleccione un estado válido.");
            }

            if (ModelState.IsValid)
            {
                _context.Update(mesa);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"¡{mesa.NumeroMesa} actualizada correctamente!";
                return RedirectToAction(nameof(Index));
            }

            return View(mesa);
        }

        // 4. ELIMINAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var mesa = await _context.Mesas.FindAsync(id);
            if (mesa == null)
            {
                TempData["Error"] = "La mesa seleccionada no existe.";
                return RedirectToAction(nameof(Index));
            }

            if (mesa.EstadoMesa == "Ocupada")
            {
                TempData["Error"] = $"No se puede eliminar '{mesa.NumeroMesa}' porque actualmente está Ocupada.";
                return RedirectToAction(nameof(Index));
            }

            bool tieneOrdenes = await _context.Ordenes.AnyAsync(o => o.IdMesa == id);
            if (tieneOrdenes)
            {
                TempData["Error"] = $"No se puede eliminar '{mesa.NumeroMesa}' porque tiene historial de órdenes registradas.";
                return RedirectToAction(nameof(Index));
            }

            _context.Mesas.Remove(mesa);
            await _context.SaveChangesAsync();
            TempData["Exito"] = $"¡{mesa.NumeroMesa} eliminada correctamente!";
            return RedirectToAction(nameof(Index));
        }
    }
}