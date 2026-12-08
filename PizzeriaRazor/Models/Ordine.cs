namespace PizzeriaRazor.Models
{
    public class Ordine
    {
        public int IdOrdini { get; set; }
        public int IdTavoli { get; set; }
        public string NumeroTavolo { get; set; }
        public string Stato { get; set; }
        public DateTime DataOraCreazione { get; set; }
        public List<RigaOrdine> Righe { get; set; } = new();
        public DateTime DataOraPagamento { get; set; }
        public decimal Importo { get; set; }
    }
}
