using NomiMex.Datos;
using NomiMex.Entidades.Catalogos;
using System.Collections.Generic;

namespace NomiMex.Negocio
{
    /// <summary>Reglas de consulta del catálogo oficial de Estados del SAT (dbo.CatSatEstado).</summary>
    public class EstadoBLL : BllBase
    {
        private readonly EstadoDAL _dal = new EstadoDAL();

        public List<CatSatEstado> Listar(bool soloActivos, string clavePais = "MEX")
        {
            return Ejecutar(() => _dal.Listar(soloActivos, clavePais));
        }

        public List<CatSatEstado> Filtrar(IEnumerable<CatSatEstado> estados, string texto)
        {
            return FiltroBusqueda.Filtrar(estados, texto, e => e.Clave, e => e.Descripcion);
        }
    }
}
