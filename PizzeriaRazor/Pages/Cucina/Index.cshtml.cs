using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PizzeriaRazor.Models;
using PizzeriaRazor.Services;

namespace PizzeriaRazor.Pages.Cucina
{
    public class IndexModel : PageModel
    {
        private readonly OrdiniService _ordiniService;

        public IndexModel(OrdiniService ordiniService)
        {
            _ordiniService = ordiniService;
        }

        public List<Ordine> Ordini { get; set; }
        // Gli ordini da preparare, ognuno con le sue pizze (riuso GetRigheOrdine per ogni ordine)
        public async Task OnGet()
        {
            Ordini = await _ordiniService.GetOrdiniInCucina();

            foreach (var o in Ordini)
                o.Righe = await _ordiniService.GetRigheOrdine(o.IdOrdini);
        }
        // Pulsante "Segna Pronto": IN_CUCINA -> PRONTO, poi ricarico la pagina
        public async Task<IActionResult> OnPostPronto(int id)
        {
            bool ok = await _ordiniService.SegnaPronto(id);
            if (!ok)
                TempData["Errore"] = "L'ordine non è più in cucina.";

            return RedirectToPage();
        }
    }
}
