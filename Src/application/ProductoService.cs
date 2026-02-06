using System.Collections.Generic;
using System.Linq;
using cake_factory_IECL.Src.core.entities;

namespace cake_factory_IECL.Src.application
{
    public class ProductoService : IProductoService
    {
        private readonly List<Fruta> _frutas;
        private readonly List<Postre> _postres;

        public ProductoService()
        {
            // Mock data for Frutas
            _frutas = new List<Fruta>
            {
                new Fruta { Nombre = "Manzana", Tipo = "Fruta de árbol", PaisOrigen = "Kazajistán", Sabor = "Dulce", Color = "Rojo" },
                new Fruta { Nombre = "Mango", Tipo = "Fruta tropical", PaisOrigen = "India", Sabor = "Dulce", Color = "Naranja" },
                new Fruta { Nombre = "Fresa", Tipo = "Baya", PaisOrigen = "Francia", Sabor = "Dulce", Color = "Rojo" },
                new Fruta { Nombre = "Arándano", Tipo = "Baya", PaisOrigen = "Noruega", Sabor = "Ácido", Color = "Azul" },
                new Fruta { Nombre = "Frambuesa", Tipo = "Baya", PaisOrigen = "Noruega", Sabor = "Dulce", Color = "Rojo" },
                new Fruta { Nombre = "Banana", Tipo = "Fruta tropical", PaisOrigen = "Ecuador", Sabor = "Dulce", Color = "Amarillo" },
                new Fruta { Nombre = "Kiwi", Tipo = "Fruta", PaisOrigen = "China", Sabor = "Ácido", Color = "Verde" }
            };

            // Mock data for Postres
            _postres = new List<Postre>
            {
                new Postre
                {
                    Nombre = "Tarta de Manzana", Descripcion = "Clásica tarta de manzana", Calorias = 350, Precio = 5.99m, PaisOrigen = "Estados Unidos",
                    Frutas = new List<Fruta> { _frutas[0] } // Manzana
                },
                new Postre
                {
                    Nombre = "Mousse de Mango", Descripcion = "Delicioso mousse de mango", Calorias = 280, Precio = 4.50m, PaisOrigen = "India",
                    Frutas = new List<Fruta> { _frutas[1] } // Mango
                },
                new Postre
                {
                    Nombre = "Cheesecake de Fresa", Descripcion = "Cheesecake cremoso con fresas", Calorias = 400, Precio = 6.25m, PaisOrigen = "Estados Unidos",
                    Frutas = new List<Fruta> { _frutas[2] } // Fresa
                },
                new Postre
                {
                    Nombre = "Pastel de Chocolate", Descripcion = "Rico pastel de chocolate", Calorias = 500, Precio = 7.00m, PaisOrigen = "Francia",
                    Frutas = new List<Fruta>()
                },
                new Postre
                {
                    Nombre = "Ensalada de Frutas Tropicales", Descripcion = "Refrescante ensalada con frutas variadas", Calorias = 180, Precio = 3.75m, PaisOrigen = "Ecuador",
                    Frutas = new List<Fruta> { _frutas[1], _frutas[5] } // Mango, Banana
                }
            };
        }

        public List<Fruta> ConsultarTodasLasFrutas()
        {
            return _frutas;
        }

        public List<Fruta> ConsultarFrutasNativasDeNoruega()
        {
            return _frutas.Where(f => f.PaisOrigen == "Noruega").ToList();
        }

        public List<Postre> ConsultarPostresConMango()
        {
            return _postres.Where(p => p.Frutas.Any(f => f.Nombre == "Mango")).ToList();
        }

        public List<Postre> ConsultarPostresDeEcuador()
        {
            return _postres.Where(p => p.PaisOrigen == "Ecuador").ToList();
        }
    }
}
