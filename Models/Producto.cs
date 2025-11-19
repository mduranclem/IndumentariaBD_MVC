using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndumentariaBD_MVC.Models
{
    [Table("Productos")]
    public class Producto
    {
        [Key]
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public decimal PrecioLista { get; set; } // decimal(10, 2)
        public decimal Costo { get; set; } // decimal(10, 2)

        // Relación
        public virtual ICollection<DetalleVenta> DetalleVentas { get; set; }
    }
}
