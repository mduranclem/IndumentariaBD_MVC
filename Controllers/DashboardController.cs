using IndumentariaBD_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Security.Claims;
using System;

namespace IndumentariaBD_MVC.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IndumentariaContext _contexto;
        public DashboardController(IndumentariaContext context)
        {
            _contexto = context;
        }

        public async Task<IActionResult> Index(int? idSucursal, string periodo = "anual")
        {
            DateTime fechaBase = DateTime.Now;
            int anioActual = fechaBase.Year;

            ViewBag.PeriodoSeleccionado = periodo;

            // 1. Cargas Generales (Nivel 1 y 2)
            // 🛑 CORRECCIÓN: Pasamos el filtro al cálculo de KPIs
            await CargarIndicadoresNivel1(fechaBase, periodo);

            // 🛑 CORRECCIÓN: Pasamos el filtro a la tabla de sucursales
            ViewBag.VentasPorSucursal = await CargarVentasPorSucursal(fechaBase, periodo);

            // 🛑 CORRECCIÓN: Pasamos el filtro al gráfico circular
            ViewBag.DistribucionPrendas = await ObtenerDistribucionPrendas(fechaBase, periodo);

            // Si el gráfico de objetivos estuviera activo, también pasaríamos el filtro aquí.
            // ViewBag.CumplimientoObjetivos = await ObtenerCumplimientoObjetivos(); 

            // 2. Lógica del Drill Down (Nivel 3)
            if (idSucursal.HasValue)
            {
                var sucursal = await _contexto.Sucursales.FindAsync(idSucursal.Value);
                ViewBag.NombreSucursalSeleccionada = sucursal?.Nombre ?? "Desconocida";
                ViewBag.MostrarDetalle = true;
            }
            else
            {
                ViewBag.MostrarDetalle = false;
            }

            // Datos de sesión
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var usuario = await _contexto.Usuarios.FindAsync(Convert.ToInt32(usuarioId));
            ViewBag.UsuarioRol = usuario?.Rol;
            ViewBag.PeriodoActual = $"Período seleccionado: {periodo.ToUpper()} ({anioActual})";

            return View();
        }

        // ----------------------------------------------------
        // FUNCIONES DE CARGA DE DATOS
        // ----------------------------------------------------

        /// <summary>
        /// FUNCIÓN PARA CARGAR LOS INDICADORES DEL NIVEL 1 con EF Core (Ventas, Margen, Ticket).
        /// Ahora acepta periodo y fechaBase para el filtrado dinámico.
        /// </summary>
        /// <summary>
        /// FUNCIÓN PARA CARGAR LOS INDICADORES DEL NIVEL 1 con EF Core.
        /// Ahora calcula el Ticket Promedio como (Ventas Totales / Unidades Vendidas).
        /// </summary>
        private async Task CargarIndicadoresNivel1(DateTime fechaBase, string periodo)
        {
            IQueryable<Venta> query = _contexto.Ventas.Include(v => v.Detalles).AsQueryable();

            // Lógica de Filtro (Igual que en CargarVentasPorSucursal)
            switch (periodo.ToLower())
            {
                case "mensual":
                    DateTime inicioMes = new DateTime(fechaBase.Year, fechaBase.Month, 1);
                    query = query.Where(v => v.Fecha >= inicioMes);
                    break;
                case "diario":
                    DateTime inicioDia = fechaBase.Date;
                    query = query.Where(v => v.Fecha >= inicioDia);
                    break;
                case "anual":
                default:
                    DateTime inicioAnio = new DateTime(fechaBase.Year, 1, 1);
                    query = query.Where(v => v.Fecha >= inicioAnio);
                    break;
            }

            // No necesitamos contar transacciones, solo agregamos ventas y unidades.
            var ventas = await query
                .Select(v => new
                {
                    v.TotalBruto,
                    v.TotalCosto,
                    Unidades = v.Detalles.Sum(d => d.Cantidad)
                })
                .ToListAsync();

            // Lógica de Agregación en memoria 
            decimal ventasTotales = ventas.Sum(v => v.TotalBruto);
            decimal costoTotal = ventas.Sum(v => v.TotalCosto);
            int unidadesVendidas = ventas.Sum(v => v.Unidades);

            // CÁLCULO DE KPIS
            decimal gananciaTotal = ventasTotales - costoTotal;
            decimal margenPorcentaje = (ventasTotales > 0) ? (gananciaTotal / ventasTotales) * 100M : 0M;

            // 🛑 CORRECCIÓN CLAVE: Ticket Promedio = Ventas Totales / Unidades Vendidas 🛑
            decimal ticketPromedio = (unidadesVendidas > 0) ? ventasTotales / unidadesVendidas : 0;

            // ASIGNACIÓN A LA INTERFAZ
            ViewBag.VentasTotales = ventasTotales.ToString("C0");
            ViewBag.UnidadesVendidas = unidadesVendidas.ToString("N0");

            // El valor será ahora $4.608
            ViewBag.TicketPromedio = ticketPromedio.ToString("C0");

            ViewBag.MargenGanancia = margenPorcentaje.ToString("N1") + "%";
        }

        /// <summary>
        /// FUNCIÓN PARA CARGAR LA TABLA DE VENTAS POR SUCURSAL (NIVEL 2)
        /// Ahora filtra por periodo (diario, mensual, anual).
        /// </summary>
        private async Task<List<VentasPorSucursalViewModel>> CargarVentasPorSucursal(DateTime fechaBase, string periodo)
        {
            IQueryable<Venta> query = _contexto.Ventas.Include(v => v.Detalles).AsQueryable();

            // 🛑 CORRECCIÓN CLAVE: Declaración de días y filtro de fecha 🛑
            int diasDelPeriodo;
            DateTime inicioPeriodo;

            switch (periodo.ToLower())
            {
                case "mensual":
                    inicioPeriodo = new DateTime(fechaBase.Year, fechaBase.Month, 1);
                    TimeSpan spanMes = fechaBase.Date - inicioPeriodo.Date;
                    diasDelPeriodo = (int)spanMes.TotalDays + 1; // Días transcurridos del mes
                    break;

                case "diario":
                    inicioPeriodo = fechaBase.Date;
                    diasDelPeriodo = 1; // Un solo día
                    break;

                case "anual":
                default:
                    inicioPeriodo = new DateTime(fechaBase.Year, 1, 1);
                    TimeSpan spanAnio = fechaBase.Date - inicioPeriodo.Date;
                    diasDelPeriodo = (int)spanAnio.TotalDays + 1; // Días transcurridos del año
                    break;
            }

            // Aplicamos el filtro de fecha
            query = query.Where(v => v.Fecha >= inicioPeriodo);

            // Guardar los días calculados para la vista (para la semaforización)
            ViewBag.DiasCalculados = diasDelPeriodo;

            // 2. Ejecutar la consulta agrupada
            var ventas = await query
                .Include(v => v.Sucursal)
                .GroupBy(v => new { v.IdSucursal, v.Sucursal.Nombre })
                .Select(g => new VentasPorSucursalViewModel
                {
                    IdSucursal = g.Key.IdSucursal,
                    SucursalNombre = g.Key.Nombre,
                    VentasTotales = g.Sum(v => v.TotalBruto),
                    UnidadesVendidas = g.SelectMany(v => v.Detalles).Sum(d => d.Cantidad)
                })
                .ToListAsync();

            // 3. Lógica para incluir sucursales con 0 ventas (Left Join manual)
            var todasLasSucursales = await _contexto.Sucursales.ToListAsync();
            var resultadoFinal = new List<VentasPorSucursalViewModel>();

            foreach (var suc in todasLasSucursales)
            {
                var datosVenta = ventas.FirstOrDefault(v => v.IdSucursal == suc.IdSucursal);
                if (datosVenta != null)
                {
                    resultadoFinal.Add(datosVenta);
                }
                else
                {
                    // Agregamos la sucursal con 0 ventas
                    resultadoFinal.Add(new VentasPorSucursalViewModel
                    {
                        IdSucursal = suc.IdSucursal,
                        SucursalNombre = suc.Nombre,
                        VentasTotales = 0,
                        UnidadesVendidas = 0
                    });
                }
            }

            return resultadoFinal.OrderByDescending(x => x.VentasTotales).ToList();
        }


        /// <summary>
        /// FUNCIÓN PARA CARGAR LA DISTRIBUCIÓN DE PRENDAS (GRÁFICO CIRCULAR)
        /// Ahora filtra por periodo.
        /// </summary>
        private async Task<List<DistribucionPrendasViewModel>> ObtenerDistribucionPrendas(DateTime fechaBase, string periodo)
        {
            IQueryable<DetalleVenta> query = _contexto.DetalleVentas.Include(d => d.Venta).Include(d => d.Producto).AsQueryable();

            // Lógica de Filtro (Reutilizamos la lógica del tiempo)
            switch (periodo.ToLower())
            {
                case "mensual":
                    DateTime inicioMes = new DateTime(fechaBase.Year, fechaBase.Month, 1);
                    query = query.Where(d => d.Venta.Fecha >= inicioMes);
                    break;
                case "diario":
                    DateTime inicioDia = fechaBase.Date;
                    query = query.Where(d => d.Venta.Fecha >= inicioDia);
                    break;
                case "anual":
                default:
                    DateTime inicioAnio = new DateTime(fechaBase.Year, 1, 1);
                    query = query.Where(d => d.Venta.Fecha >= inicioAnio);
                    break;
            }

            return await query
                .GroupBy(d => d.Producto.Categoria)
                .Select(g => new DistribucionPrendasViewModel
                {
                    NombreCategoria = g.Key,
                    UnidadesVendidas = g.Sum(d => d.Cantidad)
                })
                .OrderByDescending(x => x.UnidadesVendidas)
                .ToListAsync();
        }
    }
}