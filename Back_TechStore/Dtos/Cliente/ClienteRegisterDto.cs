namespace Back_TechStore.Dtos.Cliente
{
    public class ClienteRegisterDto
    {
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string Documento { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
    }
}
