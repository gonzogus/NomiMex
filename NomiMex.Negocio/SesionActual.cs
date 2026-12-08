using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Seguridad;
using System;
using System.Collections.Generic;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Usuario autenticado y empresa activa de la aplicación de escritorio. La empresa se borra al iniciar o terminar sesión;
    /// cambiarla requiere cerrar primero sus formularios en el menú principal.
    /// </summary>
    public static class SesionActual
    {
        public static SesionUsuario Usuario { get; private set; }
        public static int? EmpresaId { get; private set; }
        public static string NombreEmpresa { get; private set; }
        public static string RFCEmpresa { get; private set; }
        public static string RegistroPatronalEmpresa { get; private set; }

        public static bool HayEmpresa
        {
            get { return HaySesion && EmpresaId.HasValue; }
        }

        public static bool HaySesion
        {
            get { return Usuario != null; }
        }

        /// <summary>La sesión ya pasó su duración configurada (SeguridadMinutosSesion): hay que cerrarla y volver a iniciar.</summary>
        public static bool Expirada
        {
            get
            {
                return HaySesion && Usuario.ExpiraUtc.HasValue && DateTime.UtcNow >= Usuario.ExpiraUtc.Value;
            }
        }

        internal static void Iniciar(SesionUsuario sesion)
        {
            CerrarEmpresa();
            Usuario = sesion;
        }

        internal static void ActualizarPermisos(HashSet<string> permisos)
        {
            if (HaySesion) Usuario.Permisos = permisos;
        }

        internal static void SeleccionarEmpresa(CatEmpresa empresa)
        {
            if (!HaySesion)
                throw new ExcepcionNegocio("Inicie sesión antes de seleccionar una empresa.");
            if (empresa == null || empresa.EmpresaId <= 0 || !empresa.Activa)
                throw new ExcepcionNegocio("Seleccione una empresa activa.");
            if (HayEmpresa && EmpresaId != empresa.EmpresaId)
                throw new ExcepcionNegocio("Cierre la empresa actual antes de seleccionar otra.");

            EmpresaId = empresa.EmpresaId;
            NombreEmpresa = empresa.RazonSocial;
            RFCEmpresa = empresa.RFC;
            RegistroPatronalEmpresa = empresa.RegistroPatronal;
        }

        public static int ExigirEmpresaSeleccionada()
        {
            if (!HayEmpresa)
                throw new ExcepcionNegocio("Seleccione una empresa para trabajar. Use Inicio para abrir el selector de empresas.");
            return EmpresaId.Value;
        }

        public static void ExigirEmpresa(int empresaId)
        {
            if (ExigirEmpresaSeleccionada() != empresaId)
                throw new ExcepcionNegocio("El registro no pertenece a la empresa seleccionada. Cierre la empresa actual para trabajar con otra.");
        }

        public static void CerrarEmpresa()
        {
            EmpresaId = null;
            NombreEmpresa = null;
            RFCEmpresa = null;
            RegistroPatronalEmpresa = null;
        }

        internal static void Terminar()
        {
            CerrarEmpresa();
            Usuario = null;
        }
    }
}
