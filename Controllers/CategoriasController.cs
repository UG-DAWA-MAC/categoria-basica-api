using Microsoft.AspNetCore.Mvc;
using CategoriaBasicaApi.Models;
using CategoriaBasicaApi.Services;

namespace CategoriaBasicaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly CategoriaService _categoriaService;

        public CategoriasController(CategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var categorias = _categoriaService.ObtenerTodos();
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var categoria = _categoriaService.ObtenerPorId(id);

            if (categoria == null)
            {
                return NotFound(new { mensaje = $"No se encontró la categoría con id {id}." });
            }

            return Ok(categoria);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Categoria nuevaCategoria)
        {
            if (string.IsNullOrWhiteSpace(nuevaCategoria.Nombre))
            {
                return BadRequest(new { mensaje = "El nombre de la categoría es obligatorio." });
            }

            var categoriaCreada = _categoriaService.Agregar(nuevaCategoria);
            return CreatedAtAction(nameof(GetById), new { id = categoriaCreada.Id }, categoriaCreada);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Categoria categoriaActualizada)
        {
            if (string.IsNullOrWhiteSpace(categoriaActualizada.Nombre))
            {
                return BadRequest(new { mensaje = "El nombre de la categoría es obligatorio." });
            }

            var actualizada = _categoriaService.Actualizar(id, categoriaActualizada);

            if (!actualizada)
            {
                return NotFound(new { mensaje = $"No se encontró la categoría con id {id}." });
            }

            return Ok(new { mensaje = "Categoría actualizada correctamente." });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var eliminada = _categoriaService.Eliminar(id);

            if (!eliminada)
            {
                return NotFound(new { mensaje = $"No se encontró la categoría con id {id}." });
            }

            return Ok(new { mensaje = "Categoría eliminada correctamente." });
        }
    }
}
