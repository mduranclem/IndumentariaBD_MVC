namespace IndumentariaBD_MVC.Models
{
    public class DetalleVentaViewModel
    {
        public string Vendedor { get; set; }
        public string Producto { get; set; }
        public string Categoria { get; set; }
        public int CantidadVendida { get; set; }
        public decimal TotalVendido { get; set; }
    }
}
