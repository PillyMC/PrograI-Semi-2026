using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BumburysRestaurant.Models;

namespace BumburysRestaurant.Controllers
{
    [Authorize(Roles = "Administrador,Recepcion")]
    public class ProductosController : Controller
    {
        private readonly BumburysRestaurantDbContext _context;

        public ProductosController(BumburysRestaurantDbContext context)
        {
            _context = context;
        }

        // 1. LEER Y BUSCAR
        public async Task<IActionResult> Index(string? buscar)
        {
            var query = _context.Productos
                .Include(p => p.IdCategoriaNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                string termino = buscar.Trim().ToLower();
                query = query.Where(p => p.NombreProducto.ToLower().Contains(termino) ||
                                        (p.Descripcion != null && p.Descripcion.ToLower().Contains(termino)) ||
                                        (p.IdCategoriaNavigation != null && p.IdCategoriaNavigation.NombreCategoria.ToLower().Contains(termino)));
            }

            ViewBag.BuscarActual = buscar;
            return View(await query.OrderBy(p => p.IdCategoria).ThenBy(p => p.NombreProducto).ToListAsync());
        }

        // 2. CREAR - GET
        public async Task<IActionResult> Crear()
        {
            ViewBag.Categorias = new SelectList(await _context.Categorias.Where(c => c.Activa).ToListAsync(), "IdCategoria", "NombreCategoria");
            return View(new Producto { Activo = true, Disponible = true });
        }

        // 2. CREAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear([Bind("NombreProducto,Descripcion,PrecioActual,IdCategoria,Disponible,ImagenProducto")] Producto producto)
        {
            // Ignorar validación de la propiedad de navegación para evitar falso negativo en ModelState
            ModelState.Remove(nameof(Producto.IdCategoriaNavigation));

            if (string.IsNullOrWhiteSpace(producto.NombreProducto))
            {
                ModelState.AddModelError("NombreProducto", "El nombre del producto es obligatorio.");
            }
            else
            {
                producto.NombreProducto = producto.NombreProducto.Trim();
                bool duplicado = await _context.Productos
                    .AnyAsync(p => p.NombreProducto.ToLower() == producto.NombreProducto.ToLower());
                if (duplicado)
                {
                    ModelState.AddModelError("NombreProducto", "Ya existe un producto registrado con ese nombre.");
                }
            }

            if (producto.PrecioActual <= 0 || producto.PrecioActual > 10000)
            {
                ModelState.AddModelError("PrecioActual", "El precio del producto debe ser mayor a $0.00 y menor a $10,000.");
            }

            if (producto.IdCategoria <= 0 || !await _context.Categorias.AnyAsync(c => c.IdCategoria == producto.IdCategoria))
            {
                ModelState.AddModelError("IdCategoria", "Debe seleccionar una categoría válida.");
            }

            if (ModelState.IsValid)
            {
                producto.Activo = true;
                producto.Descripcion = string.IsNullOrWhiteSpace(producto.Descripcion) ? null : producto.Descripcion.Trim();
                producto.ImagenProducto = string.IsNullOrWhiteSpace(producto.ImagenProducto) ? null : producto.ImagenProducto.Trim();

                _context.Add(producto);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"¡Producto '{producto.NombreProducto}' registrado correctamente!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categorias = new SelectList(await _context.Categorias.Where(c => c.Activa).ToListAsync(), "IdCategoria", "NombreCategoria", producto.IdCategoria);
            return View(producto);
        }

        // 3. EDITAR - GET
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null) return NotFound();

            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            ViewBag.Categorias = new SelectList(await _context.Categorias.ToListAsync(), "IdCategoria", "NombreCategoria", producto.IdCategoria);
            return View(producto);
        }

        // 3. EDITAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("IdProducto,NombreProducto,Descripcion,PrecioActual,IdCategoria,Disponible,Activo,ImagenProducto")] Producto producto)
        {
            if (id != producto.IdProducto) return NotFound();

            // Ignorar validación de la propiedad de navegación para evitar bloqueo silencioso
            ModelState.Remove(nameof(Producto.IdCategoriaNavigation));

            var productoDb = await _context.Productos.FindAsync(id);
            if (productoDb == null) return NotFound();

            if (string.IsNullOrWhiteSpace(producto.NombreProducto))
            {
                ModelState.AddModelError("NombreProducto", "El nombre del producto es obligatorio.");
            }
            else
            {
                producto.NombreProducto = producto.NombreProducto.Trim();
                bool duplicado = await _context.Productos
                    .AnyAsync(p => p.NombreProducto.ToLower() == producto.NombreProducto.ToLower() && p.IdProducto != id);
                if (duplicado)
                {
                    ModelState.AddModelError("NombreProducto", "Ya existe otro producto con ese nombre.");
                }
            }

            if (producto.PrecioActual <= 0 || producto.PrecioActual > 10000)
            {
                ModelState.AddModelError("PrecioActual", "El precio del producto debe ser mayor a $0.00.");
            }

            if (producto.IdCategoria <= 0 || !await _context.Categorias.AnyAsync(c => c.IdCategoria == producto.IdCategoria))
            {
                ModelState.AddModelError("IdCategoria", "Debe seleccionar una categoría válida.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    productoDb.NombreProducto = producto.NombreProducto;
                    productoDb.Descripcion = string.IsNullOrWhiteSpace(producto.Descripcion) ? null : producto.Descripcion.Trim();
                    productoDb.PrecioActual = producto.PrecioActual;
                    productoDb.IdCategoria = producto.IdCategoria;
                    productoDb.Disponible = producto.Disponible;
                    productoDb.Activo = producto.Activo;
                    productoDb.ImagenProducto = string.IsNullOrWhiteSpace(producto.ImagenProducto) ? productoDb.ImagenProducto : producto.ImagenProducto.Trim();

                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"¡Producto '{productoDb.NombreProducto}' actualizado correctamente!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Productos.AnyAsync(e => e.IdProducto == producto.IdProducto))
                        return NotFound();
                    throw;
                }
            }

            ViewBag.Categorias = new SelectList(await _context.Categorias.ToListAsync(), "IdCategoria", "NombreCategoria", producto.IdCategoria);
            return View(producto);
        }

        // 4. ELIMINAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
            {
                TempData["Error"] = "El producto no existe.";
                return RedirectToAction(nameof(Index));
            }

            bool tienePedidos = await _context.DetalleOrdens.AnyAsync(d => d.IdProducto == id);
            if (tienePedidos)
            {
                // En un restaurante real no se borra un producto con historial de ventas; se desactiva
                producto.Activo = false;
                producto.Disponible = false;
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"El producto '{producto.NombreProducto}' tiene historial de ventas, por lo que fue desactivado del menú en lugar de eliminarse.";
                return RedirectToAction(nameof(Index));
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            TempData["Exito"] = $"¡Producto '{producto.NombreProducto}' eliminado correctamente!";
            return RedirectToAction(nameof(Index));
        }
    }
}