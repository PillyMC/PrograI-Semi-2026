using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BumburysRestaurant.Models;

namespace BumburysRestaurant.Controllers
{
    [Authorize(Roles = "Administrador,Recepcion")]
    public class ClientesController : Controller
    {
        private readonly BumburysRestaurantDbContext _context;

        public ClientesController(BumburysRestaurantDbContext context)
        {
            _context = context;
        }

        // 1. LEER Y BUSCAR (Une 3 tablas: Clientes + DireccionClientes + Ordenes)
        public async Task<IActionResult> Index(string? buscar)
        {
            var query = _context.Clientes
                .Include(c => c.DireccionClientes)
                .Include(c => c.Ordenes)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                string termino = buscar.Trim().ToLower();
                query = query.Where(c => c.NombreCliente.ToLower().Contains(termino) ||
                                        c.Telefono.ToLower().Contains(termino) ||
                                        c.DireccionClientes.Any(d => d.Direccion.ToLower().Contains(termino)));
            }

            ViewBag.BuscarActual = buscar;
            return View(await query.OrderByDescending(c => c.IdCliente).ToListAsync());
        }

        // 2. CREAR - GET
        public IActionResult Crear()
        {
            return View(new ClienteCrearViewModel());
        }

        // 2. CREAR - POST (Guarda Cliente y su Dirección inicial en una transacción)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ClienteCrearViewModel modelo)
        {
            if (!string.IsNullOrWhiteSpace(modelo.Telefono))
            {
                modelo.Telefono = modelo.Telefono.Trim();
                bool telefonoExiste = await _context.Clientes
                    .AnyAsync(c => c.Telefono == modelo.Telefono);

                if (telefonoExiste)
                {
                    ModelState.AddModelError("Telefono", "Ya existe un cliente registrado con este número de teléfono.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var cliente = new Cliente
                {
                    NombreCliente = modelo.NombreCliente.Trim(),
                    Telefono = modelo.Telefono.Trim()
                };

                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                if (!string.IsNullOrWhiteSpace(modelo.Direccion))
                {
                    var direccion = new DireccionCliente
                    {
                        IdCliente = cliente.IdCliente,
                        Direccion = modelo.Direccion.Trim(),
                        Referencia = string.IsNullOrWhiteSpace(modelo.Referencia) ? null : modelo.Referencia.Trim(),
                        Activa = true
                    };
                    _context.DireccionClientes.Add(direccion);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
                TempData["Exito"] = $"¡Cliente '{cliente.NombreCliente}' registrado correctamente!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", "Ocurrió un error al guardar el cliente: " + ex.Message);
                return View(modelo);
            }
        }

        // 3. EDITAR - GET (Carga datos del cliente y todas sus direcciones asociadas)
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes
                .Include(c => c.DireccionClientes)
                .Include(c => c.Ordenes)
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // 3. EDITAR - POST (Actualiza datos principales del cliente)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("IdCliente,NombreCliente,Telefono")] Cliente cliente)
        {
            if (id != cliente.IdCliente) return NotFound();

            if (string.IsNullOrWhiteSpace(cliente.NombreCliente))
            {
                ModelState.AddModelError("NombreCliente", "El nombre del cliente es obligatorio.");
            }
            else
            {
                cliente.NombreCliente = cliente.NombreCliente.Trim();
            }

            if (string.IsNullOrWhiteSpace(cliente.Telefono))
            {
                ModelState.AddModelError("Telefono", "El teléfono es obligatorio.");
            }
            else
            {
                cliente.Telefono = cliente.Telefono.Trim();
                bool duplicado = await _context.Clientes
                    .AnyAsync(c => c.Telefono == cliente.Telefono && c.IdCliente != id);

                if (duplicado)
                {
                    ModelState.AddModelError("Telefono", "Otro cliente ya tiene registrado este número de teléfono.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Update(cliente);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"¡Datos de '{cliente.NombreCliente}' actualizados correctamente!";
                return RedirectToAction(nameof(Editar), new { id = cliente.IdCliente });
            }

            var clienteConDirecciones = await _context.Clientes
                .Include(c => c.DireccionClientes)
                .Include(c => c.Ordenes)
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (clienteConDirecciones != null)
            {
                clienteConDirecciones.NombreCliente = cliente.NombreCliente;
                clienteConDirecciones.Telefono = cliente.Telefono;
                return View(clienteConDirecciones);
            }

            return View(cliente);
        }

        // ACCIÓN ANIDADA 1: Agregar nueva dirección a un cliente existente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgregarDireccion(int idCliente, string direccion, string? referencia)
        {
            if (string.IsNullOrWhiteSpace(direccion))
            {
                TempData["Error"] = "Debe escribir una dirección válida para agregarla.";
                return RedirectToAction(nameof(Editar), new { id = idCliente });
            }

            var clienteExiste = await _context.Clientes.AnyAsync(c => c.IdCliente == idCliente);
            if (!clienteExiste) return NotFound();

            var nuevaDir = new DireccionCliente
            {
                IdCliente = idCliente,
                Direccion = direccion.Trim(),
                Referencia = string.IsNullOrWhiteSpace(referencia) ? null : referencia.Trim(),
                Activa = true
            };

            _context.DireccionClientes.Add(nuevaDir);
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Nueva dirección agregada al perfil del cliente.";
            return RedirectToAction(nameof(Editar), new { id = idCliente });
        }

        // ACCIÓN ANIDADA 2: Activar o desactivar una dirección
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstadoDireccion(int idDireccion, int idCliente)
        {
            var dir = await _context.DireccionClientes.FindAsync(idDireccion);
            if (dir != null && dir.IdCliente == idCliente)
            {
                dir.Activa = !dir.Activa;
                await _context.SaveChangesAsync();
                TempData["Exito"] = dir.Activa ? "Dirección activada." : "Dirección marcada como inactiva.";
            }
            return RedirectToAction(nameof(Editar), new { id = idCliente });
        }

        // ACCIÓN ANIDADA 3: Eliminar dirección (solo si no tiene órdenes asociadas)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarDireccion(int idDireccion, int idCliente)
        {
            var dir = await _context.DireccionClientes.FindAsync(idDireccion);
            if (dir != null && dir.IdCliente == idCliente)
            {
                bool usadaEnOrdenes = await _context.Ordenes.AnyAsync(o => o.IdDireccion == idDireccion);
                if (usadaEnOrdenes)
                {
                    TempData["Error"] = "No se puede eliminar esta dirección porque ya se usó en pedidos anteriores. Puedes desactivarla.";
                    return RedirectToAction(nameof(Editar), new { id = idCliente });
                }

                _context.DireccionClientes.Remove(dir);
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Dirección eliminada correctamente.";
            }
            return RedirectToAction(nameof(Editar), new { id = idCliente });
        }

        // 4. ELIMINAR CLIENTE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var cliente = await _context.Clientes
                .Include(c => c.DireccionClientes)
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
            {
                TempData["Error"] = "El cliente no existe.";
                return RedirectToAction(nameof(Index));
            }

            bool tieneOrdenes = await _context.Ordenes.AnyAsync(o => o.IdCliente == id);
            if (tieneOrdenes)
            {
                TempData["Error"] = $"No se puede eliminar a '{cliente.NombreCliente}' porque tiene historial de pedidos en el restaurante.";
                return RedirectToAction(nameof(Index));
            }

            if (cliente.DireccionClientes.Any())
            {
                _context.DireccionClientes.RemoveRange(cliente.DireccionClientes);
            }

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            TempData["Exito"] = $"¡Cliente '{cliente.NombreCliente}' eliminado correctamente!";
            return RedirectToAction(nameof(Index));
        }
    }

    public class ClienteCrearViewModel
    {
        [Required(ErrorMessage = "El nombre completo del cliente es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        public string NombreCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de teléfono es obligatorio.")]
        [StringLength(20, MinimumLength = 7, ErrorMessage = "Ingrese un teléfono válido (7 a 20 caracteres).")]
        public string Telefono { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "La dirección no puede exceder los 255 caracteres.")]
        public string? Direccion { get; set; }

        [StringLength(255, ErrorMessage = "La referencia no puede exceder los 255 caracteres.")]
        public string? Referencia { get; set; }
    }
}