namespace PuntoVenta.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Clave { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Existencias { get; set; }
    }
}





