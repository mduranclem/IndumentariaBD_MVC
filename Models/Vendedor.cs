using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndumentariaBD_MVC.Models
{
    [Table("Vendedores")]
    public class Vendedor
    {
        [Key]
        public int IdVendedor { get; set; }

        public string Nombre { get; set; }

        // Clave Foránea
        public int IdSucursal { get; set; }

        // Propiedades de Navegación
        [ForeignKey("IdSucursal")]
        public virtual Sucursal Sucursal { get; set; }
        public virtual ICollection<Venta> VentasRealizadas { get; set; }
    }
}