using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using bodega.Models;
using MantencionCamiones.Models;

public class ListarViajesModel : PageModel
{
    private readonly TransporteContext _context;

    public ListarViajesModel(TransporteContext context)
    {
        _context = context;
    }

    public List<viaje> Viajes { get; set; } = new();

    public async Task OnGetAsync()
    {
        Viajes = await _context.viaje
            .Include(v => v.camion)
            .OrderByDescending(v => v.fecha)
            .ThenByDescending(v => v.id)
            .ToListAsync();
    }
}
