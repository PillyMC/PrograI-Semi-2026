using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BumburysRestaurant.Models;

namespace BumburysRestaurant.Controllers
{
    [Authorize(Roles = "Administrador,Recepcion,Cajero")]
    public class ReportesController : Controller
    {
        private readonly BumburysRestaurantDbContext _context;

        public ReportesController(BumburysRestaurantDbContext context)
        {
            _context = context;
        }

        // CENTRO DE REPORTES (MENÚ DE LOS 10 REPORTES)
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProductos = await _context.Productos.CountAsync();
            ViewBag.TotalUsuarios = await _context.Usuarios.CountAsync();
            ViewBag.TotalClientes = await _context.Clientes.CountAsync();
            ViewBag.TotalMesas = await _context.Mesas.CountAsync();
            ViewBag.TotalVentas = await _context.PagosVentas.SumAsync(p => (decimal?)p.MontoAplicado) ?? 0m;
            ViewBag.TotalOrdenes = await _context.Ordenes.CountAsync();
            return View();
        }

        // ============================================================
        // REPORTES BÁSICOS (1 AL 4)
        // ============================================================

        // REPORTE 1 (BÁSICO): Catálogo de Productos y Precios
        [Authorize(Roles = "Administrador,Recepcion")]
        public async Task<IActionResult> CatalogoProductos(int? idCategoria, string? estado)
        {
            var query = _context.Productos
                .Include(p => p.IdCategoriaNavigation)
                .AsQueryable();

            if (idCategoria.HasValue && idCategoria.Value > 0)
                query = query.Where(p => p.IdCategoria == idCategoria.Value);

            if (estado == "disponible")
                query = query.Where(p => p.Activo && p.Disponible);
            else if (estado == "agotado")
                query = query.Where(p => !p.Disponible || !p.Activo);

            var productos = await query
                .OrderBy(p => p.IdCategoriaNavigation.NombreCategoria)
                .ThenBy(p => p.NombreProducto)
                .ToListAsync();

            ViewBag.Categorias = await _context.Categorias.OrderBy(c => c.NombreCategoria).ToListAsync();
            ViewBag.CategoriaActual = idCategoria;
            ViewBag.EstadoActual = estado;
            ViewBag.PrecioPromedio = productos.Any() ? productos.Average(p => p.PrecioActual) : 0m;

            return View(productos);
        }

        // REPORTE 2 (BÁSICO): Directorio de Personal y Roles
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DirectorioPersonal(short? idRol, bool? soloActivos)
        {
            var query = _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .AsQueryable();

            if (idRol.HasValue && idRol.Value > 0)
                query = query.Where(u => u.IdRol == idRol.Value);

            if (soloActivos == true)
                query = query.Where(u => u.Activo);

            var usuarios = await query.OrderBy(u => u.IdRol).ThenBy(u => u.NombreCompleto).ToListAsync();

            ViewBag.Roles = await _context.Roles.OrderBy(r => r.NombreRol).ToListAsync();
            ViewBag.RolActual = idRol;
            ViewBag.SoloActivos = soloActivos;

            return View(usuarios);
        }

        // REPORTE 3 (BÁSICO): Directorio de Clientes y Direcciones
        [Authorize(Roles = "Administrador,Recepcion")]
        public async Task<IActionResult> DirectorioClientes(string? buscar)
        {
            var query = _context.Clientes
                .Include(c => c.DireccionClientes)
                .Include(c => c.Ordenes)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                string termino = buscar.Trim().ToLower();
                query = query.Where(c => c.NombreCliente.ToLower().Contains(termino) ||
                                        c.Telefono.Contains(termino));
            }

            var clientes = await query.OrderBy(c => c.NombreCliente).ToListAsync();
            ViewBag.BuscarActual = buscar;

            return View(clientes);
        }

        // REPORTE 4 (BÁSICO): Capacidad y Estado de Mesas del Salón
        [Authorize(Roles = "Administrador,Recepcion")]
        public async Task<IActionResult> EstadoMesas(string? estadoMesa)
        {
            var query = _context.Mesas
                .Include(m => m.Ordenes)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(estadoMesa))
                query = query.Where(m => m.EstadoMesa == estadoMesa);

            var mesas = await query.OrderBy(m => m.IdMesa).ToListAsync();
            ViewBag.EstadoActual = estadoMesa;
            ViewBag.CapacidadTotal = mesas.Sum(m => m.Capacidad);

            return View(mesas);
        }

        // ============================================================
        // REPORTES AVANZADOS (5 AL 10)
        // ============================================================

        // REPORTE 5 (AVANZADO): Historial Detallado de Ventas
        [Authorize(Roles = "Administrador,Cajero")]
        public async Task<IActionResult> HistorialVentas(string? buscar)
        {
            var query = _context.PagosVentas
                .Include(p => p.IdMetodoPagoNavigation)
                .Include(p => p.IdOrdenNavigation)
                    .ThenInclude(o => o!.IdTipoEntregaNavigation)
                .Include(p => p.IdOrdenNavigation)
                    .ThenInclude(o => o!.IdUsuarioNavigation)
                .Include(p => p.IdOrdenNavigation)
                    .ThenInclude(o => o!.DetalleOrdens)
                        .ThenInclude(d => d.IdProductoNavigation)
                .AsQueryable();

            if (!string.IsNullOrEmpty(buscar))
            {
                query = query.Where(p => p.IdOrden.ToString().Contains(buscar) ||
                                        (p.ReferenciaPago != null && p.ReferenciaPago.Contains(buscar)) ||
                                        (p.IdOrdenNavigation != null && p.IdOrdenNavigation.IdUsuarioNavigation != null &&
                                         p.IdOrdenNavigation.IdUsuarioNavigation.NombreCompleto.Contains(buscar)));
            }

            var ventas = await query.OrderByDescending(p => p.FechaHoraPago).ToListAsync();

            ViewBag.TotalIngresos = ventas.Sum(v => v.MontoAplicado);
            ViewBag.TotalEfectivo = ventas.Where(v => v.IdMetodoPago == 1).Sum(v => v.MontoAplicado);
            ViewBag.TotalTarjeta = ventas.Where(v => v.IdMetodoPago == 2).Sum(v => v.MontoAplicado);
            ViewBag.BuscarActual = buscar;

            return View(ventas);
        }

        // REPORTE 6 (AVANZADO): Historial General de Pedidos
        [Authorize(Roles = "Administrador,Recepcion")]
        public async Task<IActionResult> HistorialOrdenes(string? buscar, short? idEstado)
        {
            var query = _context.Ordenes
                .Include(o => o.IdTipoEntregaNavigation)
                .Include(o => o.IdEstadoNavigation)
                .Include(o => o.IdUsuarioNavigation)
                .Include(o => o.DetalleOrdens)
                    .ThenInclude(d => d.IdProductoNavigation)
                .AsQueryable();

            if (!string.IsNullOrEmpty(buscar))
            {
                query = query.Where(o => o.IdOrden.ToString().Contains(buscar) ||
                                        (o.ObservacionGeneral != null && o.ObservacionGeneral.Contains(buscar)) ||
                                        (o.IdUsuarioNavigation != null && o.IdUsuarioNavigation.NombreCompleto.Contains(buscar)));
            }

            if (idEstado.HasValue && idEstado.Value > 0)
            {
                query = query.Where(o => o.IdEstado == idEstado.Value);
            }

            var ordenes = await query.OrderByDescending(o => o.FechaHora).ToListAsync();

            ViewBag.BuscarActual = buscar;
            ViewBag.EstadoActual = idEstado;
            ViewBag.TotalOrdenes = ordenes.Count;
            ViewBag.Pendientes = ordenes.Count(o => o.IdEstado == 1 || o.IdEstado == 2);
            ViewBag.Completadas = ordenes.Count(o => o.IdEstado == 4);

            return View(ordenes);
        }

        // REPORTE 7 (AVANZADO): Ventas Consolidadas por Método de Pago y Fechas
        [Authorize(Roles = "Administrador,Cajero")]
        public async Task<IActionResult> VentasPorMetodoPago(DateTime? fechaInicio, DateTime? fechaFin)
        {
            DateTime inicio = fechaInicio?.Date ?? DateTime.Today.AddDays(-30);
            DateTime fin = (fechaFin?.Date ?? DateTime.Today).AddDays(1).AddTicks(-1);

            var pagos = await _context.PagosVentas
                .Include(p => p.IdMetodoPagoNavigation)
                .Include(p => p.IdOrdenNavigation)
                .Where(p => p.FechaHoraPago >= inicio && p.FechaHoraPago <= fin)
                .ToListAsync();

            decimal totalGeneral = pagos.Sum(p => p.MontoAplicado);

            var resumen = pagos
                .GroupBy(p => new { p.IdMetodoPago, p.IdMetodoPagoNavigation.NombreMetodo })
                .Select(g => new MetodoPagoResumenViewModel
                {
                    MetodoPago = g.Key.NombreMetodo,
                    CantidadTransacciones = g.Count(),
                    TotalRecaudado = g.Sum(x => x.MontoAplicado),
                    TicketPromedio = g.Average(x => x.MontoAplicado),
                    PorcentajeParticipacion = totalGeneral > 0 ? Math.Round((g.Sum(x => x.MontoAplicado) / totalGeneral) * 100, 1) : 0
                })
                .OrderByDescending(r => r.TotalRecaudado)
                .ToList();

            ViewBag.FechaInicio = inicio.ToString("yyyy-MM-dd");
            ViewBag.FechaFin = (fechaFin?.Date ?? DateTime.Today).ToString("yyyy-MM-dd");
            ViewBag.TotalGeneral = totalGeneral;
            ViewBag.TotalTransacciones = pagos.Count;

            return View(resumen);
        }

        // REPORTE 8 (AVANZADO): Ranking de Productos Más Vendidos
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ProductosMasVendidos(DateTime? fechaInicio, DateTime? fechaFin, int? idCategoria)
        {
            DateTime inicio = fechaInicio?.Date ?? DateTime.Today.AddDays(-30);
            DateTime fin = (fechaFin?.Date ?? DateTime.Today).AddDays(1).AddTicks(-1);

            var detallesQuery = _context.DetalleOrdens
                .Include(d => d.IdOrdenNavigation)
                .Include(d => d.IdProductoNavigation)
                    .ThenInclude(p => p.IdCategoriaNavigation)
                .Where(d => d.IdOrdenNavigation.FechaHora >= inicio &&
                            d.IdOrdenNavigation.FechaHora <= fin &&
                            d.IdOrdenNavigation.IdEstado != 5); // Excluir órdenes canceladas

            if (idCategoria.HasValue && idCategoria.Value > 0)
            {
                detallesQuery = detallesQuery.Where(d => d.IdProductoNavigation.IdCategoria == idCategoria.Value);
            }

            var detalles = await detallesQuery.ToListAsync();

            var ranking = detalles
                .GroupBy(d => new
                {
                    d.IdProducto,
                    d.IdProductoNavigation.NombreProducto,
                    Categoria = d.IdProductoNavigation.IdCategoriaNavigation.NombreCategoria
                })
                .Select(g => new ProductoRankingViewModel
                {
                    NombreProducto = g.Key.NombreProducto,
                    Categoria = g.Key.Categoria,
                    UnidadesVendidas = g.Sum(x => x.Cantidad),
                    VecesOrdenado = g.Select(x => x.IdOrden).Distinct().Count(),
                    IngresosGenerados = g.Sum(x => x.Cantidad * x.PrecioUnitario)
                })
                .OrderByDescending(r => r.UnidadesVendidas)
                .ThenByDescending(r => r.IngresosGenerados)
                .ToList();

            ViewBag.Categorias = await _context.Categorias.OrderBy(c => c.NombreCategoria).ToListAsync();
            ViewBag.CategoriaActual = idCategoria;
            ViewBag.FechaInicio = inicio.ToString("yyyy-MM-dd");
            ViewBag.FechaFin = (fechaFin?.Date ?? DateTime.Today).ToString("yyyy-MM-dd");
            ViewBag.TotalUnidades = ranking.Sum(r => r.UnidadesVendidas);
            ViewBag.TotalIngresos = ranking.Sum(r => r.IngresosGenerados);

            return View(ranking);
        }

        // REPORTE 9 (AVANZADO): Rendimiento y Ventas por Personal (Meseros / Cajeros)
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> RendimientoPersonal(DateTime? fechaInicio, DateTime? fechaFin)
        {
            DateTime inicio = fechaInicio?.Date ?? DateTime.Today.AddDays(-30);
            DateTime fin = (fechaFin?.Date ?? DateTime.Today).AddDays(1).AddTicks(-1);

            var ordenes = await _context.Ordenes
                .Include(o => o.IdUsuarioNavigation)
                    .ThenInclude(u => u.IdRolNavigation)
                .Include(o => o.DetalleOrdens)
                .Include(o => o.PagosVenta)
                .Where(o => o.FechaHora >= inicio && o.FechaHora <= fin)
                .ToListAsync();

            var rendimiento = ordenes
                .GroupBy(o => new
                {
                    o.IdUsuario,
                    o.IdUsuarioNavigation.NombreCompleto,
                    Rol = o.IdUsuarioNavigation.IdRolNavigation.NombreRol
                })
                .Select(g => new RendimientoUsuarioViewModel
                {
                    NombreCompleto = g.Key.NombreCompleto,
                    Rol = g.Key.Rol,
                    OrdenesAtendidas = g.Count(x => x.IdEstado != 5),
                    OrdenesCobradas = g.Count(x => x.IdEstado == 4),
                    OrdenesCanceladas = g.Count(x => x.IdEstado == 5),
                    TotalFacturado = g.Where(x => x.IdEstado == 4)
                                      .Sum(x => x.DetalleOrdens.Sum(d => d.Cantidad * d.PrecioUnitario))
                })
                .OrderByDescending(r => r.TotalFacturado)
                .ToList();

            ViewBag.FechaInicio = inicio.ToString("yyyy-MM-dd");
            ViewBag.FechaFin = (fechaFin?.Date ?? DateTime.Today).ToString("yyyy-MM-dd");
            ViewBag.TotalFacturadoEquipo = rendimiento.Sum(r => r.TotalFacturado);

            return View(rendimiento);
        }

        // REPORTE 10 (AVANZADO): Análisis Operativo por Tipo de Entrega y Cancelaciones
        [Authorize(Roles = "Administrador,Recepcion")]
        public async Task<IActionResult> AnalisisTiposEntrega(DateTime? fechaInicio, DateTime? fechaFin)
        {
            DateTime inicio = fechaInicio?.Date ?? DateTime.Today.AddDays(-30);
            DateTime fin = (fechaFin?.Date ?? DateTime.Today).AddDays(1).AddTicks(-1);

            var ordenes = await _context.Ordenes
                .Include(o => o.IdTipoEntregaNavigation)
                .Include(o => o.DetalleOrdens)
                .Where(o => o.FechaHora >= inicio && o.FechaHora <= fin)
                .ToListAsync();

            int totalOrdenes = ordenes.Count;

            var analisis = ordenes
                .GroupBy(o => new { o.IdTipoEntrega, o.IdTipoEntregaNavigation.NombreTipo })
                .Select(g => new TipoEntregaAnalisisViewModel
                {
                    TipoEntrega = g.Key.NombreTipo,
                    TotalPedidos = g.Count(),
                    Completados = g.Count(x => x.IdEstado == 4),
                    EnProceso = g.Count(x => x.IdEstado == 1 || x.IdEstado == 2 || x.IdEstado == 3),
                    Cancelados = g.Count(x => x.IdEstado == 5),
                    IngresosTotales = g.Where(x => x.IdEstado != 5)
                                       .Sum(x => x.DetalleOrdens.Sum(d => d.Cantidad * d.PrecioUnitario)),
                    PorcentajeDemanda = totalOrdenes > 0 ? Math.Round((decimal)g.Count() / totalOrdenes * 100, 1) : 0
                })
                .OrderByDescending(a => a.TotalPedidos)
                .ToList();

            ViewBag.FechaInicio = inicio.ToString("yyyy-MM-dd");
            ViewBag.FechaFin = (fechaFin?.Date ?? DateTime.Today).ToString("yyyy-MM-dd");
            ViewBag.TotalOrdenesPeriodo = totalOrdenes;
            ViewBag.TotalCanceladas = ordenes.Count(o => o.IdEstado == 5);

            return View(analisis);
        }

        // CANCELAR ORDEN (Administrador y Recepción)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Recepcion")]
        public async Task<IActionResult> CancelarOrden(long idOrden)
        {
            var orden = await _context.Ordenes.FindAsync(idOrden);
            if (orden != null && orden.IdEstado != 4)
            {
                orden.IdEstado = 5;
                if (orden.IdMesa.HasValue)
                {
                    var mesa = await _context.Mesas.FindAsync(orden.IdMesa.Value);
                    if (mesa != null) mesa.EstadoMesa = "Disponible";
                }
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"La Orden #{idOrden} ha sido cancelada.";
            }
            return RedirectToAction(nameof(HistorialOrdenes));
        }
    }

    // ViewModels de apoyo para reportes avanzados
    public class MetodoPagoResumenViewModel
    {
        public string MetodoPago { get; set; } = string.Empty;
        public int CantidadTransacciones { get; set; }
        public decimal TotalRecaudado { get; set; }
        public decimal TicketPromedio { get; set; }
        public decimal PorcentajeParticipacion { get; set; }
    }

    public class ProductoRankingViewModel
    {
        public string NombreProducto { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public int UnidadesVendidas { get; set; }
        public int VecesOrdenado { get; set; }
        public decimal IngresosGenerados { get; set; }
    }

    public class RendimientoUsuarioViewModel
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public int OrdenesAtendidas { get; set; }
        public int OrdenesCobradas { get; set; }
        public int OrdenesCanceladas { get; set; }
        public decimal TotalFacturado { get; set; }
    }

    public class TipoEntregaAnalisisViewModel
    {
        public string TipoEntrega { get; set; } = string.Empty;
        public int TotalPedidos { get; set; }
        public int Completados { get; set; }
        public int EnProceso { get; set; }
        public int Cancelados { get; set; }
        public decimal IngresosTotales { get; set; }
        public decimal PorcentajeDemanda { get; set; }
    }
}