using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndumentariaBD_MVC.Models
{
    [Table("DetalleVenta")]
    public class DetalleVenta
    {
        [Key]
        public int IdDetalle { get; set; }

        // Claves Foráneas (FK)
        public int IdVenta { get; set; }
        public int IdProducto { get; set; }

        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal CostoUnitario { get; set; }

        // Propiedades de Navegación
        [ForeignKey("IdVenta")]
        public virtual Venta Venta { get; set; }
        [ForeignKey("IdProducto")]
        public virtual Producto Producto { get; set; }
    }
}