using IndumentariaBD_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // Necesario para SelectList
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace IndumentariaBD_MVC.Controllers
{
    [Authorize]
    public class VentasController : Controller
    {
        private readonly IndumentariaContext _contexto;

        public VentasController(IndumentariaContext context)
        {
            _contexto = context;
        }

        // ----------------------------------------------------
        // GET: /Ventas/CargarVenta (Muestra el formulario)
        // ----------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> CargarVenta()
        {
            await CargarListasDesplegables();
            return View();
        }

        // ----------------------------------------------------
        // POST: /Ventas/CargarVenta (Guarda la venta)
        // ----------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CargarVenta(int IdSucursal, int IdVendedor, int IdCliente, int IdProducto, int Cantidad)
        {
            if (Cantidad <= 0)
            {
                ModelState.AddModelError("", "La cantidad debe ser mayor a 0.");
                await CargarListasDesplegables();
                return View();
            }

            try
            {
                // 1. Obtener el precio y costo del producto seleccionado
                var producto = await _contexto.Productos.FindAsync(IdProducto);

                if (producto == null)
                {
                    ModelState.AddModelError("", "Producto no encontrado.");
                    await CargarListasDesplegables();
                    return View();
                }

                // 2. Calcular Totales
                decimal totalBruto = producto.PrecioLista * Cantidad;
                decimal totalCosto = producto.Costo * Cantidad;

                // 3. Crear la Venta Maestra
                var nuevaVenta = new Venta
                {
                    Fecha = DateTime.Now,
                    IdSucursal = IdSucursal,
                    IdVendedor = IdVendedor,
                    IdCliente = IdCliente,
                    TotalBruto = totalBruto,
                    TotalCosto = totalCosto
                };

                _contexto.Ventas.Add(nuevaVenta);
                await _contexto.SaveChangesAsync(); // Guardamos para obtener el IdVenta

                // 4. Crear el Detalle de Venta
                var nuevoDetalle = new DetalleVenta
                {
                    IdVenta = nuevaVenta.IdVenta, // Usamos el ID generado
                    IdProducto = IdProducto,
                    Cantidad = Cantidad,
                    PrecioUnitario = producto.PrecioLista,
                    CostoUnitario = producto.Costo
                };

                _contexto.DetalleVentas.Add(nuevoDetalle);
                await _contexto.SaveChangesAsync();

                // 5. Redirigir al Dashboard con éxito
                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                // Si falla, volvemos al formulario con el error
                ModelState.AddModelError("", "Error al guardar la venta: " + ex.Message);
                await CargarListasDesplegables();
                return View();
            }
        }

        /// <summary>
        /// Carga los ViewBag para los <select> de la vista
        /// </summary>
        private async Task CargarListasDesplegables()
        {
            ViewBag.Sucursales = new SelectList(await _contexto.Sucursales.ToListAsync(), "IdSucursal", "Nombre");
            ViewBag.Vendedores = new SelectList(await _contexto.Vendedores.ToListAsync(), "IdVendedor", "Nombre");
            ViewBag.Clientes = new SelectList(await _contexto.Clientes.ToListAsync(), "IdCliente", "Nombre");
            ViewBag.Productos = new SelectList(await _contexto.Productos.ToListAsync(), "IdProducto", "Nombre");
        }
    }
}