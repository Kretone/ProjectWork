namespace PizzeriaRazor.Models
{
    public class ModificaRiga
    {
        public int IdRigheOrdini { get; set; }
        public string NomeIngrediente { get; set; }
        public string Tipo { get; set; } // "AGGIUNTA" o "RIMOZIONE"
        public decimal SovrapprezzoApplicato { get; set; }
    }
}
