using NomiMex.Datos;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NomiMex.Negocio
{
    /// <summary>Administración de los permisos de cada rol (dbo.RelRolPermiso), por módulo y acción.</summary>
    public class RolPermisoBLL : BllBase
    {
        private readonly RolPermisoDAL _dal = new RolPermisoDAL();
        private readonly UsuarioDAL _usuarioDal = new UsuarioDAL();

        private static readonly AccionSistema[] Acciones = (AccionSistema[])Enum.GetValues(typeof(AccionSistema));

        public List<CatRol> ListarRoles()
        {
            ControlAcceso.Exigir(ModuloSistema.Usuarios, AccionSistema.Consultar);
            return Ejecutar(() => _usuarioDal.ListarRoles());
        }

        public static bool EsRolAdministrador(CatRol rol)
        {
            return rol != null && string.Equals(rol.Codigo, RolesSistema.SuperAdmin, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Un renglón por módulo con las acciones que el rol tiene permitidas. SUPERADMIN siempre tiene todas.</summary>
        public List<PermisoModuloFila> ObtenerMatriz(CatRol rol)
        {
            ControlAcceso.Exigir(ModuloSistema.Usuarios, AccionSistema.Consultar);
            if (rol == null || rol.RolId <= 0) throw new ExcepcionNegocio("Seleccione un rol.");
            HashSet<string> catalogo = Ejecutar(() => _dal.ListarCodigosPermiso());
            ExigirCatalogoCompleto(catalogo);
            HashSet<string> asignados = EsRolAdministrador(rol) ? catalogo : Ejecutar(() => _dal.ListarCodigosRol(rol.RolId));
            return Enum.GetValues(typeof(ModuloSistema)).Cast<ModuloSistema>().Select(m => new PermisoModuloFila
            {
                Modulo = m.ToString(),
                Descripcion = ControlAcceso.DescripcionModulo(m),
                Consultar = asignados.Contains(ControlAcceso.CodigoPermiso(m, AccionSistema.Consultar)),
                Escribir = asignados.Contains(ControlAcceso.CodigoPermiso(m, AccionSistema.Escribir)),
                Calcular = asignados.Contains(ControlAcceso.CodigoPermiso(m, AccionSistema.Calcular)),
                Autorizar = asignados.Contains(ControlAcceso.CodigoPermiso(m, AccionSistema.Autorizar))
            }).ToList();
        }

        /// <summary>
        /// Guarda los permisos del rol. Cualquier acción sobre un módulo implica poder consultarlo. Si el usuario en sesión
        /// tiene el rol, sus permisos se actualizan de inmediato (el menú principal se ajusta al volver a iniciar sesión).
        /// </summary>
        public void Guardar(CatRol rol, IEnumerable<PermisoModuloFila> filas)
        {
            ControlAcceso.Exigir(ModuloSistema.Usuarios, AccionSistema.Escribir);
            if (rol == null || rol.RolId <= 0) throw new ExcepcionNegocio("Seleccione un rol.");
            if (EsRolAdministrador(rol))
                throw new ExcepcionNegocio("El rol " + RolesSistema.SuperAdmin + " siempre tiene acceso total; sus permisos no se modifican.");
            List<string> codigos = Normalizar(filas);
            Ejecutar(() => _dal.Guardar(rol.RolId, codigos));

            if (SesionActual.HaySesion && SesionActual.Usuario.Roles.Contains(rol.Codigo, StringComparer.OrdinalIgnoreCase))
                SesionActual.ActualizarPermisos(Ejecutar(() => _usuarioDal.ObtenerCodigosPermiso(SesionActual.Usuario.UsuarioId)));
        }

        /// <summary>Códigos MODULO.ACCION de la matriz; marcar cualquier acción agrega la consulta del módulo.</summary>
        public static List<string> Normalizar(IEnumerable<PermisoModuloFila> filas)
        {
            var codigos = new List<string>();
            foreach (PermisoModuloFila f in filas ?? Enumerable.Empty<PermisoModuloFila>())
            {
                ModuloSistema modulo;
                if (f == null || !Enum.TryParse(f.Modulo, false, out modulo) || !Enum.IsDefined(typeof(ModuloSistema), modulo))
                    throw new ExcepcionNegocio("La matriz de permisos contiene un módulo desconocido.");
                bool consultar = f.Consultar || f.Escribir || f.Calcular || f.Autorizar;
                if (consultar) codigos.Add(ControlAcceso.CodigoPermiso(modulo, AccionSistema.Consultar));
                if (f.Escribir) codigos.Add(ControlAcceso.CodigoPermiso(modulo, AccionSistema.Escribir));
                if (f.Calcular) codigos.Add(ControlAcceso.CodigoPermiso(modulo, AccionSistema.Calcular));
                if (f.Autorizar) codigos.Add(ControlAcceso.CodigoPermiso(modulo, AccionSistema.Autorizar));
            }
            return codigos.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static void ExigirCatalogoCompleto(HashSet<string> catalogo)
        {
            List<string> faltantes = Enum.GetValues(typeof(ModuloSistema)).Cast<ModuloSistema>()
                .SelectMany(m => Acciones.Select(a => ControlAcceso.CodigoPermiso(m, a)))
                .Where(c => !catalogo.Contains(c)).ToList();
            if (faltantes.Count > 0)
                throw new ExcepcionNegocio("Faltan permisos en el catálogo (CatPermiso): " + string.Join(", ", faltantes.Take(5)) +
                    (faltantes.Count > 5 ? "…" : "") + ". Ejecute el script NomiMex_Instalacion.sql en una base nueva.");
        }
    }
}
