using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PizzeriaRazor.Models;
using PizzeriaRazor.Services;

namespace PizzeriaRazor.Pages.Sala
{
    public class DettaglioOrdineModel : PageModel
    {

        private readonly OrdiniService _ordiniService;
        private readonly TavoliService _tavoliService;
        private readonly ListinoService _listinoService;

        public DettaglioOrdineModel(OrdiniService ordiniService, TavoliService tavoliService, ListinoService listinoService)
        {
            _ordiniService = ordiniService;
            _tavoliService = tavoliService;
            _listinoService = listinoService;
        }
        // Testo del form "Cerca Pizza": arriva con il GET, per questo SupportsGet = true
        [BindProperty(SupportsGet = true)]
        public string? Cerca { get; set; }
        public Ordine Ordine { get; set; }
        public List<RigaOrdine> Righe { get; set; }
        public decimal Totale { get; set; }
        public List<Pizza> Listino { get; set; }
        // Carica ordine, pizze con modifiche, totale e listino (filtrato da Cerca). 404 se l'ordine non esiste
        public async Task<IActionResult> OnGet(int id)
        {
            var ordine = await _ordiniService.GetOrdine(id);
            if (ordine == null)
                return NotFound();

            Ordine = ordine;
            Righe = await _ordiniService.GetRigheOrdine(id);
            Totale = CalcolaTotale();

            Listino = await _listinoService.GetListinoPizze(Cerca);
            return Page();
        }
        // Pulsante "Elimina": toglie una pizza, solo se l'ordine è APERTO
        public async Task<IActionResult> OnPostElimina(int id, int idRiga)
        {
            bool ok = await _ordiniService.EliminaRiga(id, idRiga);
            if (!ok)
                TempData["Errore"] = "Non puoi eliminare pizze: l'ordine non è più aperto.";

            return RedirectToPage(new { id });
        }
        // Pulsante "Invia in cucina": APERTO -> IN_CUCINA
        public async Task<IActionResult> OnPostInvia(int id)
        {
            bool ok = await _ordiniService.InviaInCucina(id);
            if (!ok)
                TempData["Errore"] = "L'ordine è già stato inviato in cucina.";

            return RedirectToPage(new { id });
        }
        // Pulsante "Paga": l'importo lo calcolo qui dalle righe del DB, mai dal form. Se va bene torno alla Sala
        public async Task<IActionResult> OnPostPaga(int id)
        {
            Righe = await _ordiniService.GetRigheOrdine(id);
            bool ok = await _tavoliService.Paga(id, CalcolaTotale());

            if (!ok)
            {
                TempData["Errore"] = "Puoi pagare solo un ordine pronto.";
                return RedirectToPage(new { id });
            }

            return RedirectToPage("/Sala/Index");   // tavolo libero: torno alla sala
        }
        // Somma prezzi delle pizze + sovrapprezzi delle modifiche
        private decimal CalcolaTotale()
        {
            decimal totale = 0;
            foreach (var r in Righe)
            {
                totale += r.PrezzoApplicato;
                foreach (var m in r.Modifiche)
                    totale += m.SovrapprezzoApplicato;
            }
            return totale;
        }
    }
}
