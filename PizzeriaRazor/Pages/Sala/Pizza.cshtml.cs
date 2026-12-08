using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PizzeriaRazor.Models;
using PizzeriaRazor.Services;

namespace PizzeriaRazor.Pages.Sala
{
    public class PizzaModel : PageModel
    {
        private readonly OrdiniService _ordiniService;
        private readonly ListinoService _listinoService;

        public PizzaModel(OrdiniService ordiniService, ListinoService listinoService)
        {
            _ordiniService = ordiniService;
            _listinoService = listinoService;
        }

        public Ordine Ordine { get; set; }
        public Pizza Pizza { get; set; }
        public List<Ingrediente> Ricetta { get; set; }
        public List<Ingrediente> Extra { get; set; }
        // Carica ordine, pizza, ricetta (da togliere) ed extra (da aggiungere). 404 se ordine o pizza non esistono
        public async Task<IActionResult> OnGet(int idOrdine, int idPizza)
        {
            var ordine = await _ordiniService.GetOrdine(idOrdine);
            var pizza = await _listinoService.GetPizza(idPizza);
            if (ordine == null || pizza == null)
                return NotFound();

            Ordine = ordine;
            Pizza = pizza;
            Ricetta = await _listinoService.GetRicetta(idPizza);
            Extra = await _listinoService.GetExtra(idPizza);
            return Page();
        }
        // Pulsante "Conferma": togli e aggiungi sono gli id delle checkbox spuntate.
        // Salva pizza e modifiche in una transazione, poi torna al riepilogo
        public async Task<IActionResult> OnPost(int idOrdine, int idPizza, int[] togli, int[] aggiungi)
        {
            bool ok = await _ordiniService.AggiungiPizza(idOrdine, idPizza, togli, aggiungi);
            if (!ok)
                TempData["Errore"] = "Non puoi aggiungere pizze: l'ordine non è aperto.";

            return RedirectToPage("/Sala/DettaglioOrdine", new { id = idOrdine });
        }
    }
}