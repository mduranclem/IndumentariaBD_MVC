using System.ComponentModel.DataAnnotations;

namespace IndumentariaBD_MVC.Models
{
    // Representa una fila de la tabla de ventas por sucursal
    public class VentasPorSucursalViewModel
    {
        public int IdSucursal { get; set; }

        public string SucursalNombre { get; set; }
        public decimal VentasTotales { get; set; }
        public int UnidadesVendidas { get; set; }
    }
}
