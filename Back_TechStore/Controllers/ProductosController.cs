using Back_TechStore.Data;
using Back_TechStore.Dtos.Producto;
using Back_TechStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Back_TechStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            return await _context.Productos.ToListAsync();
        }

        // GET: api/Productos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(Guid id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
                return NotFound();

            return producto;
        }


        // POST: api/Productos
        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto(Producto producto)
        {
            producto.Id = Guid.NewGuid(); // generar ID nuevo
            producto.FechaCreacion = DateTime.UtcNow; // fecha automática

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProducto), new { id = producto.Id }, producto);
        }


        // PUT: api/Productos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(Guid id, ProductoUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
                return NotFound();

            producto.Nombre = dto.Nombre ?? producto.Nombre;
            producto.Descripcion = dto.Descripcion ?? producto.Descripcion;
            producto.Precio = dto.Precio ?? producto.Precio;
            producto.Categoria = dto.Categoria ?? producto.Categoria;
            producto.ImagenUrl = dto.ImagenUrl ?? producto.ImagenUrl;
            producto.Stock = dto.Stock ?? producto.Stock;
            producto.Activo = dto.Activo ?? producto.Activo;

            await _context.SaveChangesAsync();

            return NoContent();
        }


        // DELETE: api/Productos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(Guid id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
                return NotFound();

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Producto>>> BuscarProductos([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("Debe proporcionar un nombre para buscar.");

            var productos = await _context.Productos
                .Where(p => p.Nombre.ToLower().Contains(nombre.ToLower()))
                .ToListAsync();

            if (productos == null || productos.Count == 0)
                return NotFound("No se encontraron productos con ese nombre.");

            return Ok(productos);
        }

        [HttpGet("FindProductos/{terminoBusqueda}")]
        public async Task<ActionResult<IEnumerable<Producto>>> FindProductos(string terminoBusqueda)
        {
            // Validar si el término de búsqueda está vacío
            if (string.IsNullOrWhiteSpace(terminoBusqueda))
            {
                //return Ok(new List<Producto>());
                return await _context.Productos.ToListAsync();
            }

            // Limpiar y preparar el término de búsqueda
            terminoBusqueda = terminoBusqueda.Trim();

            return Ok(await _context.Productos
               .Where(p => EF.Functions.Like(p.Nombre, $"%{terminoBusqueda}%") ||
                          EF.Functions.Like(p.Descripcion, $"%{terminoBusqueda}%"))
               .ToListAsync());

        }
    }
}
