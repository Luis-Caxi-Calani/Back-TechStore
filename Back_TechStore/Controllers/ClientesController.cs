using Back_TechStore.Data;
using Back_TechStore.Dtos.Cliente;
using Back_TechStore.Hekpers;
using Back_TechStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Back_TechStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ClientesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(ClienteRegisterDto dto)
        {
            if (_context.Clientes.Any(c => c.Email == dto.Email))
                return BadRequest("El email ya está registrado.");

            var cliente = new Cliente
            {
                Id = Guid.NewGuid(),
                FechaCreacion = DateTime.UtcNow,
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Documento = dto.Documento,
                Email = dto.Email,
                Direccion = dto.Direccion,
                Telefono = dto.Telefono
            };

            cliente.PasswordHash = PasswordHelper.HashPassword(cliente, dto.Password);

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            return Ok("Registro exitoso");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(ClienteLoginDto dto)
        {
            var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Email == dto.Email);
            if (cliente == null)
                return Unauthorized("Credenciales inválidas.");

            var isValid = PasswordHelper.VerifyPassword(cliente, cliente.PasswordHash, dto.Password);
            if (!isValid)
                return Unauthorized("Credenciales inválidas.");

            return Ok(new
            {
                Message = "Login exitoso",
                Cliente = new
                {
                    cliente.Id,
                    cliente.Nombre,
                    cliente.Apellido,
                    cliente.Email
                }
            });
        }
    }
}
