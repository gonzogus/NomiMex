using NomiMex.Datos;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using System.Collections.Generic;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Reglas del catálogo de centros de costo (CatCentroCosto). Es un catálogo general, común a todas las empresas; cada
    /// contrato del trabajador indica a qué centro de costo se carga su nómina.
    /// </summary>
    public class CentroCostoBLL : BllBase
    {
        private readonly CentroCostoDAL _dal = new CentroCostoDAL();

        public List<CatCentroCosto> Listar(bool soloActivos)
        {
            return Ejecutar(() => _dal.Listar(soloActivos));
        }

        public List<CatCentroCosto> Filtrar(IEnumerable<CatCentroCosto> centros, string texto)
        {
            return FiltroBusqueda.Filtrar(centros, texto, c => c.Clave, c => c.Descripcion);
        }

        public int Guardar(CatCentroCosto centro)
        {
            ControlAcceso.Exigir(ModuloSistema.CentrosCosto, AccionSistema.Escribir);
            if (centro == null) throw new ExcepcionNegocio("Capture el centro de costo.");

            centro.Clave = Validador.Requerido(centro.Clave, "Clave", 20).ToUpperInvariant();
            centro.Descripcion = Validador.Requerido(centro.Descripcion, "Descripción", 100);

            if (Ejecutar(() => _dal.ExisteClave(centro.Clave, centro.CentroCostoId)))
                throw new ExcepcionNegocio("Ya existe un centro de costo con la clave '" + centro.Clave + "'.");

            if (centro.CentroCostoId == 0)
                return Ejecutar(() => _dal.Insertar(centro));

            if (!centro.Activo) ValidarSinContratosActivos(centro.CentroCostoId);
            Ejecutar(() => _dal.Actualizar(centro));
            return centro.CentroCostoId;
        }

        public void DesactivarLogico(int centroCostoId)
        {
            ControlAcceso.Exigir(ModuloSistema.CentrosCosto, AccionSistema.Escribir);
            if (centroCostoId <= 0) throw new ExcepcionNegocio("Seleccione un centro de costo.");
            ValidarSinContratosActivos(centroCostoId);
            Ejecutar(() => _dal.DesactivarLogico(centroCostoId));
        }

        private void ValidarSinContratosActivos(int centroCostoId)
        {
            int contratos = Ejecutar(() => _dal.ContarContratosActivos(centroCostoId));
            if (contratos > 0)
                throw new ExcepcionNegocio("No se puede desactivar el centro de costo: lo usan " + contratos + " contrato(s) de trabajadores activos.");
        }
    }
}
