using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IndumentariaBD_MVC.Models
{
    [Table("Clientes")] // Mapea a la tabla Clientes
    public class Cliente
    {
        [Key] // Obligatorio: Define la Clave Primaria (PK)
        public int IdCliente { get; set; }

        public string Nombre { get; set; } // Ejemplo: 'Minorista' o 'Mayorista'
        public bool Activo { get; set; } // Para segmentación analítica

        // Relación: Un cliente puede tener muchas ventas
        public virtual ICollection<Venta> Ventas { get; set; }
    }
}