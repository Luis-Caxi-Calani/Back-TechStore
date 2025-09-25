using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace Back_TechStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<UploadController> _logger;
        private readonly string[] _extensionesPermitidas = { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp" };
        private readonly long _tamañoMaximo = 5 * 1024 * 1024; // 5MB

        public UploadController(IWebHostEnvironment environment, ILogger<UploadController> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        [HttpPost("imagen")]
        public async Task<ActionResult<UploadResponse>> SubirImagen(IFormFile archivo)
        {
            try
            {
                // Validar que se haya enviado un archivo
                if (archivo == null || archivo.Length == 0)
                {
                    return BadRequest(new { mensaje = "No se ha seleccionado ningún archivo" });
                }

                // Validar tamaño del archivo
                if (archivo.Length > _tamañoMaximo)
                {
                    return BadRequest(new { mensaje = $"El archivo no debe superar los {_tamañoMaximo / 1024 / 1024}MB" });
                }

                // Validar extensión del archivo
                var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
                if (string.IsNullOrEmpty(extension) || !_extensionesPermitidas.Contains(extension))
                {
                    return BadRequest(new { mensaje = $"Tipo de archivo no permitido. Extensiones permitidas: {string.Join(", ", _extensionesPermitidas)}" });
                }

                // Validar tipo MIME
                if (!EsImagenValida(archivo))
                {
                    return BadRequest(new { mensaje = "El archivo no es una imagen válida" });
                }

                // Crear directorio si no existe
                var webRootPath = _environment.WebRootPath;

                var carpetaImagenes = Path.Combine(_environment.WebRootPath, "images", "productos");


                if (!Directory.Exists(carpetaImagenes))
                {
                    Directory.CreateDirectory(carpetaImagenes);
                }

                // Generar nombre único para el archivo
                var nombreUnico = $"{Guid.NewGuid():N}{extension}";
                var rutaCompleta = Path.Combine(carpetaImagenes, nombreUnico);

                // Guardar archivo
                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await archivo.CopyToAsync(stream);
                }

                _logger.LogInformation($"Imagen guardada exitosamente: {nombreUnico}");

                // Retornar respuesta con la URL
                var rutaRelativa = $"/images/productos/{nombreUnico}";
                var urlCompleta = $"{Request.Scheme}://{Request.Host}{rutaRelativa}";

                return Ok(new UploadResponse
                {
                    ImagenUrl = rutaRelativa,
                    UrlCompleta = urlCompleta,
                    NombreArchivo = nombreUnico,
                    Tamaño = archivo.Length,
                    Mensaje = "Imagen subida exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al subir imagen");
                return StatusCode(500, new { mensaje = "Error interno del servidor al subir la imagen" });
            }
        }

        [HttpGet("imagen/{nombreArchivo}")]
        public IActionResult ObtenerImagen(string nombreArchivo)
        {
            try
            {
                var rutaImagen = Path.Combine(_environment.WebRootPath, "images", "productos", nombreArchivo);

                if (!System.IO.File.Exists(rutaImagen))
                {
                    return NotFound(new { mensaje = "Imagen no encontrada" });
                }

                var provider = new FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(rutaImagen, out var contentType))
                {
                    contentType = "application/octet-stream";
                }

                var imageBytes = System.IO.File.ReadAllBytes(rutaImagen);
                return File(imageBytes, contentType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener imagen");
                return StatusCode(500, new { mensaje = "Error al obtener la imagen" });
            }
        }

        [HttpDelete("imagen/{nombreArchivo}")]
        public IActionResult EliminarImagen(string nombreArchivo)
        {
            try
            {
                var rutaImagen = Path.Combine(_environment.WebRootPath, "images", "productos", nombreArchivo);

                if (!System.IO.File.Exists(rutaImagen))
                {
                    return NotFound(new { mensaje = "Imagen no encontrada" });
                }

                System.IO.File.Delete(rutaImagen);
                _logger.LogInformation($"Imagen eliminada: {nombreArchivo}");

                return Ok(new { mensaje = "Imagen eliminada exitosamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar imagen");
                return StatusCode(500, new { mensaje = "Error al eliminar la imagen" });
            }
        }

        private bool EsImagenValida(IFormFile archivo)
        {
            try
            {
                // Validar signature del archivo
                using (var stream = archivo.OpenReadStream())
                {
                    var signatures = new Dictionary<string, List<byte[]>>
                    {
                        { ".jpeg", new List<byte[]> { new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, new byte[] { 0xFF, 0xD8, 0xFF, 0xE2 }, new byte[] { 0xFF, 0xD8, 0xFF, 0xE3 } } },
                        { ".jpg", new List<byte[]> { new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, new byte[] { 0xFF, 0xD8, 0xFF, 0xE1 }, new byte[] { 0xFF, 0xD8, 0xFF, 0xE8 } } },
                        { ".png", new List<byte[]> { new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } } },
                        { ".gif", new List<byte[]> { new byte[] { 0x47, 0x49, 0x46, 0x38 } } },
                        { ".bmp", new List<byte[]> { new byte[] { 0x42, 0x4D } } }
                    };

                    var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
                    if (!signatures.ContainsKey(extension))
                        return true; // Si no tenemos signature para esta extensión, asumimos que es válida

                    var header = new byte[signatures[extension].Max(m => m.Length)];
                    stream.Read(header, 0, header.Length);
                    stream.Position = 0;

                    return signatures[extension].Any(signature => header.Take(signature.Length).SequenceEqual(signature));
                }
            }
            catch
            {
                return false;
            }
        }
    }

    public class UploadResponse
    {
        public string ImagenUrl { get; set; } = string.Empty;
        public string UrlCompleta { get; set; } = string.Empty;
        public string NombreArchivo { get; set; } = string.Empty;
        public long Tamaño { get; set; }
        public string Mensaje { get; set; } = string.Empty;
    }
}
