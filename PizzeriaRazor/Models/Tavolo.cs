namespace PizzeriaRazor.Models
{
    public class Tavolo
    {
        public int IdTavoli { get; set; }
        public string NumeroTavolo { get; set; }
        public int PostiMax { get; set; }
        public string Stato { get; set; }
        public int? IdOrdineAttivo { get; set; }
        public string? StatoOrdine { get; set; }
    }
}
