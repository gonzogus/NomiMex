using NomiMex.Datos;
using NomiMex.Entidades.Vistas;

namespace NomiMex.Negocio
{
    /// <summary>Indicadores del tablero de inicio de la empresa activa.</summary>
    public class TableroBLL : BllBase
    {
        private readonly TableroDAL _dal = new TableroDAL();

        public IndicadoresTablero Obtener(int empresaId)
        {
            SesionActual.ExigirEmpresa(empresaId);
            return Ejecutar(() => _dal.Obtener(empresaId));
        }
    }
}
