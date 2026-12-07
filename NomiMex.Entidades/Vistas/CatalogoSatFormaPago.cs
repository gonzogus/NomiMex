namespace NomiMex.Entidades.Vistas
{
    public class CatalogoSatFormaPago
    {
        public string Bancarizado { get; set; }
        public string NumeroOperacion { get; set; }
        public string RFCEmisorCuentaOrdenante { get; set; }
        public string CuentaOrdenante { get; set; }
        public string PatronCuentaOrdenante { get; set; }
        public string RFCEmisorCuentaBeneficiario { get; set; }
        public string CuentaBeneficiario { get; set; }
        public string PatronCuentaBeneficiario { get; set; }
        public string TipoCadenaPago { get; set; }
        public string NombreBancoEmisorExtranjero { get; set; }
    }
}
