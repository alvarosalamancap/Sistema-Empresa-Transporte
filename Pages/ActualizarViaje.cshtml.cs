using MantencionCamiones.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using bodega.Models;

public class ActualizarViajeModel : PageModel
{
    private readonly TransporteContext _context;

    public ActualizarViajeModel(TransporteContext context)
    {
        _context = context;
    }

    [BindProperty]
    public viaje viaje { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var viajeEncontrado = await _context.viaje
            .Include(v => v.camion)
            .FirstOrDefaultAsync(v => v.id == id);

        if (viajeEncontrado == null)
        {
            return NotFound();
        }

        viaje = viajeEncontrado;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var viajeExistente = await _context.viaje
            .Include(v => v.camion)
            .FirstOrDefaultAsync(v => v.id == viaje.id);

        if (viajeExistente == null)
        {
            return NotFound();
        }

        viaje.camion = viajeExistente.camion;
        viaje.destino = viajeExistente.destino;
        viaje.fecha = viajeExistente.fecha;
        viaje.camion_id = viajeExistente.camion_id;
        ModelState.Remove("viaje.destino");
        ModelState.Remove("viaje.fecha");
        ModelState.Remove("viaje.camion_id");
        ModelState.Remove("viaje.camion");

        if (!EstadosViaje.EsValido(viaje.estado))
        {
            ModelState.AddModelError("viaje.estado", "El estado del viaje debe ser Iniciado o Terminado.");
            return Page();
        }

        if (viajeExistente.estado == viaje.estado)
        {
            return RedirectToPage("/ListarViajes");
        }

        if (viaje.estado == EstadosViaje.Terminado)
        {
            viajeExistente.estado = EstadosViaje.Terminado;

            if (viajeExistente.camion != null)
            {
                var otroViajeAbierto = await _context.viaje.AnyAsync(v =>
                    v.camion_id == viajeExistente.camion_id &&
                    v.id != viajeExistente.id &&
                    v.estado == EstadosViaje.Iniciado);

                if (!otroViajeAbierto && viajeExistente.camion.Estado == EstadosCamion.EnViaje)
                {
                    viajeExistente.camion.Estado = EstadosCamion.Disponible;
                }
            }
        }
        else
        {
            if (viajeExistente.camion == null)
            {
                ModelState.AddModelError(string.Empty, "El viaje no tiene un camión asociado.");
                return Page();
            }

            var otroViajeAbierto = await _context.viaje.AnyAsync(v =>
                v.camion_id == viajeExistente.camion_id &&
                v.id != viajeExistente.id &&
                v.estado == EstadosViaje.Iniciado);

            if (otroViajeAbierto)
            {
                ModelState.AddModelError(string.Empty, "Ese camión ya tiene otro viaje iniciado.");
                return Page();
            }

            if (viajeExistente.camion.Estado != EstadosCamion.Disponible)
            {
                ModelState.AddModelError(string.Empty, "Solo se puede reabrir un viaje si el camión está disponible.");
                return Page();
            }

            viajeExistente.estado = EstadosViaje.Iniciado;
            viajeExistente.camion.Estado = EstadosCamion.EnViaje;
        }

        await _context.SaveChangesAsync();
        return RedirectToPage("/ListarViajes");
    }
}
