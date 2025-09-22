using System.ComponentModel.DataAnnotations.Schema;

namespace Back_TechStore.Models
{
    [Table("Cliente")]
    public class Cliente
    {
        public Guid Id { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string Documento { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
    }
}
