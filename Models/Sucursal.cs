using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndumentariaBD_MVC.Models
{
    [Table("Sucursales")]
    public class Sucursal
    {
        [Key]
        public int IdSucursal { get; set; }
        public string Nombre { get; set; }
        public string Provincia { get; set; }

        // Relaciones
        public virtual ICollection<Vendedor> Vendedores { get; set; }
        public virtual ICollection<ObjetivoMensual> ObjetivosMensuales { get; set; }
        public virtual ICollection<Venta> Ventas { get; set; }
    }
}