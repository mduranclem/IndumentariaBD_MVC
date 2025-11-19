using IndumentariaBD_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IndumentariaBD_MVC.Models
{
    public static class DbInitializer
    {
        public static void Initialize(IndumentariaContext context)
        {
            // Asegura que la base de datos exista
            context.Database.EnsureCreated();

            // Si ya hay sucursales, salimos. La inicialización ya ocurrió.
            // Si la BD ya está creada y solo faltan las ventas, el profesor deberá cargarlas.
            if (context.Sucursales.Any())
            {
                return;
            }

            // --- 1. SUCURSALES ---
            var sucursales = new Sucursal[]
            {
                new Sucursal{Nombre="Centro", Provincia="Buenos Aires"},
                new Sucursal{Nombre="Norte", Provincia="Córdoba"},
                new Sucursal{Nombre="Sur", Provincia="Mendoza"}
            };
            context.Sucursales.AddRange(sucursales);
            context.SaveChanges(); // Guardamos para obtener los IDs

            // Obtenemos los IDs reales
            var idSucCentro = sucursales.First(s => s.Nombre == "Centro").IdSucursal;
            var idSucNorte = sucursales.First(s => s.Nombre == "Norte").IdSucursal;
            var idSucSur = sucursales.First(s => s.Nombre == "Sur").IdSucursal;

            // --- 2. VENDEDORES ---
            var vendedores = new Vendedor[]
            {
                new Vendedor{Nombre="Ana García", IdSucursal=idSucCentro},
                new Vendedor{Nombre="Juan Pérez", IdSucursal=idSucNorte},
                new Vendedor{Nombre="Matías Torres", IdSucursal=idSucSur}
            };
            context.Vendedores.AddRange(vendedores);

            // --- 3. PRODUCTOS ---
            var productos = new Producto[]
            {
                new Producto{Nombre="Campera/Buzo", Categoria="Camperas", PrecioLista=12500, Costo=7000},
                new Producto{Nombre="Pantalón", Categoria="Pantalones", PrecioLista=8000, Costo=4500},
                new Producto{Nombre="Remera Algodón", Categoria="Remeras", PrecioLista=3500, Costo=1500},
                new Producto{Nombre="Chomba Lisa", Categoria="Chombas", PrecioLista=5000, Costo=2500}
            };
            context.Productos.AddRange(productos);

            // --- 4. CLIENTES ---
            var clientes = new Cliente[]
            {
                new Cliente{Nombre="Cliente Minorista", Activo=true},
                new Cliente{Nombre="Cliente Mayorista", Activo=true}
            };
            context.Clientes.AddRange(clientes);

            // --- 5. OBJETIVOS MENSUALES ---
            var hoy = DateTime.Now;
            var objetivos = new ObjetivoMensual[]
            {
                new ObjetivoMensual{Anio=hoy.Year, Mes=hoy.Month - 1, IdSucursal=idSucCentro, Objetivo=100000},
                new ObjetivoMensual{Anio=hoy.Year, Mes=hoy.Month, IdSucursal=idSucCentro, Objetivo=120000},
                new ObjetivoMensual{Anio=hoy.Year, Mes=hoy.Month, IdSucursal=idSucNorte, Objetivo=80000},
                new ObjetivoMensual{Anio=hoy.Year, Mes=hoy.Month, IdSucursal=idSucSur, Objetivo=50000}
            };
            context.ObjetivosMensuales.AddRange(objetivos);

            // Guardamos todos los datos maestros antes de las ventas
            context.SaveChanges();

            // --- 6. VENTAS DE PRUEBA HISTÓRICAS (Para la demostración de filtros y gráficos) ---

            // Obtenemos los productos para la distribución
            var prodRemera = context.Productos.First(p => p.Nombre == "Remera Algodón");
            var prodPantalon = context.Productos.First(p => p.Nombre == "Pantalón");
            var prodChomba = context.Productos.First(p => p.Nombre == "Chomba Lisa");

            // --- CÁLCULO DE UNIDADES PARA SEMAFORIZACIÓN ANUAL ---
            const int UNIDADES_VERDE = 6500;
            const int UNIDADES_NARANJA = 3500;
            const int UNIDADES_ROJO = 500;

            // Venta ANUAL Central (VERDE) - Distribuyendo en dos productos (Entra en filtro Anual)
            var ventaCentroAnual = new Venta
            {
                Fecha = hoy.AddMonths(-3),
                IdSucursal = idSucCentro,
                IdVendedor = vendedores.First(v => v.Nombre == "Ana García").IdVendedor,
                IdCliente = clientes.First().IdCliente,
                TotalBruto = (prodRemera.PrecioLista * 5000) + (prodPantalon.PrecioLista * 1500),
                TotalCosto = (prodRemera.Costo * 5000) + (prodPantalon.Costo * 1500),
                Detalles = new List<DetalleVenta>
                {
                    new DetalleVenta { IdProducto = prodRemera.IdProducto, Cantidad = 5000, PrecioUnitario = prodRemera.PrecioLista, CostoUnitario = prodRemera.Costo },
                    new DetalleVenta { IdProducto = prodPantalon.IdProducto, Cantidad = 1500, PrecioUnitario = prodPantalon.PrecioLista, CostoUnitario = prodPantalon.Costo }
                }
            };

            // Venta ANUAL Norte (NARANJA) - Distribuyendo en dos productos (Entra en filtro Anual)
            var ventaNorteAnual = new Venta
            {
                Fecha = hoy.AddMonths(-3).AddDays(-5),
                IdSucursal = idSucNorte,
                IdVendedor = vendedores.First(v => v.Nombre == "Juan Pérez").IdVendedor,
                IdCliente = clientes.First().IdCliente,
                TotalBruto = (prodRemera.PrecioLista * 3000) + (prodChomba.PrecioLista * 500),
                TotalCosto = (prodRemera.Costo * 3000) + (prodChomba.Costo * 500),
                Detalles = new List<DetalleVenta>
                {
                    new DetalleVenta { IdProducto = prodRemera.IdProducto, Cantidad = 3000, PrecioUnitario = prodRemera.PrecioLista, CostoUnitario = prodRemera.Costo },
                    new DetalleVenta { IdProducto = prodChomba.IdProducto, Cantidad = 500, PrecioUnitario = prodChomba.PrecioLista, CostoUnitario = prodChomba.Costo }
                }
            };

            // Venta ANUAL Sur (ROJO) - (Entra en filtro Anual)
            var ventaSurAnual = new Venta
            {
                Fecha = hoy.AddMonths(-3).AddDays(-10),
                IdSucursal = idSucSur,
                IdVendedor = vendedores.First(v => v.Nombre == "Matías Torres").IdVendedor,
                IdCliente = clientes.First().IdCliente,
                TotalBruto = prodPantalon.PrecioLista * UNIDADES_ROJO,
                TotalCosto = prodPantalon.Costo * UNIDADES_ROJO,
                Detalles = new List<DetalleVenta>
                {
                    new DetalleVenta { IdProducto = prodPantalon.IdProducto, Cantidad = UNIDADES_ROJO, PrecioUnitario = prodPantalon.PrecioLista, CostoUnitario = prodPantalon.Costo }
                }
            };

            // Venta Mensual CENTRO (Mes actual - Entra en Mensual y Anual)
            var ventaMensualCentro = new Venta
            {
                Fecha = hoy.AddDays(-10),
                IdSucursal = idSucCentro,
                IdVendedor = vendedores.First(v => v.Nombre == "Ana García").IdVendedor,
                IdCliente = clientes.First().IdCliente,
                TotalBruto = prodRemera.PrecioLista * 150,
                TotalCosto = prodRemera.Costo * 150,
                Detalles = new List<DetalleVenta>
                {
                    new DetalleVenta { IdProducto = prodRemera.IdProducto, Cantidad = 150, PrecioUnitario = prodRemera.PrecioLista, CostoUnitario = prodRemera.Costo }
                }
            };

            // Venta Mensual NORTE (Mes actual - Entra en Mensual y Anual)
            var ventaMensualNorte = new Venta
            {
                Fecha = hoy.AddDays(-5),
                IdSucursal = idSucNorte,
                IdVendedor = vendedores.First(v => v.Nombre == "Juan Pérez").IdVendedor,
                IdCliente = clientes.First().IdCliente,
                TotalBruto = prodPantalon.PrecioLista * 100,
                TotalCosto = prodPantalon.Costo * 100,
                Detalles = new List<DetalleVenta>
                {
                    new DetalleVenta { IdProducto = prodPantalon.IdProducto, Cantidad = 100, PrecioUnitario = prodPantalon.PrecioLista, CostoUnitario = prodPantalon.Costo }
                }
            };

            // Venta Mensual SUR (Mes actual - Entra en Mensual y Anual)
            var ventaMensualSur = new Venta
            {
                Fecha = hoy.AddDays(-2),
                IdSucursal = idSucSur,
                IdVendedor = vendedores.First(v => v.Nombre == "Matías Torres").IdVendedor,
                IdCliente = clientes.First().IdCliente,
                TotalBruto = prodChomba.PrecioLista * 50,
                TotalCosto = prodChomba.Costo * 50,
                Detalles = new List<DetalleVenta>
                {
                    new DetalleVenta { IdProducto = prodChomba.IdProducto, Cantidad = 50, PrecioUnitario = prodChomba.PrecioLista, CostoUnitario = prodChomba.Costo }
                }
            };

            // Venta Mes Anterior (Entra solo en Anual, NO en Mensual)
            var ventaMesAnterior = new Venta
            {
                Fecha = hoy.AddMonths(-1).AddDays(-15),
                IdSucursal = idSucCentro,
                IdVendedor = vendedores.First(v => v.Nombre == "Ana García").IdVendedor,
                IdCliente = clientes.First().IdCliente,
                TotalBruto = prodPantalon.PrecioLista * 500,
                TotalCosto = prodPantalon.Costo * 500,
                Detalles = new List<DetalleVenta>
                {
                    new DetalleVenta { IdProducto = prodPantalon.IdProducto, Cantidad = 500, PrecioUnitario = prodPantalon.PrecioLista, CostoUnitario = prodPantalon.Costo }
                }
            };

            // Añadimos todas las ventas y guardamos los cambios.
            context.Ventas.AddRange(
                ventaCentroAnual, ventaNorteAnual, ventaSurAnual,
                ventaMensualCentro, ventaMensualNorte, ventaMensualSur,
                ventaMesAnterior
            );
            context.SaveChanges();
        }
    }
}