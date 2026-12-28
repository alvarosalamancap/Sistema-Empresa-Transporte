using MantencionCamiones.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace MantencionCamiones.Pages
{
    public class EditarCamionModel : PageModel
    {
        private readonly TransporteContext _context;

        public EditarCamionModel(TransporteContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Camione Camion { get; set; } = null!;

        public bool TieneViajeAbierto { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var camion = await _context.Camiones.FirstOrDefaultAsync(c => c.Id == id);
            if (camion == null)
            {
                return NotFound();
            }

            Camion = camion;
            TieneViajeAbierto = await TieneViajeAbiertoAsync(id);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var camionExistente = await _context.Camiones.FirstOrDefaultAsync(c => c.Id == id);
            if (camionExistente == null)
            {
                return NotFound();
            }

            TieneViajeAbierto = await TieneViajeAbiertoAsync(id);
            Camion.Id = camionExistente.Id;
            Camion.Marca = camionExistente.Marca;
            Camion.Modelo = camionExistente.Modelo;
            Camion.Anio = camionExistente.Anio;

            // El formulario solo envía estado y kilometraje.
            ModelState.Remove("Camion.Marca");
            ModelState.Remove("Camion.Modelo");
            ModelState.Remove("Camion.Anio");

            if (Camion.Kilometraje < 0)
            {
                ModelState.AddModelError("Camion.Kilometraje", "El kilometraje no puede ser negativo.");
            }

            if (!EstadosCamion.EsValido(Camion.Estado))
            {
                ModelState.AddModelError("Camion.Estado", "El estado seleccionado no es válido.");
            }
            else if (TieneViajeAbierto && Camion.Estado != EstadosCamion.EnViaje)
            {
                ModelState.AddModelError("Camion.Estado", "El camión tiene un viaje iniciado. Termina ese viaje antes de cambiar el estado.");
            }
            else if (!TieneViajeAbierto && Camion.Estado == EstadosCamion.EnViaje)
            {
                ModelState.AddModelError("Camion.Estado", "Para dejar el camión en viaje, registra un viaje. No se puede asignar ese estado a mano.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            camionExistente.Estado = Camion.Estado;
            camionExistente.Kilometraje = Camion.Kilometraje;
            await _context.SaveChangesAsync();

            return RedirectToPage("ListadoCamiones");
        }

        private Task<bool> TieneViajeAbiertoAsync(int camionId) =>
            _context.viaje.AnyAsync(v => v.camion_id == camionId && v.estado == EstadosViaje.Iniciado);
    }
}
