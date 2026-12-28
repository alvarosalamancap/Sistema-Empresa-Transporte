using MantencionCamiones.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MantencionCamiones.Pages;

public class AgregarCamionModel : PageModel
{
    private readonly TransporteContext _context;

    public AgregarCamionModel(TransporteContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Camione Camion { get; set; } = new()
    {
        Estado = EstadosCamion.Disponible,
        Anio = DateTime.Today.Year
    };

    public void OnGet()
    {
        Camion.Estado = EstadosCamion.Disponible;
        Camion.Anio = DateTime.Today.Year;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Camion.Marca = Camion.Marca?.Trim() ?? string.Empty;
        Camion.Modelo = Camion.Modelo?.Trim() ?? string.Empty;

        ModelState.Remove("Camion.Marca");
        ModelState.Remove("Camion.Modelo");
        ModelState.Remove("Camion.Estado");

        if (string.IsNullOrWhiteSpace(Camion.Marca))
        {
            ModelState.AddModelError("Camion.Marca", "Indica la marca del camión.");
        }
        else if (Camion.Marca.Length > 50)
        {
            ModelState.AddModelError("Camion.Marca", "La marca no puede superar 50 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(Camion.Modelo))
        {
            ModelState.AddModelError("Camion.Modelo", "Indica el modelo del camión.");
        }
        else if (Camion.Modelo.Length > 50)
        {
            ModelState.AddModelError("Camion.Modelo", "El modelo no puede superar 50 caracteres.");
        }

        var anioMaximo = DateTime.Today.Year + 1;
        if (Camion.Anio < 1980 || Camion.Anio > anioMaximo)
        {
            ModelState.AddModelError("Camion.Anio", $"El año debe estar entre 1980 y {anioMaximo}.");
        }

        if (Camion.Kilometraje < 0)
        {
            ModelState.AddModelError("Camion.Kilometraje", "El kilometraje no puede ser negativo.");
        }

        if (!EstadosCamion.EsValido(Camion.Estado))
        {
            ModelState.AddModelError("Camion.Estado", "El estado seleccionado no es válido.");
        }
        else if (Camion.Estado == EstadosCamion.EnViaje)
        {
            ModelState.AddModelError("Camion.Estado", "Un camión nuevo no puede quedar en viaje. Registra un viaje después de agregarlo.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Camiones.Add(Camion);
        await _context.SaveChangesAsync();
        return RedirectToPage("ListadoCamiones");
    }
}
