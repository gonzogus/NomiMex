using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;

namespace NomiMex.Entidades.Catalogos
{
    public class CatEmpresa
    {
        public int EmpresaId { get; set; }
        public string RazonSocial { get; set; } = string.Empty;
        public string NombreComercial { get; set; }
        public string RFC { get; set; } = string.Empty;
        public string CURP { get; set; }
        public string RegistroPatronal { get; set; }
        public int? RegimenFiscalId { get; set; }
        public string CodigoPostal { get; set; } = string.Empty;
        public string LugarExpedicion { get; set; } = string.Empty;
        public string ClaveEntidadFederativa { get; set; }
        public string ClavePais { get; set; } = "MEX";
        public string Calle { get; set; }
        public string NumeroExterior { get; set; }
        public string NumeroInterior { get; set; }
        public string Colonia { get; set; }
        public string Municipio { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public int? RiesgoPuestoId { get; set; }
        public decimal? PrimaRiesgoTrabajoPct { get; set; }
        public byte[] Logo { get; set; }
        public bool LogoModificado { get; set; }
        public bool Activa { get; set; } = true;
        public DateTime FechaRegistro { get; set; }

        // Propiedades descriptivas (JOINs de consulta)
        public string ClaveRegimenFiscal { get; set; }
        public string DescripcionRegimenFiscal { get; set; }
        public string DescripcionEstado { get; set; }
        public string ClaveRiesgoPuesto { get; set; }
        public string DescripcionRiesgoPuesto { get; set; }

        // Datos del CSD vigente (HistEmpresaCSD)
        public string NoCertificadoCSD { get; set; }
        public DateTime? VigenciaDesdeCSD { get; set; }
        public DateTime? VigenciaHastaCSD { get; set; }
        public byte[] ArchivoCer { get; set; }
        public byte[] ArchivoKey { get; set; }
        public string PasswordCSDPlano { get; set; }

        // Periodicidades configuradas (RelEmpresaPeriodicidad)
        public List<EmpresaPeriodicidad> Periodicidades { get; set; } = new List<EmpresaPeriodicidad>();
    }
}
