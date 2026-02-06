using System.Collections.Generic;
using cake_factory_IECL.Src.core.entities;

namespace cake_factory_IECL.Src.application
{
    public interface IPostreService
    {
        IEnumerable<Postre> ObtenerTodas();
        IEnumerable<Postre> FiltrarPorPais(string pais);
        IEnumerable<Postre> BuscarPorIngrediente(string ingrediente);
        IEnumerable<Fruta> FiltrarFrutasPorPais(string pais);
    }
}
