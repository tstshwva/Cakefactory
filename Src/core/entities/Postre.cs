using System.Collections.Generic;

namespace cake_factory_IECL.Src.core.entities
{
    public class Postre
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int Calorias { get; set; }
        public decimal Precio { get; set; }
        public string PaisOrigen { get; set; } = string.Empty;
        public List<Fruta> Frutas { get; set; }

        public Postre()
        {
            Frutas = new List<Fruta>();
        }
    }
}
