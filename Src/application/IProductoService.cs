using System.Collections.Generic;
using cake_factory_IECL.Src.core.entities;

namespace cake_factory_IECL.Src.application
{
    public interface IProductoService
    {
        List<Fruta> ConsultarTodasLasFrutas();
        List<Fruta> ConsultarFrutasNativasDeNoruega();
        List<Postre> ConsultarPostresConMango();
        List<Postre> ConsultarPostresDeEcuador();
    }
}
