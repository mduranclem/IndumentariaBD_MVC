using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndumentariaBD_MVC.Models
{
    [Table("ObjetivosMensuales")]
    public class ObjetivoMensual
    {
        [Key]
        public int IdObjetivo { get; set; }
        public int Anio { get; set; }
        public int Mes { get; set; }
        public decimal Objetivo { get; set; }

        // Clave Foránea (FK)
        public int IdSucursal { get; set; }

        // Propiedad de Navegación
        [ForeignKey("IdSucursal")]
        public virtual Sucursal Sucursal { get; set; }
    }
}