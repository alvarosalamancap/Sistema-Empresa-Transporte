using MantencionCamiones.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace bodega.Pages;

public class IndexModel : PageModel
{
    private readonly TransporteContext _context;

    public IndexModel(TransporteContext context)
    {
        _context = context;
    }

    public int TotalCamiones { get; set; }
    public int Disponibles { get; set; }
    public int EnViaje { get; set; }
    public int EnTaller { get; set; }
    public int ViajesAbiertos { get; set; }
    public List<Camione> UnidadesEnTaller { get; set; } = new();
    public List<bodega.Models.viaje> ViajesRecientes { get; set; } = new();

    public async Task OnGetAsync()
    {
        var camiones = await _context.Camiones.AsNoTracking().ToListAsync();
        TotalCamiones = camiones.Count;
        Disponibles = camiones.Count(c => c.Estado == EstadosCamion.Disponible);
        EnViaje = camiones.Count(c => c.Estado == EstadosCamion.EnViaje);
        EnTaller = camiones.Count(c => c.Estado is EstadosCamion.EnReparacion or EstadosCamion.Malo);
        UnidadesEnTaller = camiones
            .Where(c => c.Estado is EstadosCamion.EnReparacion or EstadosCamion.Malo)
            .OrderBy(c => c.Marca)
            .ThenBy(c => c.Modelo)
            .Take(5)
            .ToList();

        ViajesAbiertos = await _context.viaje.CountAsync(v => v.estado == EstadosViaje.Iniciado);
        ViajesRecientes = await _context.viaje
            .AsNoTracking()
            .Include(v => v.camion)
            .OrderByDescending(v => v.fecha)
            .ThenByDescending(v => v.id)
            .Take(5)
            .ToListAsync();
    }
}
