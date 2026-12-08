using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PizzeriaRazor.Models;
using PizzeriaRazor.Services;

namespace PizzeriaRazor.Pages.Sala
{
    public class IndexModel : PageModel
    {
        private readonly TavoliService _tavoliService;

        public IndexModel(TavoliService tavoliService)
        {
            _tavoliService = tavoliService;
        }

        public IEnumerable<Tavolo> Tavoli { get; set; }
        // Carica tutti i tavoli con lo stato dell'ordine in corso
        public async Task OnGet()
        {
            Tavoli = await _tavoliService.GetTavoli();
        }
        // Pulsante "Apri Tavolo": occupa il tavolo, crea l'ordine e va subito al DettaglioOrdine
        public async Task<IActionResult> OnPostApri(int id)
        {
            int? idOrdine = await _tavoliService.ApriTavolo(id);

            if (idOrdine == null)
            {
                TempData["Errore"] = "Il tavolo non è più libero.";
                return RedirectToPage(); // torno alla Sala
            }

            return RedirectToPage("/Sala/DettaglioOrdine", new { id = idOrdine });
        }
    }
}