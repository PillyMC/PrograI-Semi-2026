using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BumburysRestaurant.Models;

namespace BumburysRestaurant.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly BumburysRestaurantDbContext _context;

        public HomeController(BumburysRestaurantDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Redirección inteligente si un rol operativo entra a la ruta raíz
            if (!User.IsInRole("Administrador"))
            {
                if (User.IsInRole("Recepcion")) return RedirectToAction("PanelRecepcion", "Recepcion");
                if (User.IsInRole("Mesero")) return RedirectToAction("PanelMesero", "Recepcion");
                if (User.IsInRole("Cajero")) return RedirectToAction("PanelCaja", "Pagos");
                if (User.IsInRole("Cocina")) return RedirectToAction("Index", "Cocina");
            }

            // Indicadores principales
            ViewBag.OrdenesPendientes = await _context.Ordenes
                .CountAsync(o => o.IdEstado == 1 || o.IdEstado == 2 || o.IdEstado == 3);

            ViewBag.VentasTotalesDia = await _context.PagosVentas
                .SumAsync(p => (decimal?)p.MontoAplicado) ?? 0m;

            ViewBag.VentasHoy = await _context.PagosVentas
                .Where(p => p.FechaHoraPago.Date == DateTime.Today)
                .SumAsync(p => (decimal?)p.MontoAplicado) ?? 0m;

            ViewBag.TotalProductos = await _context.Productos.CountAsync(p => p.Activo);
            ViewBag.TotalCategorias = await _context.Categorias.CountAsync(c => c.Activa);
            ViewBag.MesasDisponibles = await _context.Mesas.CountAsync(m => m.EstadoMesa == "Disponible");
            ViewBag.TotalMesas = await _context.Mesas.CountAsync();
            ViewBag.TotalClientes = await _context.Clientes.CountAsync();

            // Últimas 5 órdenes para monitoreo rápido
            var ultimasOrdenes = await _context.Ordenes
                .Include(o => o.IdEstadoNavigation)
                .Include(o => o.IdMesaNavigation)
                .Include(o => o.IdTipoEntregaNavigation)
                .Include(o => o.DetalleOrdens)
                .OrderByDescending(o => o.FechaHora)
                .Take(5)
                .ToListAsync();

            return View(ultimasOrdenes);
        }
    }
}