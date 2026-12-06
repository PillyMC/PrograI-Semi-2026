using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BumburysRestaurant.Models;

namespace BumburysRestaurant.Controllers
{
    [Authorize(Roles = "Administrador,Cocina")]
    public class CocinaController : Controller
    {
        private readonly BumburysRestaurantDbContext _context;

        public CocinaController(BumburysRestaurantDbContext context)
        {
            _context = context;
        }

        // GET: Monitor de Cocina
        public async Task<IActionResult> Index()
        {
            var ordenes = await _context.Ordenes
                .Include(o => o.IdTipoEntregaNavigation)
                .Include(o => o.IdMesaNavigation)
                .Include(o => o.DetalleOrdens)
                    .ThenInclude(d => d.IdProductoNavigation)
                .Include(o => o.DetalleOrdens)
                    .ThenInclude(d => d.IndicacionesDetalles)
                .Where(o => o.IdEstado == 1 || o.IdEstado == 2)
                .OrderBy(o => o.FechaHora)
                .ToListAsync();

            return View(ordenes);
        }

        // POST: Avanzar el estado de la orden (1 -> 2 En Preparación, 2 -> 3 Lista)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarEstado(long idOrden, short nuevoEstado)
        {
            if (nuevoEstado != 2 && nuevoEstado != 3)
            {
                TempData["Error"] = "Estado de cocina no válido.";
                return RedirectToAction(nameof(Index));
            }

            var orden = await _context.Ordenes.FindAsync(idOrden);
            if (orden != null && (orden.IdEstado == 1 || orden.IdEstado == 2))
            {
                orden.IdEstado = nuevoEstado;
                await _context.SaveChangesAsync();

                TempData["Exito"] = nuevoEstado == 2
                    ? $"Orden #{idOrden} marcada En Preparación."
                    : $"¡Orden #{idOrden} lista para servir / cobrar!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}