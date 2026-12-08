using NomiMex.Entidades.Constantes;
using System;
using System.Linq;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Control de acceso por rol. Los permisos se administran en la base de datos (dbo.CatPermiso y dbo.RelRolPermiso) y se
    /// cargan en la sesión al iniciarla; cada permiso es un módulo y una acción (<see cref="CodigoPermiso"/>). El rol
    /// SUPERADMIN siempre tiene acceso total para que la administración no pueda quedar bloqueada. Los servicios de
    /// negocio lo invocan antes de escribir, de modo que la restricción no depende solo de la UI.
    /// </summary>
    public static class ControlAcceso
    {
        /// <summary>Código del permiso en dbo.CatPermiso: MODULO.ACCION (por ejemplo, NOMINA.CALCULAR).</summary>
        public static string CodigoPermiso(ModuloSistema modulo, AccionSistema accion)
        {
            return modulo.ToString().ToUpperInvariant() + "." + accion.ToString().ToUpperInvariant();
        }

        public static string DescripcionModulo(ModuloSistema modulo)
        {
            switch (modulo)
            {
                case ModuloSistema.Empresa: return "Empresas, política empresarial y certificados";
                case ModuloSistema.Empleados: return "Empleados, contratos, créditos, vacaciones y finiquitos";
                case ModuloSistema.Puestos: return "Catálogo de puestos";
                case ModuloSistema.Departamentos: return "Catálogo de departamentos";
                case ModuloSistema.Estados: return "Entidades federativas";
                case ModuloSistema.Usuarios: return "Usuarios, roles y permisos";
                case ModuloSistema.Nomina: return "Prenómina, cálculo, cierre, PTU y ajuste anual";
                case ModuloSistema.Periodos: return "Periodos y días festivos";
                case ModuloSistema.Recibos: return "Recibos, reportes y CFDI";
                case ModuloSistema.Configuracion: return "Configuración técnica, catálogos SAT y fórmulas";
                case ModuloSistema.CentrosCosto: return "Catálogo de centros de costo";
                default: return modulo.ToString();
            }
        }

        public static bool Puede(ModuloSistema modulo, AccionSistema accion)
        {
            if (!SesionActual.HaySesion || SesionActual.Expirada)
            {
                return false;
            }
            if (SesionActual.Usuario.Roles.Contains(RolesSistema.SuperAdmin, StringComparer.OrdinalIgnoreCase))
            {
                return true;
            }
            return SesionActual.Usuario.Permisos != null && SesionActual.Usuario.Permisos.Contains(CodigoPermiso(modulo, accion));
        }

        public static bool PuedeAcceder(ModuloSistema modulo)
        {
            return Puede(modulo, AccionSistema.Consultar);
        }

        public static void Exigir(ModuloSistema modulo, AccionSistema accion)
        {
            if (SesionActual.Expirada)
            {
                throw new ExcepcionNegocio("La sesión expiró. Cierre sesión e inicie de nuevo para continuar.");
            }
            if (!Puede(modulo, accion))
            {
                throw new ExcepcionNegocio("Su rol no tiene permiso para realizar esta operación (" + modulo + " / " + accion + ").");
            }
        }
    }
}
