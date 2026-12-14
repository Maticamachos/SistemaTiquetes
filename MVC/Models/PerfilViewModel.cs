using System.ComponentModel.DataAnnotations;

namespace MVC.Models
{
    public class PerfilViewModel
    {
        [Required(ErrorMessage = "Ingresá tu nombre.")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Ingresá tu primer apellido.")]
        [StringLength(100)]
        [Display(Name = "Primer apellido")]
        public string PrimerApellido { get; set; }

        [Required(ErrorMessage = "Ingresá tu segundo apellido.")]
        [StringLength(100)]
        [Display(Name = "Segundo apellido")]
        public string SegundoApellido { get; set; }

        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; }
    }
}