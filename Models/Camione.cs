using bodega.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MantencionCamiones.Models
{
    public partial class Camione
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Indica la marca del camión.")]
        [StringLength(50, ErrorMessage = "La marca no puede superar 50 caracteres.")]
        public string Marca { get; set; } = null!;

        [Required(ErrorMessage = "Indica el modelo del camión.")]
        [StringLength(50, ErrorMessage = "El modelo no puede superar 50 caracteres.")]
        public string Modelo { get; set; } = null!;

        [Required(ErrorMessage = "Indica el año del camión.")]
        [Range(1980, 2100, ErrorMessage = "El año debe estar entre 1980 y 2100.")]
        public int Anio { get; set; }

        [Required(ErrorMessage = "Indica el kilometraje.")]
        [Range(0, int.MaxValue, ErrorMessage = "El kilometraje no puede ser negativo.")]
        public int Kilometraje { get; set; }

        [Required(ErrorMessage = "Selecciona un estado.")]
        public string Estado { get; set; } = null!;
        public virtual ICollection<Mantencione> Mantenciones { get; set; } = new List<Mantencione>();
        public virtual ICollection<viaje> Viajes { get; set; } = new List<viaje>();
    }
}
