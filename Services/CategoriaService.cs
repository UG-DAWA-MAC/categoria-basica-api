using CategoriaBasicaApi.Models;

namespace CategoriaBasicaApi.Services
{
    public class CategoriaService
    {
        private readonly List<Categoria> _categorias = new()
        {
            new Categoria { Id = 1, Nombre = "Electrónica", Activa = true },
            new Categoria { Id = 2, Nombre = "Ropa", Activa = true },
            new Categoria { Id = 3, Nombre = "Hogar", Activa = false }
        };

        public List<Categoria> ObtenerTodos()
        {
            return _categorias;
        }

        public Categoria? ObtenerPorId(int id)
        {
            return _categorias.FirstOrDefault(c => c.Id == id);
        }

        public Categoria Agregar(Categoria nuevaCategoria)
        {
            nuevaCategoria.Id = _categorias.Count + 1;
            _categorias.Add(nuevaCategoria);
            return nuevaCategoria;
        }

        public bool Actualizar(int id, Categoria categoriaActualizada)
        {
            var categoria = _categorias.FirstOrDefault(c => c.Id == id);

            if (categoria == null)
            {
                return false;
            }

            categoria.Nombre = categoriaActualizada.Nombre;
            categoria.Activa = categoriaActualizada.Activa;
            return true;
        }

        public bool Eliminar(int id)
        {
            var categoria = _categorias.FirstOrDefault(c => c.Id == id);

            if (categoria == null)
            {
                return false;
            }

            _categorias.Remove(categoria);
            return true;
        }
    }
}
