using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndumentariaBD_MVC.Models
{
    [Table("Ventas")] // Mapea a la tabla Ventas
    public class Venta
    {
        [Key] // Clave Primaria (PK)
        public int IdVenta { get; set; }
        public DateTime Fecha { get; set; }
        public decimal TotalBruto { get; set; } // decimal(12, 2)
        public decimal TotalCosto { get; set; } // decimal(12, 2)

        // --- Claves Foráneas (FK) ---
        public int IdSucursal { get; set; }
        public int IdVendedor { get; set; }
        public int IdCliente { get; set; }

        // --- Propiedades de Navegación (Virtuales) ---

        // Relación con Sucursal
        [ForeignKey("IdSucursal")]
        public virtual Sucursal Sucursal { get; set; }

        // Relación con Vendedor
        [ForeignKey("IdVendedor")]
        public virtual Vendedor Vendedor { get; set; }

        // Relación con Cliente (La que asegura la integridad)
        [ForeignKey("IdCliente")]
        public virtual Cliente Cliente { get; set; }

        // Relación con el Detalle
        public virtual ICollection<DetalleVenta> Detalles { get; set; }
    }
}