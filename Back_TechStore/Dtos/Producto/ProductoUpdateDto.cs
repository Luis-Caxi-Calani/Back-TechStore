namespace Back_TechStore.Dtos.Producto
{
    public class ProductoUpdateDto
    {
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public decimal? Precio { get; set; }
        public string? Categoria { get; set; }
        public string? ImagenUrl { get; set; }
        public int? Stock { get; set; }
        public bool? Activo { get; set; }
    }
}
