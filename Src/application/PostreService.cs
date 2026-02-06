using System.Collections.Generic;
using System.Linq;
using cake_factory_IECL.Src.core.entities;
using System; // Required for StringComparison

namespace cake_factory_IECL.Src.application
{
    public class PostreService : IPostreService
    {
        private List<Fruta> _frutas;
        private List<Postre> _postres;

        public PostreService()
        {
            _frutas = new List<Fruta>
            {
                new Fruta { Nombre = "Fresa", Tipo = "Baya", PaisOrigen = "España", Sabor = "Dulce", Color = "Rojo" },
                new Fruta { Nombre = "Arandano", Tipo = "Baya", PaisOrigen = "Noruega", Sabor = "Acido", Color = "Azul" },
                new Fruta { Nombre = "Frambuesa", Tipo = "Baya", PaisOrigen = "Noruega", Sabor = "Dulce", Color = "Rojo" },
                new Fruta { Nombre = "Mango", Tipo = "Tropical", PaisOrigen = "India", Sabor = "Dulce", Color = "Amarillo" },
                new Fruta { Nombre = "Banana", Tipo = "Tropical", PaisOrigen = "Ecuador", Sabor = "Dulce", Color = "Amarillo" },
                new Fruta { Nombre = "Mora de los Pantanos", Tipo = "Baya", PaisOrigen = "Noruega", Sabor = "Agrio", Color = "Naranja" } // Added Mora de los Pantanos
            };

            _postres = new List<Postre>
            {
                new Postre
                {
                    Nombre = "Tarta de Manzana",
                    Descripcion = "Deliciosa tarta casera de manzana",
                    Calorias = 350,
                    Precio = 4.50m,
                    PaisOrigen = "Francia",
                    Frutas = new List<Fruta> { _frutas[0] } // Fresa
                },
                new Postre
                {
                    Nombre = "Helado de Mango",
                    Descripcion = "Refrescante helado con sabor a mango",
                    Calorias = 200,
                    Precio = 3.00m,
                    PaisOrigen = "Ecuador",
                    Frutas = new List<Fruta> { _frutas[3] } // Mango
                },
                new Postre
                {
                    Nombre = "Mousse de Chocolate",
                    Descripcion = "Suave y cremoso mousse de chocolate",
                    Calorias = 400,
                    Precio = 5.00m,
                    PaisOrigen = "Francia",
                    Frutas = new List<Fruta>()
                },
                new Postre
                {
                    Nombre = "Bizcocho de Banana",
                    Descripcion = "Esponjoso bizcocho con trozos de banana",
                    Calorias = 300,
                    Precio = 3.80m,
                    PaisOrigen = "Ecuador",
                    Frutas = new List<Fruta> { _frutas[4] } // Banana
                },
                new Postre
                {
                    Nombre = "Suspiro de Guayaquil", // Added Suspiro de Guayaquil
                    Descripcion = "Postre tradicional ecuatoriano con un toque tropical.",
                    Calorias = 280,
                    Precio = 4.00m,
                    PaisOrigen = "Ecuador",
                    Frutas = new List<Fruta> { _frutas[3] } // Mango
                }
            };
        }

        public IEnumerable<Postre> ObtenerTodas()
        {
            return _postres;
        }

        public IEnumerable<Postre> FiltrarPorPais(string pais)
        {
            return _postres.Where(p => p.PaisOrigen.Equals(pais, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<Postre> BuscarPorIngrediente(string ingrediente)
        {
            return _postres.Where(p => p.Frutas.Any(f => f.Nombre.Equals(ingrediente, StringComparison.OrdinalIgnoreCase)));
        }

        public IEnumerable<Fruta> FiltrarFrutasPorPais(string pais)
        {
            return _frutas.Where(f => f.PaisOrigen.Equals(pais, StringComparison.OrdinalIgnoreCase));
        }
    }
}
