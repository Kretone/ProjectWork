namespace PizzeriaRazor.Models
{
    public class RigaOrdine
    {
        public int IdRigheOrdini { get; set; }
        public string NomePizza { get; set; }
        public decimal PrezzoApplicato { get; set; }
        public List<ModificaRiga> Modifiche { get; set; } = new();
    }
}
