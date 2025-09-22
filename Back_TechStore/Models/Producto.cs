using System.ComponentModel.DataAnnotations.Schema;

namespace Back_TechStore.Models
{
    [Table("Producto")]
    public class Producto
    {
        public Guid Id { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string? Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
        public decimal? Precio { get; set; }
        public string? Categoria { get; set; } = null!;
        public string? ImagenUrl { get; set; }
        public int? Stock { get; set; }
        public bool Activo { get; set; }
    }

}
