using MantencionCamiones.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace bodega.Pages
{
    public class ListadoCamionesModel : PageModel
    {
        private readonly TransporteContext _context;

        public ListadoCamionesModel(TransporteContext context)
        {
            _context = context;
        }

        public List<Camione> ListaCamiones { get; set; } = new();

        public async Task OnGetAsync()
        {
            ListaCamiones = await _context.Camiones
                .OrderBy(x => x.Marca)
                .ThenBy(x => x.Modelo)
                .ToListAsync();
        }
    }
}
