using System;
using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class CrearTiqueteViewModel
    {
        [Required(ErrorMessage = "Ingresá el nombre del evento.")]
        [StringLength(200)]
        [Display(Name = "Nombre del evento")]
        public string NombreEvento { get; set; }

        [Required(ErrorMessage = "Ingresá el tipo de tiquete.")]
        [StringLength(100)]
        [Display(Name = "Tipo de tiquete")]
        public string TipoTiquete { get; set; }

        [Required(ErrorMessage = "Ingresá el precio.")]
        [Display(Name = "Precio (₡)")]
        public decimal? Precio { get; set; }

        [Required(ErrorMessage = "Seleccioná la fecha del evento.")]
        [Display(Name = "Fecha del evento")]
        public DateTime? FechaEvento { get; set; }

        [Required(ErrorMessage = "Seleccioná un estado.")]
        [Display(Name = "Estado")]
        public int? EstadoId { get; set; }
    }
}