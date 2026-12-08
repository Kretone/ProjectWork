using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PizzeriaRazor.Models;
using PizzeriaRazor.Services;

namespace PizzeriaRazor.Pages.Storico
{
    public class IndexModel : PageModel
    {
        private readonly OrdiniService _ordiniService;

        public IndexModel(OrdiniService ordiniService)
        {
            _ordiniService = ordiniService;
        }

        public List<Ordine> Ordini { get; set; }

        public async Task OnGet()
        {
            Ordini = await _ordiniService.GetOrdiniPagati();

            foreach (var o in Ordini)
                o.Righe = await _ordiniService.GetRigheOrdine(o.IdOrdini);
        }
    }
}
